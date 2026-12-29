// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.AgentLoop20260520.Models;

namespace AlibabaCloud.SDK.AgentLoop20260520
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "AgentLoop";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("agentloop", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds an audit transformation object to the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>PUT /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolation is based on the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only configJson.audit_enabled_gateway_instances is modified. If type is set to trace, only configJson.audit_enabled_trace_apps is modified. Other fields in the configuration are retained.</description></item>
        /// <item><description>Each list can contain up to 100 different objects. The total number of UTF-8 bytes for all IDs after normalization cannot exceed 8,192. If the list limit is exceeded after the addition, a 400 InvalidParameter.Config error is returned. These limits are verified by the backend.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the selected state. The configuration is written upon the first addition. Repeated additions also return 204 without duplicate writes.</description></item>
        /// <item><description>The addition only modifies the list membership and does not indicate the synchronous start of a transformation task. The coordinator subsequently processes task changes asynchronously. A 204 response does not mean that the task has started or is running normally.</description></item>
        /// <item><description>The error response is an ErrorResponse object containing requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddAuditConversionSourceResponse
        /// </returns>
        public AddAuditConversionSourceResponse AddAuditConversionSourceWithOptions(string agentSpace, string type, string instanceID, AddAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddAuditConversionSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an audit transformation object to the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>PUT /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolation is based on the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only configJson.audit_enabled_gateway_instances is modified. If type is set to trace, only configJson.audit_enabled_trace_apps is modified. Other fields in the configuration are retained.</description></item>
        /// <item><description>Each list can contain up to 100 different objects. The total number of UTF-8 bytes for all IDs after normalization cannot exceed 8,192. If the list limit is exceeded after the addition, a 400 InvalidParameter.Config error is returned. These limits are verified by the backend.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the selected state. The configuration is written upon the first addition. Repeated additions also return 204 without duplicate writes.</description></item>
        /// <item><description>The addition only modifies the list membership and does not indicate the synchronous start of a transformation task. The coordinator subsequently processes task changes asynchronously. A 204 response does not mean that the task has started or is running normally.</description></item>
        /// <item><description>The error response is an ErrorResponse object containing requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddAuditConversionSourceResponse
        /// </returns>
        public async Task<AddAuditConversionSourceResponse> AddAuditConversionSourceWithOptionsAsync(string agentSpace, string type, string instanceID, AddAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddAuditConversionSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an audit transformation object to the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>PUT /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolation is based on the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only configJson.audit_enabled_gateway_instances is modified. If type is set to trace, only configJson.audit_enabled_trace_apps is modified. Other fields in the configuration are retained.</description></item>
        /// <item><description>Each list can contain up to 100 different objects. The total number of UTF-8 bytes for all IDs after normalization cannot exceed 8,192. If the list limit is exceeded after the addition, a 400 InvalidParameter.Config error is returned. These limits are verified by the backend.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the selected state. The configuration is written upon the first addition. Repeated additions also return 204 without duplicate writes.</description></item>
        /// <item><description>The addition only modifies the list membership and does not indicate the synchronous start of a transformation task. The coordinator subsequently processes task changes asynchronously. A 204 response does not mean that the task has started or is running normally.</description></item>
        /// <item><description>The error response is an ErrorResponse object containing requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// AddAuditConversionSourceResponse
        /// </returns>
        public AddAuditConversionSourceResponse AddAuditConversionSource(string agentSpace, string type, string instanceID, AddAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return AddAuditConversionSourceWithOptions(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an audit transformation object to the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>PUT /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolation is based on the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only configJson.audit_enabled_gateway_instances is modified. If type is set to trace, only configJson.audit_enabled_trace_apps is modified. Other fields in the configuration are retained.</description></item>
        /// <item><description>Each list can contain up to 100 different objects. The total number of UTF-8 bytes for all IDs after normalization cannot exceed 8,192. If the list limit is exceeded after the addition, a 400 InvalidParameter.Config error is returned. These limits are verified by the backend.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the selected state. The configuration is written upon the first addition. Repeated additions also return 204 without duplicate writes.</description></item>
        /// <item><description>The addition only modifies the list membership and does not indicate the synchronous start of a transformation task. The coordinator subsequently processes task changes asynchronously. A 204 response does not mean that the task has started or is running normally.</description></item>
        /// <item><description>The error response is an ErrorResponse object containing requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// AddAuditConversionSourceResponse
        /// </returns>
        public async Task<AddAuditConversionSourceResponse> AddAuditConversionSourceAsync(string agentSpace, string type, string instanceID, AddAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await AddAuditConversionSourceWithOptionsAsync(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Appends structured data rows to a specified dataset without requiring the client to construct SQL statements.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddDatasetDataRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddDatasetDataResponse
        /// </returns>
        public AddDatasetDataResponse AddDatasetDataWithOptions(string agentSpace, string datasetName, AddDatasetDataRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataArray))
            {
                body["dataArray"] = request.DataArray;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddDatasetData",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/rows",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddDatasetDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Appends structured data rows to a specified dataset without requiring the client to construct SQL statements.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddDatasetDataRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddDatasetDataResponse
        /// </returns>
        public async Task<AddDatasetDataResponse> AddDatasetDataWithOptionsAsync(string agentSpace, string datasetName, AddDatasetDataRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataArray))
            {
                body["dataArray"] = request.DataArray;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddDatasetData",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/rows",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddDatasetDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Appends structured data rows to a specified dataset without requiring the client to construct SQL statements.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddDatasetDataRequest
        /// </param>
        /// 
        /// <returns>
        /// AddDatasetDataResponse
        /// </returns>
        public AddDatasetDataResponse AddDatasetData(string agentSpace, string datasetName, AddDatasetDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return AddDatasetDataWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Appends structured data rows to a specified dataset without requiring the client to construct SQL statements.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddDatasetDataRequest
        /// </param>
        /// 
        /// <returns>
        /// AddDatasetDataResponse
        /// </returns>
        public async Task<AddDatasetDataResponse> AddDatasetDataAsync(string agentSpace, string datasetName, AddDatasetDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await AddDatasetDataWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a pipeline run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelPipelineRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelPipelineRunResponse
        /// </returns>
        public CancelPipelineRunResponse CancelPipelineRunWithOptions(string agentSpace, string pipelineName, string runId, CancelPipelineRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelPipelineRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId) + "/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelPipelineRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a pipeline run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelPipelineRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelPipelineRunResponse
        /// </returns>
        public async Task<CancelPipelineRunResponse> CancelPipelineRunWithOptionsAsync(string agentSpace, string pipelineName, string runId, CancelPipelineRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelPipelineRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId) + "/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelPipelineRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a pipeline run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelPipelineRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelPipelineRunResponse
        /// </returns>
        public CancelPipelineRunResponse CancelPipelineRun(string agentSpace, string pipelineName, string runId, CancelPipelineRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CancelPipelineRunWithOptions(agentSpace, pipelineName, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a pipeline run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelPipelineRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelPipelineRunResponse
        /// </returns>
        public async Task<CancelPipelineRunResponse> CancelPipelineRunAsync(string agentSpace, string pipelineName, string runId, CancelPipelineRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CancelPipelineRunWithOptionsAsync(agentSpace, pipelineName, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSpaceResponse
        /// </returns>
        public CreateAgentSpaceResponse CreateAgentSpaceWithOptions(CreateAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                body["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CmsWorkspace))
            {
                body["cmsWorkspace"] = request.CmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MseNamespaceId))
            {
                body["mseNamespaceId"] = request.MseNamespaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                body["resourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrajectoryEmbeddingEnabled))
            {
                body["trajectoryEmbeddingEnabled"] = request.TrajectoryEmbeddingEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrajectoryStoreEnabled))
            {
                body["trajectoryStoreEnabled"] = request.TrajectoryStoreEnabled;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentSpaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSpaceResponse
        /// </returns>
        public async Task<CreateAgentSpaceResponse> CreateAgentSpaceWithOptionsAsync(CreateAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                body["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CmsWorkspace))
            {
                body["cmsWorkspace"] = request.CmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MseNamespaceId))
            {
                body["mseNamespaceId"] = request.MseNamespaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                body["resourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrajectoryEmbeddingEnabled))
            {
                body["trajectoryEmbeddingEnabled"] = request.TrajectoryEmbeddingEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrajectoryStoreEnabled))
            {
                body["trajectoryStoreEnabled"] = request.TrajectoryStoreEnabled;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentSpaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSpaceResponse
        /// </returns>
        public CreateAgentSpaceResponse CreateAgentSpace(CreateAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateAgentSpaceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSpaceResponse
        /// </returns>
        public async Task<CreateAgentSpaceResponse> CreateAgentSpaceAsync(CreateAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateAgentSpaceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message to a Loopie session and receives responses through Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, initialize <c>agentloop_bot</c> by using <c>CreateLoopieAgent</c> and call <c>CreateLoopieThread</c> to obtain the <c>threadId</c>. Use <c>action=create</c> for both the first question and follow-up questions. Read SSE events one by one, parse the JSON in <c>data</c>, and concatenate the text fragments in <c>messages[].contents[]</c> in order. Failures before the stream starts are returned as HTTP error responses. After the stream starts, you must handle <c>error</c> events.
        /// Sending concurrent <c>create</c> requests in the same session aborts the previous generation. Disconnecting does not actively stop the conversation. To reconnect, set the action to <c>reconnect</c>. To stop, set the action to <c>stop</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateChatResponse
        /// </returns>
        public CreateChatResponse CreateChatWithOptions(CreateChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalEmployeeName))
            {
                body["digitalEmployeeName"] = request.DigitalEmployeeName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Messages))
            {
                body["messages"] = request.Messages;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThreadId))
            {
                body["threadId"] = request.ThreadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Variables))
            {
                body["variables"] = request.Variables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateChat",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateChatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message to a Loopie session and receives responses through Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, initialize <c>agentloop_bot</c> by using <c>CreateLoopieAgent</c> and call <c>CreateLoopieThread</c> to obtain the <c>threadId</c>. Use <c>action=create</c> for both the first question and follow-up questions. Read SSE events one by one, parse the JSON in <c>data</c>, and concatenate the text fragments in <c>messages[].contents[]</c> in order. Failures before the stream starts are returned as HTTP error responses. After the stream starts, you must handle <c>error</c> events.
        /// Sending concurrent <c>create</c> requests in the same session aborts the previous generation. Disconnecting does not actively stop the conversation. To reconnect, set the action to <c>reconnect</c>. To stop, set the action to <c>stop</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateChatResponse
        /// </returns>
        public async Task<CreateChatResponse> CreateChatWithOptionsAsync(CreateChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalEmployeeName))
            {
                body["digitalEmployeeName"] = request.DigitalEmployeeName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Messages))
            {
                body["messages"] = request.Messages;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThreadId))
            {
                body["threadId"] = request.ThreadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Variables))
            {
                body["variables"] = request.Variables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateChat",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateChatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message to a Loopie session and receives responses through Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, initialize <c>agentloop_bot</c> by using <c>CreateLoopieAgent</c> and call <c>CreateLoopieThread</c> to obtain the <c>threadId</c>. Use <c>action=create</c> for both the first question and follow-up questions. Read SSE events one by one, parse the JSON in <c>data</c>, and concatenate the text fragments in <c>messages[].contents[]</c> in order. Failures before the stream starts are returned as HTTP error responses. After the stream starts, you must handle <c>error</c> events.
        /// Sending concurrent <c>create</c> requests in the same session aborts the previous generation. Disconnecting does not actively stop the conversation. To reconnect, set the action to <c>reconnect</c>. To stop, set the action to <c>stop</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateChatRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateChatResponse
        /// </returns>
        public CreateChatResponse CreateChat(CreateChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a message to a Loopie session and receives responses through Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, initialize <c>agentloop_bot</c> by using <c>CreateLoopieAgent</c> and call <c>CreateLoopieThread</c> to obtain the <c>threadId</c>. Use <c>action=create</c> for both the first question and follow-up questions. Read SSE events one by one, parse the JSON in <c>data</c>, and concatenate the text fragments in <c>messages[].contents[]</c> in order. Failures before the stream starts are returned as HTTP error responses. After the stream starts, you must handle <c>error</c> events.
        /// Sending concurrent <c>create</c> requests in the same session aborts the previous generation. Disconnecting does not actively stop the conversation. To reconnect, set the action to <c>reconnect</c>. To stop, set the action to <c>stop</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateChatRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateChatResponse
        /// </returns>
        public async Task<CreateChatResponse> CreateChatAsync(CreateChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreResponse
        /// </returns>
        public CreateContextStoreResponse CreateContextStoreWithOptions(string agentSpace, CreateContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextStoreName))
            {
                body["contextStoreName"] = request.ContextStoreName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                body["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateContextStoreResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreResponse
        /// </returns>
        public async Task<CreateContextStoreResponse> CreateContextStoreWithOptionsAsync(string agentSpace, CreateContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextStoreName))
            {
                body["contextStoreName"] = request.ContextStoreName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                body["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateContextStoreResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreResponse
        /// </returns>
        public CreateContextStoreResponse CreateContextStore(string agentSpace, CreateContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateContextStoreWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreResponse
        /// </returns>
        public async Task<CreateContextStoreResponse> CreateContextStoreAsync(string agentSpace, CreateContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateContextStoreWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreAPIKeyResponse
        /// </returns>
        public CreateContextStoreAPIKeyResponse CreateContextStoreAPIKeyWithOptions(string agentSpace, string contextStoreName, CreateContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateContextStoreAPIKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreAPIKeyResponse
        /// </returns>
        public async Task<CreateContextStoreAPIKeyResponse> CreateContextStoreAPIKeyWithOptionsAsync(string agentSpace, string contextStoreName, CreateContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateContextStoreAPIKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreAPIKeyResponse
        /// </returns>
        public CreateContextStoreAPIKeyResponse CreateContextStoreAPIKey(string agentSpace, string contextStoreName, CreateContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateContextStoreAPIKeyWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateContextStoreAPIKeyResponse
        /// </returns>
        public async Task<CreateContextStoreAPIKeyResponse> CreateContextStoreAPIKeyAsync(string agentSpace, string contextStoreName, CreateContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateContextStoreAPIKeyWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dataset and its field structure in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetResponse
        /// </returns>
        public CreateDatasetResponse CreateDatasetWithOptions(string agentSpace, CreateDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetName))
            {
                body["datasetName"] = request.DatasetName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                body["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TtlDays))
            {
                body["ttlDays"] = request.TtlDays;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDatasetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dataset and its field structure in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetResponse
        /// </returns>
        public async Task<CreateDatasetResponse> CreateDatasetWithOptionsAsync(string agentSpace, CreateDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetName))
            {
                body["datasetName"] = request.DatasetName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                body["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TtlDays))
            {
                body["ttlDays"] = request.TtlDays;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDatasetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dataset and its field structure in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetResponse
        /// </returns>
        public CreateDatasetResponse CreateDataset(string agentSpace, CreateDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateDatasetWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dataset and its field structure in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetResponse
        /// </returns>
        public async Task<CreateDatasetResponse> CreateDatasetAsync(string agentSpace, CreateDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateDatasetWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named historical version for a dataset in a specified agent workspace to preserve the historical state of the dataset. You can call ListDatasetVersions to query version information. When a version is no longer needed, you can call DeleteDatasetVersion to delete it.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetVersionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetVersionResponse
        /// </returns>
        public CreateDatasetVersionResponse CreateDatasetVersionWithOptions(string agentSpace, string datasetName, CreateDatasetVersionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDatasetVersion",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDatasetVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named historical version for a dataset in a specified agent workspace to preserve the historical state of the dataset. You can call ListDatasetVersions to query version information. When a version is no longer needed, you can call DeleteDatasetVersion to delete it.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetVersionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetVersionResponse
        /// </returns>
        public async Task<CreateDatasetVersionResponse> CreateDatasetVersionWithOptionsAsync(string agentSpace, string datasetName, CreateDatasetVersionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDatasetVersion",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDatasetVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named historical version for a dataset in a specified agent workspace to preserve the historical state of the dataset. You can call ListDatasetVersions to query version information. When a version is no longer needed, you can call DeleteDatasetVersion to delete it.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetVersionResponse
        /// </returns>
        public CreateDatasetVersionResponse CreateDatasetVersion(string agentSpace, string datasetName, CreateDatasetVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateDatasetVersionWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named historical version for a dataset in a specified agent workspace to preserve the historical state of the dataset. You can call ListDatasetVersions to query version information. When a version is no longer needed, you can call DeleteDatasetVersion to delete it.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDatasetVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDatasetVersionResponse
        /// </returns>
        public async Task<CreateDatasetVersionResponse> CreateDatasetVersionAsync(string agentSpace, string datasetName, CreateDatasetVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateDatasetVersionWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server verifies AgentSpace permissions, initializes evaluation result storage, checks the uniqueness of the task name, and asynchronously creates and executes an EvaluationRun based on taskMode and runStrategies.
        /// This operation is applicable for running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluationTaskResponse
        /// </returns>
        public CreateEvaluationTaskResponse CreateEvaluationTaskWithOptions(string agentSpace, CreateEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Channel))
            {
                body["channel"] = request.Channel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataFilter))
            {
                body["dataFilter"] = request.DataFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunStrategies))
            {
                body["runStrategies"] = request.RunStrategies;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tags))
            {
                body["tags"] = request.Tags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskMode))
            {
                body["taskMode"] = request.TaskMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                body["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server verifies AgentSpace permissions, initializes evaluation result storage, checks the uniqueness of the task name, and asynchronously creates and executes an EvaluationRun based on taskMode and runStrategies.
        /// This operation is applicable for running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluationTaskResponse
        /// </returns>
        public async Task<CreateEvaluationTaskResponse> CreateEvaluationTaskWithOptionsAsync(string agentSpace, CreateEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Channel))
            {
                body["channel"] = request.Channel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataFilter))
            {
                body["dataFilter"] = request.DataFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunStrategies))
            {
                body["runStrategies"] = request.RunStrategies;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tags))
            {
                body["tags"] = request.Tags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskMode))
            {
                body["taskMode"] = request.TaskMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                body["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server verifies AgentSpace permissions, initializes evaluation result storage, checks the uniqueness of the task name, and asynchronously creates and executes an EvaluationRun based on taskMode and runStrategies.
        /// This operation is applicable for running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluationTaskResponse
        /// </returns>
        public CreateEvaluationTaskResponse CreateEvaluationTask(string agentSpace, CreateEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateEvaluationTaskWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server verifies AgentSpace permissions, initializes evaluation result storage, checks the uniqueness of the task name, and asynchronously creates and executes an EvaluationRun based on taskMode and runStrategies.
        /// This operation is applicable for running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluationTaskResponse
        /// </returns>
        public async Task<CreateEvaluationTaskResponse> CreateEvaluationTaskAsync(string agentSpace, CreateEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateEvaluationTaskWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorResponse
        /// </returns>
        public CreateEvaluatorResponse CreateEvaluatorWithOptions(string agentSpace, CreateEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Annotations))
            {
                body["annotations"] = request.Annotations;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MetricName))
            {
                body["metricName"] = request.MetricName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluatorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorResponse
        /// </returns>
        public async Task<CreateEvaluatorResponse> CreateEvaluatorWithOptionsAsync(string agentSpace, CreateEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Annotations))
            {
                body["annotations"] = request.Annotations;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MetricName))
            {
                body["metricName"] = request.MetricName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluatorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorResponse
        /// </returns>
        public CreateEvaluatorResponse CreateEvaluator(string agentSpace, CreateEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateEvaluatorWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorResponse
        /// </returns>
        public async Task<CreateEvaluatorResponse> CreateEvaluatorAsync(string agentSpace, CreateEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateEvaluatorWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorSkillResponse
        /// </returns>
        public CreateEvaluatorSkillResponse CreateEvaluatorSkillWithOptions(string name, CreateEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enable))
            {
                body["enable"] = request.Enable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                body["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Files))
            {
                body["files"] = request.Files;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkillName))
            {
                body["skillName"] = request.SkillName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluatorSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorSkillResponse
        /// </returns>
        public async Task<CreateEvaluatorSkillResponse> CreateEvaluatorSkillWithOptionsAsync(string name, CreateEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enable))
            {
                body["enable"] = request.Enable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                body["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Files))
            {
                body["files"] = request.Files;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkillName))
            {
                body["skillName"] = request.SkillName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEvaluatorSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorSkillResponse
        /// </returns>
        public CreateEvaluatorSkillResponse CreateEvaluatorSkill(string name, CreateEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateEvaluatorSkillWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEvaluatorSkillResponse
        /// </returns>
        public async Task<CreateEvaluatorSkillResponse> CreateEvaluatorSkillAsync(string name, CreateEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateEvaluatorSkillWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentPlan to create an experiment plan in a specified AgentSpace. This operation is used to define the configuration for an offline or online experiment, including the data source, optional evaluators, and experiment groups required for online experiments. After the plan is created, call CreateExperimentRun to initiate the execution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentPlanResponse
        /// </returns>
        public CreateExperimentPlanResponse CreateExperimentPlanWithOptions(string agentSpace, CreateExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                body["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetVersion))
            {
                body["datasetVersion"] = request.DatasetVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentType))
            {
                body["experimentType"] = request.ExperimentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Experiments))
            {
                body["experiments"] = request.Experiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                body["planName"] = request.PlanName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuerySql))
            {
                body["querySql"] = request.QuerySql;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SelectedItemIds))
            {
                body["selectedItemIds"] = request.SelectedItemIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExperimentPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentPlan to create an experiment plan in a specified AgentSpace. This operation is used to define the configuration for an offline or online experiment, including the data source, optional evaluators, and experiment groups required for online experiments. After the plan is created, call CreateExperimentRun to initiate the execution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentPlanResponse
        /// </returns>
        public async Task<CreateExperimentPlanResponse> CreateExperimentPlanWithOptionsAsync(string agentSpace, CreateExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                body["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetVersion))
            {
                body["datasetVersion"] = request.DatasetVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentType))
            {
                body["experimentType"] = request.ExperimentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Experiments))
            {
                body["experiments"] = request.Experiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                body["planName"] = request.PlanName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuerySql))
            {
                body["querySql"] = request.QuerySql;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SelectedItemIds))
            {
                body["selectedItemIds"] = request.SelectedItemIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExperimentPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentPlan to create an experiment plan in a specified AgentSpace. This operation is used to define the configuration for an offline or online experiment, including the data source, optional evaluators, and experiment groups required for online experiments. After the plan is created, call CreateExperimentRun to initiate the execution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentPlanResponse
        /// </returns>
        public CreateExperimentPlanResponse CreateExperimentPlan(string agentSpace, CreateExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateExperimentPlanWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentPlan to create an experiment plan in a specified AgentSpace. This operation is used to define the configuration for an offline or online experiment, including the data source, optional evaluators, and experiment groups required for online experiments. After the plan is created, call CreateExperimentRun to initiate the execution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentPlanResponse
        /// </returns>
        public async Task<CreateExperimentPlanResponse> CreateExperimentPlanAsync(string agentSpace, CreateExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateExperimentPlanWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an experiment.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentRun to initiate an experiment run based on an existing experiment plan. For online experiments, you typically only need to pass <c>experimentPlanId</c>. For offline experiments, you must pass <c>offlineExperiments</c> (1 to 5).</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentRunResponse
        /// </returns>
        public CreateExperimentRunResponse CreateExperimentRunWithOptions(string agentSpace, CreateExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedAt))
            {
                body["completedAt"] = request.CompletedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedTasks))
            {
                body["completedTasks"] = request.CompletedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutedAt))
            {
                body["executedAt"] = request.ExecutedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentPlanId))
            {
                body["experimentPlanId"] = request.ExperimentPlanId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FailedTasks))
            {
                body["failedTasks"] = request.FailedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfflineExperiments))
            {
                body["offlineExperiments"] = request.OfflineExperiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordName))
            {
                body["recordName"] = request.RecordName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TotalTasks))
            {
                body["totalTasks"] = request.TotalTasks;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/execute",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExperimentRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an experiment.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentRun to initiate an experiment run based on an existing experiment plan. For online experiments, you typically only need to pass <c>experimentPlanId</c>. For offline experiments, you must pass <c>offlineExperiments</c> (1 to 5).</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentRunResponse
        /// </returns>
        public async Task<CreateExperimentRunResponse> CreateExperimentRunWithOptionsAsync(string agentSpace, CreateExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedAt))
            {
                body["completedAt"] = request.CompletedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedTasks))
            {
                body["completedTasks"] = request.CompletedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutedAt))
            {
                body["executedAt"] = request.ExecutedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentPlanId))
            {
                body["experimentPlanId"] = request.ExperimentPlanId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FailedTasks))
            {
                body["failedTasks"] = request.FailedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfflineExperiments))
            {
                body["offlineExperiments"] = request.OfflineExperiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordName))
            {
                body["recordName"] = request.RecordName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TotalTasks))
            {
                body["totalTasks"] = request.TotalTasks;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/execute",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExperimentRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an experiment.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentRun to initiate an experiment run based on an existing experiment plan. For online experiments, you typically only need to pass <c>experimentPlanId</c>. For offline experiments, you must pass <c>offlineExperiments</c> (1 to 5).</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentRunResponse
        /// </returns>
        public CreateExperimentRunResponse CreateExperimentRun(string agentSpace, CreateExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateExperimentRunWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an experiment.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateExperimentRun to initiate an experiment run based on an existing experiment plan. For online experiments, you typically only need to pass <c>experimentPlanId</c>. For offline experiments, you must pass <c>offlineExperiments</c> (1 to 5).</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExperimentRunResponse
        /// </returns>
        public async Task<CreateExperimentRunResponse> CreateExperimentRunAsync(string agentSpace, CreateExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateExperimentRunWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGymResponse
        /// </returns>
        public CreateGymResponse CreateGymWithOptions(string agentSpace, CreateGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GymId))
            {
                body["gymId"] = request.GymId;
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
                Action = "CreateGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGymResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGymResponse
        /// </returns>
        public async Task<CreateGymResponse> CreateGymWithOptionsAsync(string agentSpace, CreateGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GymId))
            {
                body["gymId"] = request.GymId;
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
                Action = "CreateGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGymResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGymRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGymResponse
        /// </returns>
        public CreateGymResponse CreateGym(string agentSpace, CreateGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateGymWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGymRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGymResponse
        /// </returns>
        public async Task<CreateGymResponse> CreateGymAsync(string agentSpace, CreateGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateGymWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie agent for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call this operation once before using the global assistant for the first time, and set name to agentloop_bot. Repeatedly creating an agent with the same name under the same Alibaba Cloud account returns a success response and retains the existing configurations. After creation, you can call GetLoopieAgent to query the agent or call CreateLoopieThread to create a session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieAgentRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieAgentResponse
        /// </returns>
        public CreateLoopieAgentResponse CreateLoopieAgentWithOptions(CreateLoopieAgentRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieAgent",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie agent for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call this operation once before using the global assistant for the first time, and set name to agentloop_bot. Repeatedly creating an agent with the same name under the same Alibaba Cloud account returns a success response and retains the existing configurations. After creation, you can call GetLoopieAgent to query the agent or call CreateLoopieThread to create a session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieAgentRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieAgentResponse
        /// </returns>
        public async Task<CreateLoopieAgentResponse> CreateLoopieAgentWithOptionsAsync(CreateLoopieAgentRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieAgent",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie agent for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call this operation once before using the global assistant for the first time, and set name to agentloop_bot. Repeatedly creating an agent with the same name under the same Alibaba Cloud account returns a success response and retains the existing configurations. After creation, you can call GetLoopieAgent to query the agent or call CreateLoopieThread to create a session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieAgentResponse
        /// </returns>
        public CreateLoopieAgentResponse CreateLoopieAgent(CreateLoopieAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateLoopieAgentWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie agent for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call this operation once before using the global assistant for the first time, and set name to agentloop_bot. Repeatedly creating an agent with the same name under the same Alibaba Cloud account returns a success response and retains the existing configurations. After creation, you can call GetLoopieAgent to query the agent or call CreateLoopieThread to create a session.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieAgentResponse
        /// </returns>
        public async Task<CreateLoopieAgentResponse> CreateLoopieAgentAsync(CreateLoopieAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateLoopieAgentWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Requests temporary upload credentials to directly upload files to the Loopie artifact directory.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before the expire time, submit a form to the host by using OSS PostObject in multipart/form-data format, and ensure that the file field is placed at the end. The form key is the dir concatenated with the file name. The artifact path used for subsequent queries and downloads is the artifactPath concatenated with the file name. The file size cannot exceed maxSize. Files with the same name in the same directory are overwritten. Use a unique subdirectory or file name, keep the upload credentials secure, and do not write them to logs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieArtifactUploadTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieArtifactUploadTokenResponse
        /// </returns>
        public CreateLoopieArtifactUploadTokenResponse CreateLoopieArtifactUploadTokenWithOptions(CreateLoopieArtifactUploadTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                body["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieArtifactUploadToken",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agent/artifact/uploadToken",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieArtifactUploadTokenResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Requests temporary upload credentials to directly upload files to the Loopie artifact directory.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before the expire time, submit a form to the host by using OSS PostObject in multipart/form-data format, and ensure that the file field is placed at the end. The form key is the dir concatenated with the file name. The artifact path used for subsequent queries and downloads is the artifactPath concatenated with the file name. The file size cannot exceed maxSize. Files with the same name in the same directory are overwritten. Use a unique subdirectory or file name, keep the upload credentials secure, and do not write them to logs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieArtifactUploadTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieArtifactUploadTokenResponse
        /// </returns>
        public async Task<CreateLoopieArtifactUploadTokenResponse> CreateLoopieArtifactUploadTokenWithOptionsAsync(CreateLoopieArtifactUploadTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                body["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieArtifactUploadToken",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agent/artifact/uploadToken",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieArtifactUploadTokenResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Requests temporary upload credentials to directly upload files to the Loopie artifact directory.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before the expire time, submit a form to the host by using OSS PostObject in multipart/form-data format, and ensure that the file field is placed at the end. The form key is the dir concatenated with the file name. The artifact path used for subsequent queries and downloads is the artifactPath concatenated with the file name. The file size cannot exceed maxSize. Files with the same name in the same directory are overwritten. Use a unique subdirectory or file name, keep the upload credentials secure, and do not write them to logs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieArtifactUploadTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieArtifactUploadTokenResponse
        /// </returns>
        public CreateLoopieArtifactUploadTokenResponse CreateLoopieArtifactUploadToken(CreateLoopieArtifactUploadTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateLoopieArtifactUploadTokenWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Requests temporary upload credentials to directly upload files to the Loopie artifact directory.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before the expire time, submit a form to the host by using OSS PostObject in multipart/form-data format, and ensure that the file field is placed at the end. The form key is the dir concatenated with the file name. The artifact path used for subsequent queries and downloads is the artifactPath concatenated with the file name. The file size cannot exceed maxSize. Files with the same name in the same directory are overwritten. Use a unique subdirectory or file name, keep the upload credentials secure, and do not write them to logs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieArtifactUploadTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieArtifactUploadTokenResponse
        /// </returns>
        public async Task<CreateLoopieArtifactUploadTokenResponse> CreateLoopieArtifactUploadTokenAsync(CreateLoopieArtifactUploadTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateLoopieArtifactUploadTokenWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie session and returns the session ID used to send messages and query history.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before using this operation for the first time, call <c>CreateLoopieAgent</c> to initialize <c>agentloop_bot</c>. In <c>attributes</c>, <c>agentspace</c>, <c>entry_type</c> (fixed to <c>global_assistant</c>), and <c>business_region</c> are required. Save the returned <c>threadId</c> and reuse it in subsequent conversations. Repeated calls create multiple sessions.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieThreadRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieThreadResponse
        /// </returns>
        public CreateLoopieThreadResponse CreateLoopieThreadWithOptions(string name, CreateLoopieThreadRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Agentspace))
            {
                body["agentspace"] = request.Agentspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Attributes))
            {
                body["attributes"] = request.Attributes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Variables))
            {
                body["variables"] = request.Variables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieThread",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieThreadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie session and returns the session ID used to send messages and query history.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before using this operation for the first time, call <c>CreateLoopieAgent</c> to initialize <c>agentloop_bot</c>. In <c>attributes</c>, <c>agentspace</c>, <c>entry_type</c> (fixed to <c>global_assistant</c>), and <c>business_region</c> are required. Save the returned <c>threadId</c> and reuse it in subsequent conversations. Repeated calls create multiple sessions.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieThreadRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieThreadResponse
        /// </returns>
        public async Task<CreateLoopieThreadResponse> CreateLoopieThreadWithOptionsAsync(string name, CreateLoopieThreadRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Agentspace))
            {
                body["agentspace"] = request.Agentspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Attributes))
            {
                body["attributes"] = request.Attributes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Variables))
            {
                body["variables"] = request.Variables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateLoopieThread",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateLoopieThreadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie session and returns the session ID used to send messages and query history.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before using this operation for the first time, call <c>CreateLoopieAgent</c> to initialize <c>agentloop_bot</c>. In <c>attributes</c>, <c>agentspace</c>, <c>entry_type</c> (fixed to <c>global_assistant</c>), and <c>business_region</c> are required. Save the returned <c>threadId</c> and reuse it in subsequent conversations. Repeated calls create multiple sessions.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieThreadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieThreadResponse
        /// </returns>
        public CreateLoopieThreadResponse CreateLoopieThread(string name, CreateLoopieThreadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateLoopieThreadWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a Loopie session and returns the session ID used to send messages and query history.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before using this operation for the first time, call <c>CreateLoopieAgent</c> to initialize <c>agentloop_bot</c>. In <c>attributes</c>, <c>agentspace</c>, <c>entry_type</c> (fixed to <c>global_assistant</c>), and <c>business_region</c> are required. Save the returned <c>threadId</c> and reuse it in subsequent conversations. Repeated calls create multiple sessions.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateLoopieThreadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateLoopieThreadResponse
        /// </returns>
        public async Task<CreateLoopieThreadResponse> CreateLoopieThreadAsync(string name, CreateLoopieThreadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateLoopieThreadWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a synchronous multimodal evaluation on a single image or audio/video file and directly returns the score.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMultiModalTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMultiModalTaskResponse
        /// </returns>
        public CreateMultiModalTaskResponse CreateMultiModalTaskWithOptions(CreateMultiModalTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                body["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Args))
            {
                body["args"] = request.Args;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Arn))
            {
                body["arn"] = request.Arn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorRef))
            {
                body["evaluatorRef"] = request.EvaluatorRef;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                body["ossRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                body["prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                body["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMultiModalTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/media-processings",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMultiModalTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a synchronous multimodal evaluation on a single image or audio/video file and directly returns the score.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMultiModalTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMultiModalTaskResponse
        /// </returns>
        public async Task<CreateMultiModalTaskResponse> CreateMultiModalTaskWithOptionsAsync(CreateMultiModalTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                body["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Args))
            {
                body["args"] = request.Args;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Arn))
            {
                body["arn"] = request.Arn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorRef))
            {
                body["evaluatorRef"] = request.EvaluatorRef;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                body["ossRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                body["prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                body["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMultiModalTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/media-processings",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMultiModalTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a synchronous multimodal evaluation on a single image or audio/video file and directly returns the score.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMultiModalTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMultiModalTaskResponse
        /// </returns>
        public CreateMultiModalTaskResponse CreateMultiModalTask(CreateMultiModalTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateMultiModalTaskWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a synchronous multimodal evaluation on a single image or audio/video file and directly returns the score.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMultiModalTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMultiModalTaskResponse
        /// </returns>
        public async Task<CreateMultiModalTaskResponse> CreateMultiModalTaskAsync(CreateMultiModalTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateMultiModalTaskWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an optimization project and prepares associated resources. Returns 400 InvalidParameter if a parameter is invalid, 404 AgentSpaceNotExist if the space does not exist, and 409 OptimizationProjectAlreadyExist if the name or canonicalized dataset key is already in use. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, and 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizationProjectResponse
        /// </returns>
        public CreateOptimizationProjectResponse CreateOptimizationProjectWithOptions(string agentSpace, CreateOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectName))
            {
                body["projectName"] = request.ProjectName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizationProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an optimization project and prepares associated resources. Returns 400 InvalidParameter if a parameter is invalid, 404 AgentSpaceNotExist if the space does not exist, and 409 OptimizationProjectAlreadyExist if the name or canonicalized dataset key is already in use. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, and 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizationProjectResponse
        /// </returns>
        public async Task<CreateOptimizationProjectResponse> CreateOptimizationProjectWithOptionsAsync(string agentSpace, CreateOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectName))
            {
                body["projectName"] = request.ProjectName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizationProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an optimization project and prepares associated resources. Returns 400 InvalidParameter if a parameter is invalid, 404 AgentSpaceNotExist if the space does not exist, and 409 OptimizationProjectAlreadyExist if the name or canonicalized dataset key is already in use. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, and 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizationProjectResponse
        /// </returns>
        public CreateOptimizationProjectResponse CreateOptimizationProject(string agentSpace, CreateOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateOptimizationProjectWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates an optimization project and prepares associated resources. Returns 400 InvalidParameter if a parameter is invalid, 404 AgentSpaceNotExist if the space does not exist, and 409 OptimizationProjectAlreadyExist if the name or canonicalized dataset key is already in use. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, and 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizationProjectResponse
        /// </returns>
        public async Task<CreateOptimizationProjectResponse> CreateOptimizationProjectAsync(string agentSpace, CreateOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateOptimizationProjectWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a run for the specified optimization task and returns the run ID. When preview is set to true, an independent preview run is executed to generate candidate results and evidence. The preview run does not publish candidate artifacts or advance the formal run history.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeRunResponse
        /// </returns>
        public CreateOptimizeRunResponse CreateOptimizeRunWithOptions(string agentSpace, string optimizeTaskName, CreateOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Preview))
            {
                body["preview"] = request.Preview;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizeRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a run for the specified optimization task and returns the run ID. When preview is set to true, an independent preview run is executed to generate candidate results and evidence. The preview run does not publish candidate artifacts or advance the formal run history.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeRunResponse
        /// </returns>
        public async Task<CreateOptimizeRunResponse> CreateOptimizeRunWithOptionsAsync(string agentSpace, string optimizeTaskName, CreateOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Preview))
            {
                body["preview"] = request.Preview;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizeRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a run for the specified optimization task and returns the run ID. When preview is set to true, an independent preview run is executed to generate candidate results and evidence. The preview run does not publish candidate artifacts or advance the formal run history.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeRunResponse
        /// </returns>
        public CreateOptimizeRunResponse CreateOptimizeRun(string agentSpace, string optimizeTaskName, CreateOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateOptimizeRunWithOptions(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a run for the specified optimization task and returns the run ID. When preview is set to true, an independent preview run is executed to generate candidate results and evidence. The preview run does not publish candidate artifacts or advance the formal run history.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeRunResponse
        /// </returns>
        public async Task<CreateOptimizeRunResponse> CreateOptimizeRunAsync(string agentSpace, string optimizeTaskName, CreateOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateOptimizeRunWithOptionsAsync(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization task in a specified AgentSpace, and configures the task type, status, and type-specific parameters. Optional prompts only support inline Markdown.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeTaskResponse
        /// </returns>
        public CreateOptimizeTaskResponse CreateOptimizeTaskWithOptions(string agentSpace, CreateOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OptimizeTaskName))
            {
                body["optimizeTaskName"] = request.OptimizeTaskName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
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
                Action = "CreateOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizeTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization task in a specified AgentSpace, and configures the task type, status, and type-specific parameters. Optional prompts only support inline Markdown.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeTaskResponse
        /// </returns>
        public async Task<CreateOptimizeTaskResponse> CreateOptimizeTaskWithOptionsAsync(string agentSpace, CreateOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OptimizeTaskName))
            {
                body["optimizeTaskName"] = request.OptimizeTaskName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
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
                Action = "CreateOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOptimizeTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization task in a specified AgentSpace, and configures the task type, status, and type-specific parameters. Optional prompts only support inline Markdown.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeTaskResponse
        /// </returns>
        public CreateOptimizeTaskResponse CreateOptimizeTask(string agentSpace, CreateOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateOptimizeTaskWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an optimization task in a specified AgentSpace, and configures the task type, status, and type-specific parameters. Optional prompts only support inline Markdown.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOptimizeTaskResponse
        /// </returns>
        public async Task<CreateOptimizeTaskResponse> CreateOptimizeTaskAsync(string agentSpace, CreateOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateOptimizeTaskWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a pipeline. When an OSS data source is used, an import task is asynchronously executed after the pipeline is created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>OSS import</h2>
        /// <list type="bullet">
        /// <item><description>Set <c>source.type</c> to <c>oss</c>, and specify <c>format</c>, <c>region</c>, <c>roleArn</c>, and <c>uri</c> in <c>source.oss</c>. Omit <c>source.inputFields</c>. For <c>formatOptions</c>, you can only omit it or pass an empty object <c>{}</c>.</description></item>
        /// <item><description>Valid values for <c>format</c>: <c>media</c> (audio and video), <c>mcap</c> (MCAP), and <c>lerobot</c> (LeRobot). To import data directly, set <c>pipeline.nodes</c> to <c>[]</c>. Audio and video (<c>media</c>) and MCAP (<c>mcap</c>) only support the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The <c>id</c> of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>Set <c>sink.type</c> to <c>dataset</c>, and specify an existing dataset in the same agent space by using <c>sink.dataset</c>. The destination dataset must contain all output fields, and the field types must be compatible. You can call <c>PreviewPipeline</c> to view the output fields first.</description></item>
        /// <item><description>Set <c>executePolicy.mode</c> to <c>RunOnce</c>. You can omit <c>runOnce</c>. OSS import ignores time windows. If a time field is passed, the value must be an integer.</description></item>
        /// <item><description>The import scope is re-determined upon submission. During formal execution, the service first checks whether the audio, video, and MCAP files exist, are non-empty, and are readable, and then processes each record. A successful preview does not guarantee that the files can be imported.</description></item>
        /// <item><description>A successful creation indicates that the asynchronous task has been accepted. Use the pipeline name to call <c>ListPipelineRuns</c> to query the import progress and results.</description></item>
        /// </list>
        /// <h3>Sample OSS creation request</h3>
        /// <pre><code class="language-json">{
        ///   &quot;pipelineName&quot;: &quot;robot_import_example&quot;,
        ///   &quot;pipeline&quot;: {&quot;nodes&quot;: []},
        ///   &quot;source&quot;: {&quot;type&quot;: &quot;oss&quot;, &quot;oss&quot;: {&quot;format&quot;: &quot;lerobot&quot;, &quot;region&quot;: &quot;cn-beijing&quot;, &quot;roleArn&quot;: &quot;acs:ram::1234567890123456:role/oss-reader&quot;, &quot;uri&quot;: &quot;oss://example-bucket/robot-datasets/&quot;}},
        ///   &quot;sink&quot;: {&quot;type&quot;: &quot;dataset&quot;, &quot;dataset&quot;: {&quot;agentSpace&quot;: &quot;my-agent-space&quot;, &quot;dataset&quot;: &quot;robot-import-target&quot;}},
        ///   &quot;executePolicy&quot;: {&quot;mode&quot;: &quot;RunOnce&quot;}
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreatePipelineResponse
        /// </returns>
        public CreatePipelineResponse CreatePipelineWithOptions(string agentSpace, CreatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutePolicy))
            {
                body["executePolicy"] = request.ExecutePolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineKind))
            {
                body["pipelineKind"] = request.PipelineKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sink))
            {
                body["sink"] = request.Sink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreatePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a pipeline. When an OSS data source is used, an import task is asynchronously executed after the pipeline is created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>OSS import</h2>
        /// <list type="bullet">
        /// <item><description>Set <c>source.type</c> to <c>oss</c>, and specify <c>format</c>, <c>region</c>, <c>roleArn</c>, and <c>uri</c> in <c>source.oss</c>. Omit <c>source.inputFields</c>. For <c>formatOptions</c>, you can only omit it or pass an empty object <c>{}</c>.</description></item>
        /// <item><description>Valid values for <c>format</c>: <c>media</c> (audio and video), <c>mcap</c> (MCAP), and <c>lerobot</c> (LeRobot). To import data directly, set <c>pipeline.nodes</c> to <c>[]</c>. Audio and video (<c>media</c>) and MCAP (<c>mcap</c>) only support the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The <c>id</c> of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>Set <c>sink.type</c> to <c>dataset</c>, and specify an existing dataset in the same agent space by using <c>sink.dataset</c>. The destination dataset must contain all output fields, and the field types must be compatible. You can call <c>PreviewPipeline</c> to view the output fields first.</description></item>
        /// <item><description>Set <c>executePolicy.mode</c> to <c>RunOnce</c>. You can omit <c>runOnce</c>. OSS import ignores time windows. If a time field is passed, the value must be an integer.</description></item>
        /// <item><description>The import scope is re-determined upon submission. During formal execution, the service first checks whether the audio, video, and MCAP files exist, are non-empty, and are readable, and then processes each record. A successful preview does not guarantee that the files can be imported.</description></item>
        /// <item><description>A successful creation indicates that the asynchronous task has been accepted. Use the pipeline name to call <c>ListPipelineRuns</c> to query the import progress and results.</description></item>
        /// </list>
        /// <h3>Sample OSS creation request</h3>
        /// <pre><code class="language-json">{
        ///   &quot;pipelineName&quot;: &quot;robot_import_example&quot;,
        ///   &quot;pipeline&quot;: {&quot;nodes&quot;: []},
        ///   &quot;source&quot;: {&quot;type&quot;: &quot;oss&quot;, &quot;oss&quot;: {&quot;format&quot;: &quot;lerobot&quot;, &quot;region&quot;: &quot;cn-beijing&quot;, &quot;roleArn&quot;: &quot;acs:ram::1234567890123456:role/oss-reader&quot;, &quot;uri&quot;: &quot;oss://example-bucket/robot-datasets/&quot;}},
        ///   &quot;sink&quot;: {&quot;type&quot;: &quot;dataset&quot;, &quot;dataset&quot;: {&quot;agentSpace&quot;: &quot;my-agent-space&quot;, &quot;dataset&quot;: &quot;robot-import-target&quot;}},
        ///   &quot;executePolicy&quot;: {&quot;mode&quot;: &quot;RunOnce&quot;}
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreatePipelineResponse
        /// </returns>
        public async Task<CreatePipelineResponse> CreatePipelineWithOptionsAsync(string agentSpace, CreatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutePolicy))
            {
                body["executePolicy"] = request.ExecutePolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineKind))
            {
                body["pipelineKind"] = request.PipelineKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sink))
            {
                body["sink"] = request.Sink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreatePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a pipeline. When an OSS data source is used, an import task is asynchronously executed after the pipeline is created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>OSS import</h2>
        /// <list type="bullet">
        /// <item><description>Set <c>source.type</c> to <c>oss</c>, and specify <c>format</c>, <c>region</c>, <c>roleArn</c>, and <c>uri</c> in <c>source.oss</c>. Omit <c>source.inputFields</c>. For <c>formatOptions</c>, you can only omit it or pass an empty object <c>{}</c>.</description></item>
        /// <item><description>Valid values for <c>format</c>: <c>media</c> (audio and video), <c>mcap</c> (MCAP), and <c>lerobot</c> (LeRobot). To import data directly, set <c>pipeline.nodes</c> to <c>[]</c>. Audio and video (<c>media</c>) and MCAP (<c>mcap</c>) only support the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The <c>id</c> of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>Set <c>sink.type</c> to <c>dataset</c>, and specify an existing dataset in the same agent space by using <c>sink.dataset</c>. The destination dataset must contain all output fields, and the field types must be compatible. You can call <c>PreviewPipeline</c> to view the output fields first.</description></item>
        /// <item><description>Set <c>executePolicy.mode</c> to <c>RunOnce</c>. You can omit <c>runOnce</c>. OSS import ignores time windows. If a time field is passed, the value must be an integer.</description></item>
        /// <item><description>The import scope is re-determined upon submission. During formal execution, the service first checks whether the audio, video, and MCAP files exist, are non-empty, and are readable, and then processes each record. A successful preview does not guarantee that the files can be imported.</description></item>
        /// <item><description>A successful creation indicates that the asynchronous task has been accepted. Use the pipeline name to call <c>ListPipelineRuns</c> to query the import progress and results.</description></item>
        /// </list>
        /// <h3>Sample OSS creation request</h3>
        /// <pre><code class="language-json">{
        ///   &quot;pipelineName&quot;: &quot;robot_import_example&quot;,
        ///   &quot;pipeline&quot;: {&quot;nodes&quot;: []},
        ///   &quot;source&quot;: {&quot;type&quot;: &quot;oss&quot;, &quot;oss&quot;: {&quot;format&quot;: &quot;lerobot&quot;, &quot;region&quot;: &quot;cn-beijing&quot;, &quot;roleArn&quot;: &quot;acs:ram::1234567890123456:role/oss-reader&quot;, &quot;uri&quot;: &quot;oss://example-bucket/robot-datasets/&quot;}},
        ///   &quot;sink&quot;: {&quot;type&quot;: &quot;dataset&quot;, &quot;dataset&quot;: {&quot;agentSpace&quot;: &quot;my-agent-space&quot;, &quot;dataset&quot;: &quot;robot-import-target&quot;}},
        ///   &quot;executePolicy&quot;: {&quot;mode&quot;: &quot;RunOnce&quot;}
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// CreatePipelineResponse
        /// </returns>
        public CreatePipelineResponse CreatePipeline(string agentSpace, CreatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreatePipelineWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a pipeline. When an OSS data source is used, an import task is asynchronously executed after the pipeline is created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>OSS import</h2>
        /// <list type="bullet">
        /// <item><description>Set <c>source.type</c> to <c>oss</c>, and specify <c>format</c>, <c>region</c>, <c>roleArn</c>, and <c>uri</c> in <c>source.oss</c>. Omit <c>source.inputFields</c>. For <c>formatOptions</c>, you can only omit it or pass an empty object <c>{}</c>.</description></item>
        /// <item><description>Valid values for <c>format</c>: <c>media</c> (audio and video), <c>mcap</c> (MCAP), and <c>lerobot</c> (LeRobot). To import data directly, set <c>pipeline.nodes</c> to <c>[]</c>. Audio and video (<c>media</c>) and MCAP (<c>mcap</c>) only support the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The <c>id</c> of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>Set <c>sink.type</c> to <c>dataset</c>, and specify an existing dataset in the same agent space by using <c>sink.dataset</c>. The destination dataset must contain all output fields, and the field types must be compatible. You can call <c>PreviewPipeline</c> to view the output fields first.</description></item>
        /// <item><description>Set <c>executePolicy.mode</c> to <c>RunOnce</c>. You can omit <c>runOnce</c>. OSS import ignores time windows. If a time field is passed, the value must be an integer.</description></item>
        /// <item><description>The import scope is re-determined upon submission. During formal execution, the service first checks whether the audio, video, and MCAP files exist, are non-empty, and are readable, and then processes each record. A successful preview does not guarantee that the files can be imported.</description></item>
        /// <item><description>A successful creation indicates that the asynchronous task has been accepted. Use the pipeline name to call <c>ListPipelineRuns</c> to query the import progress and results.</description></item>
        /// </list>
        /// <h3>Sample OSS creation request</h3>
        /// <pre><code class="language-json">{
        ///   &quot;pipelineName&quot;: &quot;robot_import_example&quot;,
        ///   &quot;pipeline&quot;: {&quot;nodes&quot;: []},
        ///   &quot;source&quot;: {&quot;type&quot;: &quot;oss&quot;, &quot;oss&quot;: {&quot;format&quot;: &quot;lerobot&quot;, &quot;region&quot;: &quot;cn-beijing&quot;, &quot;roleArn&quot;: &quot;acs:ram::1234567890123456:role/oss-reader&quot;, &quot;uri&quot;: &quot;oss://example-bucket/robot-datasets/&quot;}},
        ///   &quot;sink&quot;: {&quot;type&quot;: &quot;dataset&quot;, &quot;dataset&quot;: {&quot;agentSpace&quot;: &quot;my-agent-space&quot;, &quot;dataset&quot;: &quot;robot-import-target&quot;}},
        ///   &quot;executePolicy&quot;: {&quot;mode&quot;: &quot;RunOnce&quot;}
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// CreatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// CreatePipelineResponse
        /// </returns>
        public async Task<CreatePipelineResponse> CreatePipelineAsync(string agentSpace, CreatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreatePipelineWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSpaceResponse
        /// </returns>
        public DeleteAgentSpaceResponse DeleteAgentSpaceWithOptions(string agentSpace, DeleteAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteCmsWorkspace))
            {
                query["deleteCmsWorkspace"] = request.DeleteCmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteMseNamespace))
            {
                query["deleteMseNamespace"] = request.DeleteMseNamespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteSlsProject))
            {
                query["deleteSlsProject"] = request.DeleteSlsProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentSpaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSpaceResponse
        /// </returns>
        public async Task<DeleteAgentSpaceResponse> DeleteAgentSpaceWithOptionsAsync(string agentSpace, DeleteAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteCmsWorkspace))
            {
                query["deleteCmsWorkspace"] = request.DeleteCmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteMseNamespace))
            {
                query["deleteMseNamespace"] = request.DeleteMseNamespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteSlsProject))
            {
                query["deleteSlsProject"] = request.DeleteSlsProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentSpaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSpaceResponse
        /// </returns>
        public DeleteAgentSpaceResponse DeleteAgentSpace(string agentSpace, DeleteAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteAgentSpaceWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSpaceResponse
        /// </returns>
        public async Task<DeleteAgentSpaceResponse> DeleteAgentSpaceAsync(string agentSpace, DeleteAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteAgentSpaceWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreResponse
        /// </returns>
        public DeleteContextStoreResponse DeleteContextStoreWithOptions(string agentSpace, string contextStoreName, DeleteContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteOutputDataset))
            {
                query["deleteOutputDataset"] = request.DeleteOutputDataset;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteContextStoreResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreResponse
        /// </returns>
        public async Task<DeleteContextStoreResponse> DeleteContextStoreWithOptionsAsync(string agentSpace, string contextStoreName, DeleteContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeleteOutputDataset))
            {
                query["deleteOutputDataset"] = request.DeleteOutputDataset;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteContextStoreResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreResponse
        /// </returns>
        public DeleteContextStoreResponse DeleteContextStore(string agentSpace, string contextStoreName, DeleteContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteContextStoreWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreResponse
        /// </returns>
        public async Task<DeleteContextStoreResponse> DeleteContextStoreAsync(string agentSpace, string contextStoreName, DeleteContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteContextStoreWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Delete an API key</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreAPIKeyResponse
        /// </returns>
        public DeleteContextStoreAPIKeyResponse DeleteContextStoreAPIKeyWithOptions(string agentSpace, string contextStoreName, string name, DeleteContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteContextStoreAPIKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Delete an API key</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreAPIKeyResponse
        /// </returns>
        public async Task<DeleteContextStoreAPIKeyResponse> DeleteContextStoreAPIKeyWithOptionsAsync(string agentSpace, string contextStoreName, string name, DeleteContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteContextStoreAPIKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Delete an API key</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreAPIKeyResponse
        /// </returns>
        public DeleteContextStoreAPIKeyResponse DeleteContextStoreAPIKey(string agentSpace, string contextStoreName, string name, DeleteContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteContextStoreAPIKeyWithOptions(agentSpace, contextStoreName, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Delete an API key</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteContextStoreAPIKeyResponse
        /// </returns>
        public async Task<DeleteContextStoreAPIKeyResponse> DeleteContextStoreAPIKeyAsync(string agentSpace, string contextStoreName, string name, DeleteContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteContextStoreAPIKeyWithOptionsAsync(agentSpace, contextStoreName, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a dataset.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetResponse
        /// </returns>
        public DeleteDatasetResponse DeleteDatasetWithOptions(string agentSpace, string datasetName, DeleteDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDatasetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a dataset.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetResponse
        /// </returns>
        public async Task<DeleteDatasetResponse> DeleteDatasetWithOptionsAsync(string agentSpace, string datasetName, DeleteDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDatasetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a dataset.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetResponse
        /// </returns>
        public DeleteDatasetResponse DeleteDataset(string agentSpace, string datasetName, DeleteDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteDatasetWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a dataset.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetResponse
        /// </returns>
        public async Task<DeleteDatasetResponse> DeleteDatasetAsync(string agentSpace, string datasetName, DeleteDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteDatasetWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical version of a dataset in a specified agent space. After the deletion, the version no longer appears in the list returned by ListDatasetVersions. This operation does not delete the dataset itself, current data, or other historical versions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetVersionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetVersionResponse
        /// </returns>
        public DeleteDatasetVersionResponse DeleteDatasetVersionWithOptions(string agentSpace, string datasetName, string version, DeleteDatasetVersionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDatasetVersion",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(version),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDatasetVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical version of a dataset in a specified agent space. After the deletion, the version no longer appears in the list returned by ListDatasetVersions. This operation does not delete the dataset itself, current data, or other historical versions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetVersionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetVersionResponse
        /// </returns>
        public async Task<DeleteDatasetVersionResponse> DeleteDatasetVersionWithOptionsAsync(string agentSpace, string datasetName, string version, DeleteDatasetVersionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDatasetVersion",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(version),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDatasetVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical version of a dataset in a specified agent space. After the deletion, the version no longer appears in the list returned by ListDatasetVersions. This operation does not delete the dataset itself, current data, or other historical versions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetVersionResponse
        /// </returns>
        public DeleteDatasetVersionResponse DeleteDatasetVersion(string agentSpace, string datasetName, string version, DeleteDatasetVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteDatasetVersionWithOptions(agentSpace, datasetName, version, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical version of a dataset in a specified agent space. After the deletion, the version no longer appears in the list returned by ListDatasetVersions. This operation does not delete the dataset itself, current data, or other historical versions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDatasetVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDatasetVersionResponse
        /// </returns>
        public async Task<DeleteDatasetVersionResponse> DeleteDatasetVersionAsync(string agentSpace, string datasetName, string version, DeleteDatasetVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteDatasetVersionWithOptionsAsync(agentSpace, datasetName, version, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationRunResponse
        /// </returns>
        public DeleteEvaluationRunResponse DeleteEvaluationRunWithOptions(string agentSpace, string taskId, string runId, DeleteEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluationRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationRunResponse
        /// </returns>
        public async Task<DeleteEvaluationRunResponse> DeleteEvaluationRunWithOptionsAsync(string agentSpace, string taskId, string runId, DeleteEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluationRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationRunResponse
        /// </returns>
        public DeleteEvaluationRunResponse DeleteEvaluationRun(string agentSpace, string taskId, string runId, DeleteEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteEvaluationRunWithOptions(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationRunResponse
        /// </returns>
        public async Task<DeleteEvaluationRunResponse> DeleteEvaluationRunAsync(string agentSpace, string taskId, string runId, DeleteEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteEvaluationRunWithOptionsAsync(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationTaskResponse
        /// </returns>
        public DeleteEvaluationTaskResponse DeleteEvaluationTaskWithOptions(string agentSpace, string taskId, DeleteEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationTaskResponse
        /// </returns>
        public async Task<DeleteEvaluationTaskResponse> DeleteEvaluationTaskWithOptionsAsync(string agentSpace, string taskId, DeleteEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationTaskResponse
        /// </returns>
        public DeleteEvaluationTaskResponse DeleteEvaluationTask(string agentSpace, string taskId, DeleteEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteEvaluationTaskWithOptions(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluationTaskResponse
        /// </returns>
        public async Task<DeleteEvaluationTaskResponse> DeleteEvaluationTaskAsync(string agentSpace, string taskId, DeleteEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteEvaluationTaskWithOptionsAsync(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorResponse
        /// </returns>
        public DeleteEvaluatorResponse DeleteEvaluatorWithOptions(string agentSpace, string name, DeleteEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluatorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorResponse
        /// </returns>
        public async Task<DeleteEvaluatorResponse> DeleteEvaluatorWithOptionsAsync(string agentSpace, string name, DeleteEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluatorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorResponse
        /// </returns>
        public DeleteEvaluatorResponse DeleteEvaluator(string agentSpace, string name, DeleteEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteEvaluatorWithOptions(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorResponse
        /// </returns>
        public async Task<DeleteEvaluatorResponse> DeleteEvaluatorAsync(string agentSpace, string name, DeleteEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteEvaluatorWithOptionsAsync(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorSkillResponse
        /// </returns>
        public DeleteEvaluatorSkillResponse DeleteEvaluatorSkillWithOptions(string name, string skillName, DeleteEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluatorSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorSkillResponse
        /// </returns>
        public async Task<DeleteEvaluatorSkillResponse> DeleteEvaluatorSkillWithOptionsAsync(string name, string skillName, DeleteEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEvaluatorSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorSkillResponse
        /// </returns>
        public DeleteEvaluatorSkillResponse DeleteEvaluatorSkill(string name, string skillName, DeleteEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteEvaluatorSkillWithOptions(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEvaluatorSkillResponse
        /// </returns>
        public async Task<DeleteEvaluatorSkillResponse> DeleteEvaluatorSkillAsync(string name, string skillName, DeleteEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteEvaluatorSkillWithOptionsAsync(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentPlan to delete a specified experiment plan. After deletion, no new executions can be initiated based on this plan. Existing experiment records can still be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentPlanResponse
        /// </returns>
        public DeleteExperimentPlanResponse DeleteExperimentPlanWithOptions(string agentSpace, string planId, DeleteExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExperimentPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentPlan to delete a specified experiment plan. After deletion, no new executions can be initiated based on this plan. Existing experiment records can still be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentPlanResponse
        /// </returns>
        public async Task<DeleteExperimentPlanResponse> DeleteExperimentPlanWithOptionsAsync(string agentSpace, string planId, DeleteExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExperimentPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentPlan to delete a specified experiment plan. After deletion, no new executions can be initiated based on this plan. Existing experiment records can still be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentPlanResponse
        /// </returns>
        public DeleteExperimentPlanResponse DeleteExperimentPlan(string agentSpace, string planId, DeleteExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteExperimentPlanWithOptions(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentPlan to delete a specified experiment plan. After deletion, no new executions can be initiated based on this plan. Existing experiment records can still be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentPlanResponse
        /// </returns>
        public async Task<DeleteExperimentPlanResponse> DeleteExperimentPlanAsync(string agentSpace, string planId, DeleteExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteExperimentPlanWithOptionsAsync(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment record.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentRun to delete a specified experiment run record. Deleting a record does not delete the experiment plan to which it belongs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentRunResponse
        /// </returns>
        public DeleteExperimentRunResponse DeleteExperimentRunWithOptions(string agentSpace, string recordId, DeleteExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExperimentRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment record.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentRun to delete a specified experiment run record. Deleting a record does not delete the experiment plan to which it belongs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentRunResponse
        /// </returns>
        public async Task<DeleteExperimentRunResponse> DeleteExperimentRunWithOptionsAsync(string agentSpace, string recordId, DeleteExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExperimentRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment record.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentRun to delete a specified experiment run record. Deleting a record does not delete the experiment plan to which it belongs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentRunResponse
        /// </returns>
        public DeleteExperimentRunResponse DeleteExperimentRun(string agentSpace, string recordId, DeleteExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteExperimentRunWithOptions(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an experiment record.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls DeleteExperimentRun to delete a specified experiment run record. Deleting a record does not delete the experiment plan to which it belongs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExperimentRunResponse
        /// </returns>
        public async Task<DeleteExperimentRunResponse> DeleteExperimentRunAsync(string agentSpace, string recordId, DeleteExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteExperimentRunWithOptionsAsync(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGymResponse
        /// </returns>
        public DeleteGymResponse DeleteGymWithOptions(string agentSpace, string gymId, DeleteGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Force))
            {
                query["force"] = request.Force;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGymResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGymResponse
        /// </returns>
        public async Task<DeleteGymResponse> DeleteGymWithOptionsAsync(string agentSpace, string gymId, DeleteGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Force))
            {
                query["force"] = request.Force;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGymResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGymRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGymResponse
        /// </returns>
        public DeleteGymResponse DeleteGym(string agentSpace, string gymId, DeleteGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteGymWithOptions(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGymRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGymResponse
        /// </returns>
        public async Task<DeleteGymResponse> DeleteGymAsync(string agentSpace, string gymId, DeleteGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteGymWithOptionsAsync(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project and its self-managed exclusive nodes by name. By default, self-managed exclusive datasets are also deleted. External or shared resources are retained. If a project with the same name is recreated, subsequent requests apply to the new project. Returns deleted=true even if the project is already deleted or does not exist. Returns 404 AgentSpaceNotExist if the AgentSpace does not exist. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, or 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizationProjectResponse
        /// </returns>
        public DeleteOptimizationProjectResponse DeleteOptimizationProjectWithOptions(string agentSpace, string projectName, DeleteOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainData))
            {
                query["retainData"] = request.RetainData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteOptimizationProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project and its self-managed exclusive nodes by name. By default, self-managed exclusive datasets are also deleted. External or shared resources are retained. If a project with the same name is recreated, subsequent requests apply to the new project. Returns deleted=true even if the project is already deleted or does not exist. Returns 404 AgentSpaceNotExist if the AgentSpace does not exist. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, or 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizationProjectResponse
        /// </returns>
        public async Task<DeleteOptimizationProjectResponse> DeleteOptimizationProjectWithOptionsAsync(string agentSpace, string projectName, DeleteOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainData))
            {
                query["retainData"] = request.RetainData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteOptimizationProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project and its self-managed exclusive nodes by name. By default, self-managed exclusive datasets are also deleted. External or shared resources are retained. If a project with the same name is recreated, subsequent requests apply to the new project. Returns deleted=true even if the project is already deleted or does not exist. Returns 404 AgentSpaceNotExist if the AgentSpace does not exist. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, or 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizationProjectResponse
        /// </returns>
        public DeleteOptimizationProjectResponse DeleteOptimizationProject(string agentSpace, string projectName, DeleteOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteOptimizationProjectWithOptions(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project and its self-managed exclusive nodes by name. By default, self-managed exclusive datasets are also deleted. External or shared resources are retained. If a project with the same name is recreated, subsequent requests apply to the new project. Returns deleted=true even if the project is already deleted or does not exist. Returns 404 AgentSpaceNotExist if the AgentSpace does not exist. Returns 409 OptimizationProjectConflict if a resource status conflict occurs, or 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizationProjectResponse
        /// </returns>
        public async Task<DeleteOptimizationProjectResponse> DeleteOptimizationProjectAsync(string agentSpace, string projectName, DeleteOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteOptimizationProjectWithOptionsAsync(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization task in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizeTaskResponse
        /// </returns>
        public DeleteOptimizeTaskResponse DeleteOptimizeTaskWithOptions(string agentSpace, string optimizeTaskName, DeleteOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteOptimizeTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization task in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizeTaskResponse
        /// </returns>
        public async Task<DeleteOptimizeTaskResponse> DeleteOptimizeTaskWithOptionsAsync(string agentSpace, string optimizeTaskName, DeleteOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteOptimizeTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization task in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizeTaskResponse
        /// </returns>
        public DeleteOptimizeTaskResponse DeleteOptimizeTask(string agentSpace, string optimizeTaskName, DeleteOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteOptimizeTaskWithOptions(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an optimization task in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOptimizeTaskResponse
        /// </returns>
        public async Task<DeleteOptimizeTaskResponse> DeleteOptimizeTaskAsync(string agentSpace, string optimizeTaskName, DeleteOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteOptimizeTaskWithOptionsAsync(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeletePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineResponse
        /// </returns>
        public DeletePipelineResponse DeletePipelineWithOptions(string agentSpace, string pipelineName, DeletePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeletePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeletePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeletePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineResponse
        /// </returns>
        public async Task<DeletePipelineResponse> DeletePipelineWithOptionsAsync(string agentSpace, string pipelineName, DeletePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeletePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeletePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeletePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineResponse
        /// </returns>
        public DeletePipelineResponse DeletePipeline(string agentSpace, string pipelineName, DeletePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeletePipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeletePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineResponse
        /// </returns>
        public async Task<DeletePipelineResponse> DeletePipelineAsync(string agentSpace, string pipelineName, DeletePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeletePipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical user pipeline draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a single draft or published snapshot of a specified AgentSpace by draft ID. If the draft does not exist, the operation still returns a success response, and the deleted field indicates whether a record was actually deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeletePipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineDraftResponse
        /// </returns>
        public DeletePipelineDraftResponse DeletePipelineDraftWithOptions(string agentSpace, string draftId, DeletePipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeletePipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeletePipelineDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical user pipeline draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a single draft or published snapshot of a specified AgentSpace by draft ID. If the draft does not exist, the operation still returns a success response, and the deleted field indicates whether a record was actually deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeletePipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineDraftResponse
        /// </returns>
        public async Task<DeletePipelineDraftResponse> DeletePipelineDraftWithOptionsAsync(string agentSpace, string draftId, DeletePipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeletePipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeletePipelineDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical user pipeline draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a single draft or published snapshot of a specified AgentSpace by draft ID. If the draft does not exist, the operation still returns a success response, and the deleted field indicates whether a record was actually deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeletePipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineDraftResponse
        /// </returns>
        public DeletePipelineDraftResponse DeletePipelineDraft(string agentSpace, string draftId, DeletePipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeletePipelineDraftWithOptions(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a historical user pipeline draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a single draft or published snapshot of a specified AgentSpace by draft ID. If the draft does not exist, the operation still returns a success response, and the deleted field indicates whether a record was actually deleted.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeletePipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// DeletePipelineDraftResponse
        /// </returns>
        public async Task<DeletePipelineDraftResponse> DeletePipelineDraftAsync(string agentSpace, string draftId, DeletePipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeletePipelineDraftWithOptionsAsync(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries regions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public DescribeRegionsResponse DescribeRegionsWithOptions(DescribeRegionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRegions",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/regions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries regions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public async Task<DescribeRegionsResponse> DescribeRegionsWithOptionsAsync(DescribeRegionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRegions",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/regions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries regions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public DescribeRegionsResponse DescribeRegions(DescribeRegionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DescribeRegionsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries regions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public async Task<DescribeRegionsResponse> DescribeRegionsAsync(DescribeRegionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DescribeRegionsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a query statement.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server validates AgentSpace permissions, initializes evaluation result storage, checks task name uniqueness, and asynchronously creates and executes an EvaluationRun based on <c>taskMode</c> and <c>runStrategies</c>.
        /// This operation is applicable to running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteQueryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteQueryResponse
        /// </returns>
        public ExecuteQueryResponse ExecuteQueryWithOptions(string agentSpace, string datasetName, ExecuteQueryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnnotationFilter))
            {
                body["annotationFilter"] = request.AnnotationFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Length))
            {
                body["length"] = request.Length;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxOutputLength))
            {
                body["maxOutputLength"] = request.MaxOutputLength;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Offset))
            {
                body["offset"] = request.Offset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteQuery",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/query",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteQueryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a query statement.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server validates AgentSpace permissions, initializes evaluation result storage, checks task name uniqueness, and asynchronously creates and executes an EvaluationRun based on <c>taskMode</c> and <c>runStrategies</c>.
        /// This operation is applicable to running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteQueryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteQueryResponse
        /// </returns>
        public async Task<ExecuteQueryResponse> ExecuteQueryWithOptionsAsync(string agentSpace, string datasetName, ExecuteQueryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnnotationFilter))
            {
                body["annotationFilter"] = request.AnnotationFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Length))
            {
                body["length"] = request.Length;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxOutputLength))
            {
                body["maxOutputLength"] = request.MaxOutputLength;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Offset))
            {
                body["offset"] = request.Offset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteQuery",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/query",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteQueryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a query statement.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server validates AgentSpace permissions, initializes evaluation result storage, checks task name uniqueness, and asynchronously creates and executes an EvaluationRun based on <c>taskMode</c> and <c>runStrategies</c>.
        /// This operation is applicable to running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteQueryRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteQueryResponse
        /// </returns>
        public ExecuteQueryResponse ExecuteQuery(string agentSpace, string datasetName, ExecuteQueryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ExecuteQueryWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a query statement.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls CreateEvaluationTask to create an evaluation task in a specified AgentSpace. The server validates AgentSpace permissions, initializes evaluation result storage, checks task name uniqueness, and asynchronously creates and executes an EvaluationRun based on <c>taskMode</c> and <c>runStrategies</c>.
        /// This operation is applicable to running built-in or custom evaluators on Trace, Dataset, or SLS Log data. It supports two execution strategies: historical backfill and continuous evaluation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteQueryRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteQueryResponse
        /// </returns>
        public async Task<ExecuteQueryResponse> ExecuteQueryAsync(string agentSpace, string datasetName, ExecuteQueryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ExecuteQueryWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSpaceResponse
        /// </returns>
        public GetAgentSpaceResponse GetAgentSpaceWithOptions(string agentSpace, GetAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSpaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSpaceResponse
        /// </returns>
        public async Task<GetAgentSpaceResponse> GetAgentSpaceWithOptionsAsync(string agentSpace, GetAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSpaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSpaceResponse
        /// </returns>
        public GetAgentSpaceResponse GetAgentSpace(string agentSpace, GetAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetAgentSpaceWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSpaceResponse
        /// </returns>
        public async Task<GetAgentSpaceResponse> GetAgentSpaceAsync(string agentSpace, GetAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetAgentSpaceWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether an audit conversion object is selected.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>GET /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolates data by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>Reads only the conversion list of the corresponding type. It does not create audit configurations or check whether the conversion object is online or the conversion task is healthy.</description></item>
        /// <item><description>An HTTP 200 response returns the id and selected fields, excluding requestId. If the object is not selected or the current AgentSpace does not have an audit configuration, selected is set to false instead of returning a 404 error.</description></item>
        /// <item><description>An error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAuditConversionSourceResponse
        /// </returns>
        public GetAuditConversionSourceResponse GetAuditConversionSourceWithOptions(string agentSpace, string type, string instanceID, GetAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAuditConversionSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether an audit conversion object is selected.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>GET /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolates data by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>Reads only the conversion list of the corresponding type. It does not create audit configurations or check whether the conversion object is online or the conversion task is healthy.</description></item>
        /// <item><description>An HTTP 200 response returns the id and selected fields, excluding requestId. If the object is not selected or the current AgentSpace does not have an audit configuration, selected is set to false instead of returning a 404 error.</description></item>
        /// <item><description>An error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAuditConversionSourceResponse
        /// </returns>
        public async Task<GetAuditConversionSourceResponse> GetAuditConversionSourceWithOptionsAsync(string agentSpace, string type, string instanceID, GetAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAuditConversionSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether an audit conversion object is selected.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>GET /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolates data by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>Reads only the conversion list of the corresponding type. It does not create audit configurations or check whether the conversion object is online or the conversion task is healthy.</description></item>
        /// <item><description>An HTTP 200 response returns the id and selected fields, excluding requestId. If the object is not selected or the current AgentSpace does not have an audit configuration, selected is set to false instead of returning a 404 error.</description></item>
        /// <item><description>An error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAuditConversionSourceResponse
        /// </returns>
        public GetAuditConversionSourceResponse GetAuditConversionSource(string agentSpace, string type, string instanceID, GetAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetAuditConversionSourceWithOptions(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether an audit conversion object is selected.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>GET /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} contains only three required path parameters. It does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Isolates data by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>Reads only the conversion list of the corresponding type. It does not create audit configurations or check whether the conversion object is online or the conversion task is healthy.</description></item>
        /// <item><description>An HTTP 200 response returns the id and selected fields, excluding requestId. If the object is not selected or the current AgentSpace does not have an audit configuration, selected is set to false instead of returning a 404 error.</description></item>
        /// <item><description>An error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through as-is from the backend.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAuditConversionSourceResponse
        /// </returns>
        public async Task<GetAuditConversionSourceResponse> GetAuditConversionSourceAsync(string agentSpace, string type, string instanceID, GetAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetAuditConversionSourceWithOptionsAsync(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreResponse
        /// </returns>
        public GetContextStoreResponse GetContextStoreWithOptions(string agentSpace, string contextStoreName, GetContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetContextStoreResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreResponse
        /// </returns>
        public async Task<GetContextStoreResponse> GetContextStoreWithOptionsAsync(string agentSpace, string contextStoreName, GetContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetContextStoreResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreResponse
        /// </returns>
        public GetContextStoreResponse GetContextStore(string agentSpace, string contextStoreName, GetContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetContextStoreWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the context store.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreResponse
        /// </returns>
        public async Task<GetContextStoreResponse> GetContextStoreAsync(string agentSpace, string contextStoreName, GetContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetContextStoreWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreAPIKeyResponse
        /// </returns>
        public GetContextStoreAPIKeyResponse GetContextStoreAPIKeyWithOptions(string agentSpace, string contextStoreName, string name, GetContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetContextStoreAPIKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreAPIKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreAPIKeyResponse
        /// </returns>
        public async Task<GetContextStoreAPIKeyResponse> GetContextStoreAPIKeyWithOptionsAsync(string agentSpace, string contextStoreName, string name, GetContextStoreAPIKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetContextStoreAPIKey",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetContextStoreAPIKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreAPIKeyResponse
        /// </returns>
        public GetContextStoreAPIKeyResponse GetContextStoreAPIKey(string agentSpace, string contextStoreName, string name, GetContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetContextStoreAPIKeyWithOptions(agentSpace, contextStoreName, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetContextStoreAPIKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// GetContextStoreAPIKeyResponse
        /// </returns>
        public async Task<GetContextStoreAPIKeyResponse> GetContextStoreAPIKeyAsync(string agentSpace, string contextStoreName, string name, GetContextStoreAPIKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetContextStoreAPIKeyWithOptionsAsync(agentSpace, contextStoreName, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the description, field structure, labels, and favorite status of a dataset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If no version is specified, this operation queries the current dataset. If a created version number is provided, it queries the corresponding historical version. You can obtain the version list by calling ListDatasetVersions. The returned schema describes the field structure of the dataset. To read the data content, call ExecuteQuery.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDatasetResponse
        /// </returns>
        public GetDatasetResponse GetDatasetWithOptions(string agentSpace, string datasetName, GetDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDatasetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the description, field structure, labels, and favorite status of a dataset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If no version is specified, this operation queries the current dataset. If a created version number is provided, it queries the corresponding historical version. You can obtain the version list by calling ListDatasetVersions. The returned schema describes the field structure of the dataset. To read the data content, call ExecuteQuery.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDatasetResponse
        /// </returns>
        public async Task<GetDatasetResponse> GetDatasetWithOptionsAsync(string agentSpace, string datasetName, GetDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDatasetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the description, field structure, labels, and favorite status of a dataset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If no version is specified, this operation queries the current dataset. If a created version number is provided, it queries the corresponding historical version. You can obtain the version list by calling ListDatasetVersions. The returned schema describes the field structure of the dataset. To read the data content, call ExecuteQuery.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDatasetResponse
        /// </returns>
        public GetDatasetResponse GetDataset(string agentSpace, string datasetName, GetDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetDatasetWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the description, field structure, labels, and favorite status of a dataset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If no version is specified, this operation queries the current dataset. If a created version number is provided, it queries the corresponding historical version. You can obtain the version list by calling ListDatasetVersions. The returned schema describes the field structure of the dataset. To read the data content, call ExecuteQuery.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDatasetResponse
        /// </returns>
        public async Task<GetDatasetResponse> GetDatasetAsync(string agentSpace, string datasetName, GetDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetDatasetWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationRunResponse
        /// </returns>
        public GetEvaluationRunResponse GetEvaluationRunWithOptions(string agentSpace, string taskId, string runId, GetEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluationRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationRunResponse
        /// </returns>
        public async Task<GetEvaluationRunResponse> GetEvaluationRunWithOptionsAsync(string agentSpace, string taskId, string runId, GetEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluationRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationRunResponse
        /// </returns>
        public GetEvaluationRunResponse GetEvaluationRun(string agentSpace, string taskId, string runId, GetEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetEvaluationRunWithOptions(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationRunResponse
        /// </returns>
        public async Task<GetEvaluationRunResponse> GetEvaluationRunAsync(string agentSpace, string taskId, string runId, GetEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetEvaluationRunWithOptionsAsync(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationTaskResponse
        /// </returns>
        public GetEvaluationTaskResponse GetEvaluationTaskWithOptions(string agentSpace, string taskId, GetEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationTaskResponse
        /// </returns>
        public async Task<GetEvaluationTaskResponse> GetEvaluationTaskWithOptionsAsync(string agentSpace, string taskId, GetEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationTaskResponse
        /// </returns>
        public GetEvaluationTaskResponse GetEvaluationTask(string agentSpace, string taskId, GetEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetEvaluationTaskWithOptions(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluationTaskResponse
        /// </returns>
        public async Task<GetEvaluationTaskResponse> GetEvaluationTaskAsync(string agentSpace, string taskId, GetEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetEvaluationTaskWithOptionsAsync(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorResponse
        /// </returns>
        public GetEvaluatorResponse GetEvaluatorWithOptions(string agentSpace, string name, GetEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluatorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorResponse
        /// </returns>
        public async Task<GetEvaluatorResponse> GetEvaluatorWithOptionsAsync(string agentSpace, string name, GetEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluatorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorResponse
        /// </returns>
        public GetEvaluatorResponse GetEvaluator(string agentSpace, string name, GetEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetEvaluatorWithOptions(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorResponse
        /// </returns>
        public async Task<GetEvaluatorResponse> GetEvaluatorAsync(string agentSpace, string name, GetEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetEvaluatorWithOptionsAsync(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorSkillResponse
        /// </returns>
        public GetEvaluatorSkillResponse GetEvaluatorSkillWithOptions(string name, string skillName, GetEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluatorSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorSkillResponse
        /// </returns>
        public async Task<GetEvaluatorSkillResponse> GetEvaluatorSkillWithOptionsAsync(string name, string skillName, GetEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                query["version"] = request.Version;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEvaluatorSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorSkillResponse
        /// </returns>
        public GetEvaluatorSkillResponse GetEvaluatorSkill(string name, string skillName, GetEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetEvaluatorSkillWithOptions(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEvaluatorSkillResponse
        /// </returns>
        public async Task<GetEvaluatorSkillResponse> GetEvaluatorSkillAsync(string name, string skillName, GetEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetEvaluatorSkillWithOptionsAsync(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the complete configuration of a specified experiment plan, including experiment groups, data sources, evaluators, and timestamps.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentPlanResponse
        /// </returns>
        public GetExperimentPlanResponse GetExperimentPlanWithOptions(string agentSpace, string planId, GetExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetExperimentPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the complete configuration of a specified experiment plan, including experiment groups, data sources, evaluators, and timestamps.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentPlanResponse
        /// </returns>
        public async Task<GetExperimentPlanResponse> GetExperimentPlanWithOptionsAsync(string agentSpace, string planId, GetExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetExperimentPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the complete configuration of a specified experiment plan, including experiment groups, data sources, evaluators, and timestamps.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentPlanResponse
        /// </returns>
        public GetExperimentPlanResponse GetExperimentPlan(string agentSpace, string planId, GetExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetExperimentPlanWithOptions(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the complete configuration of a specified experiment plan, including experiment groups, data sources, evaluators, and timestamps.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentPlanResponse
        /// </returns>
        public async Task<GetExperimentPlanResponse> GetExperimentPlanAsync(string agentSpace, string planId, GetExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetExperimentPlanWithOptionsAsync(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls GetExperimentRun to query the details of an experiment run, including the status, progress, configuration snapshot, and associated evaluation task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentRunResponse
        /// </returns>
        public GetExperimentRunResponse GetExperimentRunWithOptions(string agentSpace, string recordId, GetExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetExperimentRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls GetExperimentRun to query the details of an experiment run, including the status, progress, configuration snapshot, and associated evaluation task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentRunResponse
        /// </returns>
        public async Task<GetExperimentRunResponse> GetExperimentRunWithOptionsAsync(string agentSpace, string recordId, GetExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetExperimentRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls GetExperimentRun to query the details of an experiment run, including the status, progress, configuration snapshot, and associated evaluation task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentRunResponse
        /// </returns>
        public GetExperimentRunResponse GetExperimentRun(string agentSpace, string recordId, GetExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetExperimentRunWithOptions(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls GetExperimentRun to query the details of an experiment run, including the status, progress, configuration snapshot, and associated evaluation task ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetExperimentRunResponse
        /// </returns>
        public async Task<GetExperimentRunResponse> GetExperimentRunAsync(string agentSpace, string recordId, GetExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetExperimentRunWithOptionsAsync(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGymResponse
        /// </returns>
        public GetGymResponse GetGymWithOptions(string agentSpace, string gymId, GetGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeAssets))
            {
                query["includeAssets"] = request.IncludeAssets;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGymResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGymResponse
        /// </returns>
        public async Task<GetGymResponse> GetGymWithOptionsAsync(string agentSpace, string gymId, GetGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeAssets))
            {
                query["includeAssets"] = request.IncludeAssets;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGymResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGymRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGymResponse
        /// </returns>
        public GetGymResponse GetGym(string agentSpace, string gymId, GetGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetGymWithOptions(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGymRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGymResponse
        /// </returns>
        public async Task<GetGymResponse> GetGymAsync(string agentSpace, string gymId, GetGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetGymWithOptionsAsync(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie agent of the current Alibaba Cloud account by business name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Currently, the <c>name</c> parameter is fixed to <c>agentloop_bot</c>. Call <c>CreateLoopieAgent</c> to initialize the agent before the first use.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieAgentRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieAgentResponse
        /// </returns>
        public GetLoopieAgentResponse GetLoopieAgentWithOptions(string name, GetLoopieAgentRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieAgent",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie agent of the current Alibaba Cloud account by business name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Currently, the <c>name</c> parameter is fixed to <c>agentloop_bot</c>. Call <c>CreateLoopieAgent</c> to initialize the agent before the first use.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieAgentRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieAgentResponse
        /// </returns>
        public async Task<GetLoopieAgentResponse> GetLoopieAgentWithOptionsAsync(string name, GetLoopieAgentRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieAgent",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie agent of the current Alibaba Cloud account by business name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Currently, the <c>name</c> parameter is fixed to <c>agentloop_bot</c>. Call <c>CreateLoopieAgent</c> to initialize the agent before the first use.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieAgentResponse
        /// </returns>
        public GetLoopieAgentResponse GetLoopieAgent(string name, GetLoopieAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetLoopieAgentWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie agent of the current Alibaba Cloud account by business name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Currently, the <c>name</c> parameter is fixed to <c>agentloop_bot</c>. Call <c>CreateLoopieAgent</c> to initialize the agent before the first use.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieAgentResponse
        /// </returns>
        public async Task<GetLoopieAgentResponse> GetLoopieAgentAsync(string name, GetLoopieAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetLoopieAgentWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a temporary download URL for a specified Loopie artifact file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the download URL before the returned <c>expire</c> time. The <c>artifactPath</c> must point to a specific file and cannot end with a slash (<c>/</c>). The URL contains signature information. Do not write it to logs or forward it to unauthorized personnel. If the URL expires, you can request a new one.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieArtifactDownloadUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieArtifactDownloadUrlResponse
        /// </returns>
        public GetLoopieArtifactDownloadUrlResponse GetLoopieArtifactDownloadUrlWithOptions(GetLoopieArtifactDownloadUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                query["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieArtifactDownloadUrl",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agent/artifact/downloadUrl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieArtifactDownloadUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a temporary download URL for a specified Loopie artifact file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the download URL before the returned <c>expire</c> time. The <c>artifactPath</c> must point to a specific file and cannot end with a slash (<c>/</c>). The URL contains signature information. Do not write it to logs or forward it to unauthorized personnel. If the URL expires, you can request a new one.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieArtifactDownloadUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieArtifactDownloadUrlResponse
        /// </returns>
        public async Task<GetLoopieArtifactDownloadUrlResponse> GetLoopieArtifactDownloadUrlWithOptionsAsync(GetLoopieArtifactDownloadUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                query["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieArtifactDownloadUrl",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agent/artifact/downloadUrl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieArtifactDownloadUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a temporary download URL for a specified Loopie artifact file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the download URL before the returned <c>expire</c> time. The <c>artifactPath</c> must point to a specific file and cannot end with a slash (<c>/</c>). The URL contains signature information. Do not write it to logs or forward it to unauthorized personnel. If the URL expires, you can request a new one.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieArtifactDownloadUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieArtifactDownloadUrlResponse
        /// </returns>
        public GetLoopieArtifactDownloadUrlResponse GetLoopieArtifactDownloadUrl(GetLoopieArtifactDownloadUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetLoopieArtifactDownloadUrlWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a temporary download URL for a specified Loopie artifact file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the download URL before the returned <c>expire</c> time. The <c>artifactPath</c> must point to a specific file and cannot end with a slash (<c>/</c>). The URL contains signature information. Do not write it to logs or forward it to unauthorized personnel. If the URL expires, you can request a new one.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieArtifactDownloadUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieArtifactDownloadUrlResponse
        /// </returns>
        public async Task<GetLoopieArtifactDownloadUrlResponse> GetLoopieArtifactDownloadUrlAsync(GetLoopieArtifactDownloadUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetLoopieArtifactDownloadUrlWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the title, status, and context of a Loopie thread based on the thread ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Obtain the threadId from CreateLoopieThread or ListLoopieThreads. To read historical messages, call GetLoopieThreadData.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadResponse
        /// </returns>
        public GetLoopieThreadResponse GetLoopieThreadWithOptions(string name, string threadId, GetLoopieThreadRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieThread",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(threadId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieThreadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the title, status, and context of a Loopie thread based on the thread ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Obtain the threadId from CreateLoopieThread or ListLoopieThreads. To read historical messages, call GetLoopieThreadData.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadResponse
        /// </returns>
        public async Task<GetLoopieThreadResponse> GetLoopieThreadWithOptionsAsync(string name, string threadId, GetLoopieThreadRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieThread",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(threadId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieThreadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the title, status, and context of a Loopie thread based on the thread ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Obtain the threadId from CreateLoopieThread or ListLoopieThreads. To read historical messages, call GetLoopieThreadData.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadResponse
        /// </returns>
        public GetLoopieThreadResponse GetLoopieThread(string name, string threadId, GetLoopieThreadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetLoopieThreadWithOptions(name, threadId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the title, status, and context of a Loopie thread based on the thread ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Obtain the threadId from CreateLoopieThread or ListLoopieThreads. To read historical messages, call GetLoopieThreadData.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadResponse
        /// </returns>
        public async Task<GetLoopieThreadResponse> GetLoopieThreadAsync(string name, string threadId, GetLoopieThreadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetLoopieThreadWithOptionsAsync(name, threadId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical messages of a Loopie session by session ID by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the <c>threadId</c> returned by <c>CreateLoopieThread</c> or <c>ListLoopieThreads</c>. Omit <c>nextToken</c> in the first request. If a non-empty <c>nextToken</c> is returned, use it to query the next page of the same session. The structure of a single message is consistent with the <c>CreateChat</c> response. The text of a user\&quot;s historical message may start with the <c>&lt;entry_context&gt;...&lt;/entry_context&gt;</c> system context tag, which can be stripped during display as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadDataRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadDataResponse
        /// </returns>
        public GetLoopieThreadDataResponse GetLoopieThreadDataWithOptions(string name, string threadId, GetLoopieThreadDataRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieThreadData",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(threadId) + "/data",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieThreadDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical messages of a Loopie session by session ID by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the <c>threadId</c> returned by <c>CreateLoopieThread</c> or <c>ListLoopieThreads</c>. Omit <c>nextToken</c> in the first request. If a non-empty <c>nextToken</c> is returned, use it to query the next page of the same session. The structure of a single message is consistent with the <c>CreateChat</c> response. The text of a user\&quot;s historical message may start with the <c>&lt;entry_context&gt;...&lt;/entry_context&gt;</c> system context tag, which can be stripped during display as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadDataRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadDataResponse
        /// </returns>
        public async Task<GetLoopieThreadDataResponse> GetLoopieThreadDataWithOptionsAsync(string name, string threadId, GetLoopieThreadDataRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLoopieThreadData",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(threadId) + "/data",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLoopieThreadDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical messages of a Loopie session by session ID by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the <c>threadId</c> returned by <c>CreateLoopieThread</c> or <c>ListLoopieThreads</c>. Omit <c>nextToken</c> in the first request. If a non-empty <c>nextToken</c> is returned, use it to query the next page of the same session. The structure of a single message is consistent with the <c>CreateChat</c> response. The text of a user\&quot;s historical message may start with the <c>&lt;entry_context&gt;...&lt;/entry_context&gt;</c> system context tag, which can be stripped during display as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadDataRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadDataResponse
        /// </returns>
        public GetLoopieThreadDataResponse GetLoopieThreadData(string name, string threadId, GetLoopieThreadDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetLoopieThreadDataWithOptions(name, threadId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical messages of a Loopie session by session ID by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the <c>threadId</c> returned by <c>CreateLoopieThread</c> or <c>ListLoopieThreads</c>. Omit <c>nextToken</c> in the first request. If a non-empty <c>nextToken</c> is returned, use it to query the next page of the same session. The structure of a single message is consistent with the <c>CreateChat</c> response. The text of a user\&quot;s historical message may start with the <c>&lt;entry_context&gt;...&lt;/entry_context&gt;</c> system context tag, which can be stripped during display as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLoopieThreadDataRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLoopieThreadDataResponse
        /// </returns>
        public async Task<GetLoopieThreadDataResponse> GetLoopieThreadDataAsync(string name, string threadId, GetLoopieThreadDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetLoopieThreadDataWithOptionsAsync(name, threadId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified optimization project and its associated datasets, nodes, and evaluation configurations. If the workspace or project does not exist, the system returns a 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist error, respectively. The error response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizationProjectResponse
        /// </returns>
        public GetOptimizationProjectResponse GetOptimizationProjectWithOptions(string agentSpace, string projectName, GetOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizationProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified optimization project and its associated datasets, nodes, and evaluation configurations. If the workspace or project does not exist, the system returns a 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist error, respectively. The error response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizationProjectResponse
        /// </returns>
        public async Task<GetOptimizationProjectResponse> GetOptimizationProjectWithOptionsAsync(string agentSpace, string projectName, GetOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizationProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified optimization project and its associated datasets, nodes, and evaluation configurations. If the workspace or project does not exist, the system returns a 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist error, respectively. The error response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizationProjectResponse
        /// </returns>
        public GetOptimizationProjectResponse GetOptimizationProject(string agentSpace, string projectName, GetOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetOptimizationProjectWithOptions(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified optimization project and its associated datasets, nodes, and evaluation configurations. If the workspace or project does not exist, the system returns a 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist error, respectively. The error response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizationProjectResponse
        /// </returns>
        public async Task<GetOptimizationProjectResponse> GetOptimizationProjectAsync(string agentSpace, string projectName, GetOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetOptimizationProjectWithOptionsAsync(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, errors, execution progress, type-related results, and artifact references of a specified run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeRunResponse
        /// </returns>
        public GetOptimizeRunResponse GetOptimizeRunWithOptions(string agentSpace, string optimizeTaskName, string optimizeRunId, GetOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeRunId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizeRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, errors, execution progress, type-related results, and artifact references of a specified run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeRunResponse
        /// </returns>
        public async Task<GetOptimizeRunResponse> GetOptimizeRunWithOptionsAsync(string agentSpace, string optimizeTaskName, string optimizeRunId, GetOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeRunId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizeRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, errors, execution progress, type-related results, and artifact references of a specified run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeRunResponse
        /// </returns>
        public GetOptimizeRunResponse GetOptimizeRun(string agentSpace, string optimizeTaskName, string optimizeRunId, GetOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetOptimizeRunWithOptions(agentSpace, optimizeTaskName, optimizeRunId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, errors, execution progress, type-related results, and artifact references of a specified run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeRunResponse
        /// </returns>
        public async Task<GetOptimizeRunResponse> GetOptimizeRunAsync(string agentSpace, string optimizeTaskName, string optimizeRunId, GetOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetOptimizeRunWithOptionsAsync(agentSpace, optimizeTaskName, optimizeRunId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the type, status, configuration, and scheduling checkpoint of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeTaskResponse
        /// </returns>
        public GetOptimizeTaskResponse GetOptimizeTaskWithOptions(string agentSpace, string optimizeTaskName, GetOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizeTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the type, status, configuration, and scheduling checkpoint of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeTaskResponse
        /// </returns>
        public async Task<GetOptimizeTaskResponse> GetOptimizeTaskWithOptionsAsync(string agentSpace, string optimizeTaskName, GetOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOptimizeTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the type, status, configuration, and scheduling checkpoint of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeTaskResponse
        /// </returns>
        public GetOptimizeTaskResponse GetOptimizeTask(string agentSpace, string optimizeTaskName, GetOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetOptimizeTaskWithOptions(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the type, status, configuration, and scheduling checkpoint of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOptimizeTaskResponse
        /// </returns>
        public async Task<GetOptimizeTaskResponse> GetOptimizeTaskAsync(string agentSpace, string optimizeTaskName, GetOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetOptimizeTaskWithOptionsAsync(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineResponse
        /// </returns>
        public GetPipelineResponse GetPipelineWithOptions(string agentSpace, string pipelineName, GetPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineResponse
        /// </returns>
        public async Task<GetPipelineResponse> GetPipelineWithOptionsAsync(string agentSpace, string pipelineName, GetPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineResponse
        /// </returns>
        public GetPipelineResponse GetPipeline(string agentSpace, string pipelineName, GetPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetPipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineResponse
        /// </returns>
        public async Task<GetPipelineResponse> GetPipelineAsync(string agentSpace, string pipelineName, GetPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetPipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single pipeline draft, including the full payload.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a single draft or published snapshot in a specified AgentSpace by draft ID, and returns the summary and full draft content. Returns a 404 error if the draft does not exist.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineDraftResponse
        /// </returns>
        public GetPipelineDraftResponse GetPipelineDraftWithOptions(string agentSpace, string draftId, GetPipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single pipeline draft, including the full payload.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a single draft or published snapshot in a specified AgentSpace by draft ID, and returns the summary and full draft content. Returns a 404 error if the draft does not exist.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineDraftResponse
        /// </returns>
        public async Task<GetPipelineDraftResponse> GetPipelineDraftWithOptionsAsync(string agentSpace, string draftId, GetPipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single pipeline draft, including the full payload.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a single draft or published snapshot in a specified AgentSpace by draft ID, and returns the summary and full draft content. Returns a 404 error if the draft does not exist.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineDraftResponse
        /// </returns>
        public GetPipelineDraftResponse GetPipelineDraft(string agentSpace, string draftId, GetPipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetPipelineDraftWithOptions(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single pipeline draft, including the full payload.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a single draft or published snapshot in a specified AgentSpace by draft ID, and returns the summary and full draft content. Returns a 404 error if the draft does not exist.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineDraftResponse
        /// </returns>
        public async Task<GetPipelineDraftResponse> GetPipelineDraftAsync(string agentSpace, string draftId, GetPipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetPipelineDraftWithOptionsAsync(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Invoke GetPipelineRun to query the details of a single pipeline run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// <list type="bullet">
        /// <item><description>For OSS imports, use <c>status</c> to query the run status, and use <c>work_total</c>, <c>work_success</c>, <c>work_failed</c>, and <c>work_skipped</c> under <c>stats</c> to view the processed row counts and results.</description></item>
        /// <item><description>When an import fails, check <c>errorCode</c> and <c>errorMessage</c>. The <c>errorMessage</c> can contain the package path or object path, the cause, and up to three failure examples. In the case of package-level failures only, <c>work_failed</c> can still be 0.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineRunResponse
        /// </returns>
        public GetPipelineRunResponse GetPipelineRunWithOptions(string agentSpace, string pipelineName, string runId, GetPipelineRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipelineRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Invoke GetPipelineRun to query the details of a single pipeline run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// <list type="bullet">
        /// <item><description>For OSS imports, use <c>status</c> to query the run status, and use <c>work_total</c>, <c>work_success</c>, <c>work_failed</c>, and <c>work_skipped</c> under <c>stats</c> to view the processed row counts and results.</description></item>
        /// <item><description>When an import fails, check <c>errorCode</c> and <c>errorMessage</c>. The <c>errorMessage</c> can contain the package path or object path, the cause, and up to three failure examples. In the case of package-level failures only, <c>work_failed</c> can still be 0.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineRunResponse
        /// </returns>
        public async Task<GetPipelineRunResponse> GetPipelineRunWithOptionsAsync(string agentSpace, string pipelineName, string runId, GetPipelineRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPipelineRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Invoke GetPipelineRun to query the details of a single pipeline run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// <list type="bullet">
        /// <item><description>For OSS imports, use <c>status</c> to query the run status, and use <c>work_total</c>, <c>work_success</c>, <c>work_failed</c>, and <c>work_skipped</c> under <c>stats</c> to view the processed row counts and results.</description></item>
        /// <item><description>When an import fails, check <c>errorCode</c> and <c>errorMessage</c>. The <c>errorMessage</c> can contain the package path or object path, the cause, and up to three failure examples. In the case of package-level failures only, <c>work_failed</c> can still be 0.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineRunResponse
        /// </returns>
        public GetPipelineRunResponse GetPipelineRun(string agentSpace, string pipelineName, string runId, GetPipelineRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetPipelineRunWithOptions(agentSpace, pipelineName, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Invoke GetPipelineRun to query the details of a single pipeline run, including the data window, execute status, retry information, run statistics, and error message of the fault.</para>
        /// <list type="bullet">
        /// <item><description>For OSS imports, use <c>status</c> to query the run status, and use <c>work_total</c>, <c>work_success</c>, <c>work_failed</c>, and <c>work_skipped</c> under <c>stats</c> to view the processed row counts and results.</description></item>
        /// <item><description>When an import fails, check <c>errorCode</c> and <c>errorMessage</c>. The <c>errorMessage</c> can contain the package path or object path, the cause, and up to three failure examples. In the case of package-level failures only, <c>work_failed</c> can still be 0.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPipelineRunRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineRunResponse
        /// </returns>
        public async Task<GetPipelineRunResponse> GetPipelineRunAsync(string agentSpace, string pipelineName, string runId, GetPipelineRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetPipelineRunWithOptionsAsync(agentSpace, pipelineName, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries pipeline run statistics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineStatsResponse
        /// </returns>
        public GetPipelineStatsResponse GetPipelineStatsWithOptions(string agentSpace, string pipelineName, GetPipelineStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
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
                Action = "GetPipelineStats",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineStatsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries pipeline run statistics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineStatsResponse
        /// </returns>
        public async Task<GetPipelineStatsResponse> GetPipelineStatsWithOptionsAsync(string agentSpace, string pipelineName, GetPipelineStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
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
                Action = "GetPipelineStats",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPipelineStatsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries pipeline run statistics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineStatsResponse
        /// </returns>
        public GetPipelineStatsResponse GetPipelineStats(string agentSpace, string pipelineName, GetPipelineStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetPipelineStatsWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries pipeline run statistics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPipelineStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPipelineStatsResponse
        /// </returns>
        public async Task<GetPipelineStatsResponse> GetPipelineStatsAsync(string agentSpace, string pipelineName, GetPipelineStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetPipelineStatsWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invoke a gym action</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// InvokeGymActionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// InvokeGymActionResponse
        /// </returns>
        public InvokeGymActionResponse InvokeGymActionWithOptions(string agentSpace, string gymId, InvokeGymActionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerId))
            {
                body["triggerId"] = request.TriggerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "InvokeGymAction",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId) + "/actions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<InvokeGymActionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invoke a gym action</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// InvokeGymActionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// InvokeGymActionResponse
        /// </returns>
        public async Task<InvokeGymActionResponse> InvokeGymActionWithOptionsAsync(string agentSpace, string gymId, InvokeGymActionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerId))
            {
                body["triggerId"] = request.TriggerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "InvokeGymAction",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId) + "/actions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<InvokeGymActionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invoke a gym action</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// InvokeGymActionRequest
        /// </param>
        /// 
        /// <returns>
        /// InvokeGymActionResponse
        /// </returns>
        public InvokeGymActionResponse InvokeGymAction(string agentSpace, string gymId, InvokeGymActionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return InvokeGymActionWithOptions(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invoke a gym action</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// InvokeGymActionRequest
        /// </param>
        /// 
        /// <returns>
        /// InvokeGymActionResponse
        /// </returns>
        public async Task<InvokeGymActionResponse> InvokeGymActionAsync(string agentSpace, string gymId, InvokeGymActionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await InvokeGymActionWithOptionsAsync(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of AgentSpaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supports filtering by region.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAgentSpacesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSpacesResponse
        /// </returns>
        public ListAgentSpacesResponse ListAgentSpacesWithOptions(ListAgentSpacesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAgentSpacesShrinkRequest request = new ListAgentSpacesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Tag))
            {
                request.TagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Tag, "tag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["resourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagShrink))
            {
                query["tag"] = request.TagShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgentSpaces",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentSpacesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of AgentSpaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supports filtering by region.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAgentSpacesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSpacesResponse
        /// </returns>
        public async Task<ListAgentSpacesResponse> ListAgentSpacesWithOptionsAsync(ListAgentSpacesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAgentSpacesShrinkRequest request = new ListAgentSpacesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Tag))
            {
                request.TagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Tag, "tag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["resourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagShrink))
            {
                query["tag"] = request.TagShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgentSpaces",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentSpacesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of AgentSpaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supports filtering by region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentSpacesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSpacesResponse
        /// </returns>
        public ListAgentSpacesResponse ListAgentSpaces(ListAgentSpacesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListAgentSpacesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of AgentSpaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supports filtering by region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentSpacesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSpacesResponse
        /// </returns>
        public async Task<ListAgentSpacesResponse> ListAgentSpacesAsync(ListAgentSpacesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListAgentSpacesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API keys.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoreAPIKeysRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoreAPIKeysResponse
        /// </returns>
        public ListContextStoreAPIKeysResponse ListContextStoreAPIKeysWithOptions(string agentSpace, string contextStoreName, ListContextStoreAPIKeysRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListContextStoreAPIKeys",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListContextStoreAPIKeysResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API keys.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoreAPIKeysRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoreAPIKeysResponse
        /// </returns>
        public async Task<ListContextStoreAPIKeysResponse> ListContextStoreAPIKeysWithOptionsAsync(string agentSpace, string contextStoreName, ListContextStoreAPIKeysRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListContextStoreAPIKeys",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/apikey",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListContextStoreAPIKeysResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API keys.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoreAPIKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoreAPIKeysResponse
        /// </returns>
        public ListContextStoreAPIKeysResponse ListContextStoreAPIKeys(string agentSpace, string contextStoreName, ListContextStoreAPIKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListContextStoreAPIKeysWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API keys.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoreAPIKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoreAPIKeysResponse
        /// </returns>
        public async Task<ListContextStoreAPIKeysResponse> ListContextStoreAPIKeysAsync(string agentSpace, string contextStoreName, ListContextStoreAPIKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListContextStoreAPIKeysWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of context stores.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoresRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoresResponse
        /// </returns>
        public ListContextStoresResponse ListContextStoresWithOptions(string agentSpace, ListContextStoresRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextStoreName))
            {
                query["contextStoreName"] = request.ContextStoreName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                query["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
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
                Action = "ListContextStores",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListContextStoresResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of context stores.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoresRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoresResponse
        /// </returns>
        public async Task<ListContextStoresResponse> ListContextStoresWithOptionsAsync(string agentSpace, ListContextStoresRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextStoreName))
            {
                query["contextStoreName"] = request.ContextStoreName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                query["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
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
                Action = "ListContextStores",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListContextStoresResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of context stores.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoresRequest
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoresResponse
        /// </returns>
        public ListContextStoresResponse ListContextStores(string agentSpace, ListContextStoresRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListContextStoresWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of context stores.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListContextStoresRequest
        /// </param>
        /// 
        /// <returns>
        /// ListContextStoresResponse
        /// </returns>
        public async Task<ListContextStoresResponse> ListContextStoresAsync(string agentSpace, ListContextStoresRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListContextStoresWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve the historical versions of a dataset in a specified agent space and returns the version names, descriptions, and creation time. Deleted versions are not returned in the list. Do not specify nextToken in the first request. For subsequent requests, use the nextToken from the previous response to continue paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDatasetVersionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetVersionsResponse
        /// </returns>
        public ListDatasetVersionsResponse ListDatasetVersionsWithOptions(string agentSpace, string datasetName, ListDatasetVersionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDatasetVersions",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDatasetVersionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve the historical versions of a dataset in a specified agent space and returns the version names, descriptions, and creation time. Deleted versions are not returned in the list. Do not specify nextToken in the first request. For subsequent requests, use the nextToken from the previous response to continue paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDatasetVersionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetVersionsResponse
        /// </returns>
        public async Task<ListDatasetVersionsResponse> ListDatasetVersionsWithOptionsAsync(string agentSpace, string datasetName, ListDatasetVersionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDatasetVersions",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName) + "/version",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDatasetVersionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve the historical versions of a dataset in a specified agent space and returns the version names, descriptions, and creation time. Deleted versions are not returned in the list. Do not specify nextToken in the first request. For subsequent requests, use the nextToken from the previous response to continue paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDatasetVersionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetVersionsResponse
        /// </returns>
        public ListDatasetVersionsResponse ListDatasetVersions(string agentSpace, string datasetName, ListDatasetVersionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListDatasetVersionsWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve the historical versions of a dataset in a specified agent space and returns the version names, descriptions, and creation time. Deleted versions are not returned in the list. Do not specify nextToken in the first request. For subsequent requests, use the nextToken from the previous response to continue paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDatasetVersionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetVersionsResponse
        /// </returns>
        public async Task<ListDatasetVersionsResponse> ListDatasetVersionsAsync(string agentSpace, string datasetName, ListDatasetVersionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListDatasetVersionsWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for datasets in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter datasets by a substring of the dataset name and by labels. The results prioritize favorited datasets and are sorted in descending order of creation time. Do not pass nextToken in the first request. For subsequent requests, use the nextToken returned in the response and keep the filter conditions and page size consistent. Pagination ends when an empty token is returned.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListDatasetsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetsResponse
        /// </returns>
        public ListDatasetsResponse ListDatasetsWithOptions(string agentSpace, ListDatasetsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListDatasetsShrinkRequest request = new ListDatasetsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Labels))
            {
                request.LabelsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Labels, "labels", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetName))
            {
                query["datasetName"] = request.DatasetName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelsShrink))
            {
                query["labels"] = request.LabelsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDatasets",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDatasetsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for datasets in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter datasets by a substring of the dataset name and by labels. The results prioritize favorited datasets and are sorted in descending order of creation time. Do not pass nextToken in the first request. For subsequent requests, use the nextToken returned in the response and keep the filter conditions and page size consistent. Pagination ends when an empty token is returned.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListDatasetsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetsResponse
        /// </returns>
        public async Task<ListDatasetsResponse> ListDatasetsWithOptionsAsync(string agentSpace, ListDatasetsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListDatasetsShrinkRequest request = new ListDatasetsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Labels))
            {
                request.LabelsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Labels, "labels", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetName))
            {
                query["datasetName"] = request.DatasetName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelsShrink))
            {
                query["labels"] = request.LabelsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDatasets",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDatasetsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for datasets in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter datasets by a substring of the dataset name and by labels. The results prioritize favorited datasets and are sorted in descending order of creation time. Do not pass nextToken in the first request. For subsequent requests, use the nextToken returned in the response and keep the filter conditions and page size consistent. Pagination ends when an empty token is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDatasetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetsResponse
        /// </returns>
        public ListDatasetsResponse ListDatasets(string agentSpace, ListDatasetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListDatasetsWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for datasets in a specified AgentSpace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter datasets by a substring of the dataset name and by labels. The results prioritize favorited datasets and are sorted in descending order of creation time. Do not pass nextToken in the first request. For subsequent requests, use the nextToken returned in the response and keep the filter conditions and page size consistent. Pagination ends when an empty token is returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDatasetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDatasetsResponse
        /// </returns>
        public async Task<ListDatasetsResponse> ListDatasetsAsync(string agentSpace, ListDatasetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListDatasetsWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluation runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationRunsResponse
        /// </returns>
        public ListEvaluationRunsResponse ListEvaluationRunsWithOptions(string agentSpace, string taskId, ListEvaluationRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunType))
            {
                query["runType"] = request.RunType;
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
                Action = "ListEvaluationRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluationRunsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluation runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationRunsResponse
        /// </returns>
        public async Task<ListEvaluationRunsResponse> ListEvaluationRunsWithOptionsAsync(string agentSpace, string taskId, ListEvaluationRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunType))
            {
                query["runType"] = request.RunType;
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
                Action = "ListEvaluationRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluationRunsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluation runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationRunsResponse
        /// </returns>
        public ListEvaluationRunsResponse ListEvaluationRuns(string agentSpace, string taskId, ListEvaluationRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListEvaluationRunsWithOptions(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluation runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationRunsResponse
        /// </returns>
        public async Task<ListEvaluationRunsResponse> ListEvaluationRunsAsync(string agentSpace, string taskId, ListEvaluationRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListEvaluationRunsWithOptionsAsync(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the evaluation task list.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationTasksResponse
        /// </returns>
        public ListEvaluationTasksResponse ListEvaluationTasksWithOptions(ListEvaluationTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Channel))
            {
                query["channel"] = request.Channel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                query["dataType"] = request.DataType;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskMode))
            {
                query["taskMode"] = request.TaskMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                query["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEvaluationTasks",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-tasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluationTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the evaluation task list.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationTasksResponse
        /// </returns>
        public async Task<ListEvaluationTasksResponse> ListEvaluationTasksWithOptionsAsync(ListEvaluationTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Channel))
            {
                query["channel"] = request.Channel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                query["dataType"] = request.DataType;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskMode))
            {
                query["taskMode"] = request.TaskMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskName))
            {
                query["taskName"] = request.TaskName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEvaluationTasks",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-tasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluationTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the evaluation task list.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationTasksResponse
        /// </returns>
        public ListEvaluationTasksResponse ListEvaluationTasks(ListEvaluationTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListEvaluationTasksWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the evaluation task list.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluationTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluationTasksResponse
        /// </returns>
        public async Task<ListEvaluationTasksResponse> ListEvaluationTasksAsync(ListEvaluationTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListEvaluationTasksWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluator skills.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorSkillsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorSkillsResponse
        /// </returns>
        public ListEvaluatorSkillsResponse ListEvaluatorSkillsWithOptions(string name, ListEvaluatorSkillsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEvaluatorSkills",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skills",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluatorSkillsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluator skills.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorSkillsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorSkillsResponse
        /// </returns>
        public async Task<ListEvaluatorSkillsResponse> ListEvaluatorSkillsWithOptionsAsync(string name, ListEvaluatorSkillsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                query["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEvaluatorSkills",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skills",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluatorSkillsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluator skills.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorSkillsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorSkillsResponse
        /// </returns>
        public ListEvaluatorSkillsResponse ListEvaluatorSkills(string name, ListEvaluatorSkillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListEvaluatorSkillsWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluator skills.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorSkillsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorSkillsResponse
        /// </returns>
        public async Task<ListEvaluatorSkillsResponse> ListEvaluatorSkillsAsync(string name, ListEvaluatorSkillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListEvaluatorSkillsWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluators.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorsResponse
        /// </returns>
        public ListEvaluatorsResponse ListEvaluatorsWithOptions(ListEvaluatorsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["source"] = request.Source;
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
                Action = "ListEvaluators",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluatorsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluators.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorsResponse
        /// </returns>
        public async Task<ListEvaluatorsResponse> ListEvaluatorsWithOptionsAsync(ListEvaluatorsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["source"] = request.Source;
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
                Action = "ListEvaluators",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEvaluatorsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluators.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorsResponse
        /// </returns>
        public ListEvaluatorsResponse ListEvaluators(ListEvaluatorsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListEvaluatorsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of evaluators.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEvaluatorsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEvaluatorsResponse
        /// </returns>
        public async Task<ListEvaluatorsResponse> ListEvaluatorsAsync(ListEvaluatorsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListEvaluatorsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment plans.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentPlans to query the list of experiment plans under a specified AgentSpace for the current account. This operation supports fuzzy match by plan name, filtering by status, and pagination by using <c>offset</c> and <c>limit</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentPlansRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentPlansResponse
        /// </returns>
        public ListExperimentPlansResponse ListExperimentPlansWithOptions(string agentSpace, ListExperimentPlansRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                query["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Offset))
            {
                query["offset"] = request.Offset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                query["planName"] = request.PlanName;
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
                Action = "ListExperimentPlans",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListExperimentPlansResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment plans.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentPlans to query the list of experiment plans under a specified AgentSpace for the current account. This operation supports fuzzy match by plan name, filtering by status, and pagination by using <c>offset</c> and <c>limit</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentPlansRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentPlansResponse
        /// </returns>
        public async Task<ListExperimentPlansResponse> ListExperimentPlansWithOptionsAsync(string agentSpace, ListExperimentPlansRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                query["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Offset))
            {
                query["offset"] = request.Offset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                query["planName"] = request.PlanName;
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
                Action = "ListExperimentPlans",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListExperimentPlansResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment plans.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentPlans to query the list of experiment plans under a specified AgentSpace for the current account. This operation supports fuzzy match by plan name, filtering by status, and pagination by using <c>offset</c> and <c>limit</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentPlansResponse
        /// </returns>
        public ListExperimentPlansResponse ListExperimentPlans(string agentSpace, ListExperimentPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListExperimentPlansWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment plans.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentPlans to query the list of experiment plans under a specified AgentSpace for the current account. This operation supports fuzzy match by plan name, filtering by status, and pagination by using <c>offset</c> and <c>limit</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentPlansResponse
        /// </returns>
        public async Task<ListExperimentPlansResponse> ListExperimentPlansAsync(string agentSpace, ListExperimentPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListExperimentPlansWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment runs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentRuns to query the experiment execution records of the current account in a specified AgentSpace. You can filter records by status, dataset, plan name, and experiment name, and use <c>page</c> and <c>pageSize</c> for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentRunsResponse
        /// </returns>
        public ListExperimentRunsResponse ListExperimentRunsWithOptions(string agentSpace, ListExperimentRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                query["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentName))
            {
                query["experimentName"] = request.ExperimentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                query["planName"] = request.PlanName;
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
                Action = "ListExperimentRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListExperimentRunsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment runs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentRuns to query the experiment execution records of the current account in a specified AgentSpace. You can filter records by status, dataset, plan name, and experiment name, and use <c>page</c> and <c>pageSize</c> for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentRunsResponse
        /// </returns>
        public async Task<ListExperimentRunsResponse> ListExperimentRunsWithOptionsAsync(string agentSpace, ListExperimentRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                query["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentName))
            {
                query["experimentName"] = request.ExperimentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                query["planName"] = request.PlanName;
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
                Action = "ListExperimentRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListExperimentRunsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment runs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentRuns to query the experiment execution records of the current account in a specified AgentSpace. You can filter records by status, dataset, plan name, and experiment name, and use <c>page</c> and <c>pageSize</c> for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentRunsResponse
        /// </returns>
        public ListExperimentRunsResponse ListExperimentRuns(string agentSpace, ListExperimentRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListExperimentRunsWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of experiment runs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListExperimentRuns to query the experiment execution records of the current account in a specified AgentSpace. You can filter records by status, dataset, plan name, and experiment name, and use <c>page</c> and <c>pageSize</c> for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListExperimentRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListExperimentRunsResponse
        /// </returns>
        public async Task<ListExperimentRunsResponse> ListExperimentRunsAsync(string agentSpace, ListExperimentRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListExperimentRunsWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gyms.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGymsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGymsResponse
        /// </returns>
        public ListGymsResponse ListGymsWithOptions(string agentSpace, ListGymsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DesiredState))
            {
                query["desiredState"] = request.DesiredState;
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
                Action = "ListGyms",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGymsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gyms.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGymsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGymsResponse
        /// </returns>
        public async Task<ListGymsResponse> ListGymsWithOptionsAsync(string agentSpace, ListGymsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DesiredState))
            {
                query["desiredState"] = request.DesiredState;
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
                Action = "ListGyms",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGymsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gyms.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGymsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGymsResponse
        /// </returns>
        public ListGymsResponse ListGyms(string agentSpace, ListGymsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListGymsWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gyms.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGymsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGymsResponse
        /// </returns>
        public async Task<ListGymsResponse> ListGymsAsync(string agentSpace, ListGymsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListGymsWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie artifact files and subdirectory in a specified folder by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The session artifact directory uses <c>threads/{threadId}/</c>, and the upload directory uses <c>upload/</c> (replace the placeholder with the actual session ID). The path must not contain <c>..</c>, backslashes, or control characters. When downloading a file, pass the returned file <c>path</c> to <c>GetLoopieArtifactDownloadUrl</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieArtifactsResponse
        /// </returns>
        public ListLoopieArtifactsResponse ListLoopieArtifactsWithOptions(string name, ListLoopieArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                query["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListLoopieArtifacts",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListLoopieArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie artifact files and subdirectory in a specified folder by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The session artifact directory uses <c>threads/{threadId}/</c>, and the upload directory uses <c>upload/</c> (replace the placeholder with the actual session ID). The path must not contain <c>..</c>, backslashes, or control characters. When downloading a file, pass the returned file <c>path</c> to <c>GetLoopieArtifactDownloadUrl</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieArtifactsResponse
        /// </returns>
        public async Task<ListLoopieArtifactsResponse> ListLoopieArtifactsWithOptionsAsync(string name, ListLoopieArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ArtifactPath))
            {
                query["artifactPath"] = request.ArtifactPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListLoopieArtifacts",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListLoopieArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie artifact files and subdirectory in a specified folder by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The session artifact directory uses <c>threads/{threadId}/</c>, and the upload directory uses <c>upload/</c> (replace the placeholder with the actual session ID). The path must not contain <c>..</c>, backslashes, or control characters. When downloading a file, pass the returned file <c>path</c> to <c>GetLoopieArtifactDownloadUrl</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieArtifactsResponse
        /// </returns>
        public ListLoopieArtifactsResponse ListLoopieArtifacts(string name, ListLoopieArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListLoopieArtifactsWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie artifact files and subdirectory in a specified folder by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The session artifact directory uses <c>threads/{threadId}/</c>, and the upload directory uses <c>upload/</c> (replace the placeholder with the actual session ID). The path must not contain <c>..</c>, backslashes, or control characters. When downloading a file, pass the returned file <c>path</c> to <c>GetLoopieArtifactDownloadUrl</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieArtifactsResponse
        /// </returns>
        public async Task<ListLoopieArtifactsResponse> ListLoopieArtifactsAsync(string name, ListLoopieArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListLoopieArtifactsWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie session list by paging to retrieve information such as session IDs, titles, and statuses.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Omit nextToken in the first request. If a non-empty nextToken is returned, continue pagination with the same filter conditions, even if the threads array on the current page is empty. When filtering for global assistant sessions, filter by attributes.entry_type equal to global_assistant in the returned items.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieThreadsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieThreadsResponse
        /// </returns>
        public ListLoopieThreadsResponse ListLoopieThreadsWithOptions(string name, ListLoopieThreadsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Agentspace))
            {
                query["agentspace"] = request.Agentspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeMission))
            {
                query["includeMission"] = request.IncludeMission;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectId))
            {
                query["objectId"] = request.ObjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["objectType"] = request.ObjectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThreadId))
            {
                query["threadId"] = request.ThreadId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListLoopieThreads",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListLoopieThreadsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie session list by paging to retrieve information such as session IDs, titles, and statuses.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Omit nextToken in the first request. If a non-empty nextToken is returned, continue pagination with the same filter conditions, even if the threads array on the current page is empty. When filtering for global assistant sessions, filter by attributes.entry_type equal to global_assistant in the returned items.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieThreadsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieThreadsResponse
        /// </returns>
        public async Task<ListLoopieThreadsResponse> ListLoopieThreadsWithOptionsAsync(string name, ListLoopieThreadsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Agentspace))
            {
                query["agentspace"] = request.Agentspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeMission))
            {
                query["includeMission"] = request.IncludeMission;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectId))
            {
                query["objectId"] = request.ObjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["objectType"] = request.ObjectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThreadId))
            {
                query["threadId"] = request.ThreadId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListLoopieThreads",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/agents/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/threads",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListLoopieThreadsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie session list by paging to retrieve information such as session IDs, titles, and statuses.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Omit nextToken in the first request. If a non-empty nextToken is returned, continue pagination with the same filter conditions, even if the threads array on the current page is empty. When filtering for global assistant sessions, filter by attributes.entry_type equal to global_assistant in the returned items.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieThreadsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieThreadsResponse
        /// </returns>
        public ListLoopieThreadsResponse ListLoopieThreads(string name, ListLoopieThreadsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListLoopieThreadsWithOptions(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the Loopie session list by paging to retrieve information such as session IDs, titles, and statuses.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Omit nextToken in the first request. If a non-empty nextToken is returned, continue pagination with the same filter conditions, even if the threads array on the current page is empty. When filtering for global assistant sessions, filter by attributes.entry_type equal to global_assistant in the returned items.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListLoopieThreadsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListLoopieThreadsResponse
        /// </returns>
        public async Task<ListLoopieThreadsResponse> ListLoopieThreadsAsync(string name, ListLoopieThreadsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListLoopieThreadsWithOptionsAsync(name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists optimization projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query of optimization projects in the Active state within an AgentSpace in ascending order by project name. Returns a 400 InvalidParameter fault if the paging parameters are invalid, and a 404 AgentSpaceNotExist fault if the space does not exist. The fault response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOptimizationProjectsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizationProjectsResponse
        /// </returns>
        public ListOptimizationProjectsResponse ListOptimizationProjectsWithOptions(string agentSpace, ListOptimizationProjectsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOptimizationProjects",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizationProjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists optimization projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query of optimization projects in the Active state within an AgentSpace in ascending order by project name. Returns a 400 InvalidParameter fault if the paging parameters are invalid, and a 404 AgentSpaceNotExist fault if the space does not exist. The fault response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOptimizationProjectsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizationProjectsResponse
        /// </returns>
        public async Task<ListOptimizationProjectsResponse> ListOptimizationProjectsWithOptionsAsync(string agentSpace, ListOptimizationProjectsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOptimizationProjects",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizationProjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists optimization projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query of optimization projects in the Active state within an AgentSpace in ascending order by project name. Returns a 400 InvalidParameter fault if the paging parameters are invalid, and a 404 AgentSpaceNotExist fault if the space does not exist. The fault response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOptimizationProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizationProjectsResponse
        /// </returns>
        public ListOptimizationProjectsResponse ListOptimizationProjects(string agentSpace, ListOptimizationProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListOptimizationProjectsWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists optimization projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs a paged query of optimization projects in the Active state within an AgentSpace in ascending order by project name. Returns a 400 InvalidParameter fault if the paging parameters are invalid, and a 404 AgentSpaceNotExist fault if the space does not exist. The fault response includes the requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOptimizationProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizationProjectsResponse
        /// </returns>
        public async Task<ListOptimizationProjectsResponse> ListOptimizationProjectsAsync(string agentSpace, ListOptimizationProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListOptimizationProjectsWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the run records of a specified optimization task. Full result references and frozen outputs are queried by calling GetOptimizeRun.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListOptimizeRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeRunsResponse
        /// </returns>
        public ListOptimizeRunsResponse ListOptimizeRunsWithOptions(string agentSpace, string optimizeTaskName, ListOptimizeRunsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListOptimizeRunsShrinkRequest request = new ListOptimizeRunsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filters))
            {
                request.FiltersShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filters, "filters", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FiltersShrink))
            {
                query["filters"] = request.FiltersShrink;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowStartTimeBegin))
            {
                query["windowStartTimeBegin"] = request.WindowStartTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowStartTimeEnd))
            {
                query["windowStartTimeEnd"] = request.WindowStartTimeEnd;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOptimizeRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizeRunsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the run records of a specified optimization task. Full result references and frozen outputs are queried by calling GetOptimizeRun.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListOptimizeRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeRunsResponse
        /// </returns>
        public async Task<ListOptimizeRunsResponse> ListOptimizeRunsWithOptionsAsync(string agentSpace, string optimizeTaskName, ListOptimizeRunsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListOptimizeRunsShrinkRequest request = new ListOptimizeRunsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filters))
            {
                request.FiltersShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filters, "filters", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FiltersShrink))
            {
                query["filters"] = request.FiltersShrink;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowStartTimeBegin))
            {
                query["windowStartTimeBegin"] = request.WindowStartTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowStartTimeEnd))
            {
                query["windowStartTimeEnd"] = request.WindowStartTimeEnd;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOptimizeRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizeRunsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the run records of a specified optimization task. Full result references and frozen outputs are queried by calling GetOptimizeRun.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeRunsResponse
        /// </returns>
        public ListOptimizeRunsResponse ListOptimizeRuns(string agentSpace, string optimizeTaskName, ListOptimizeRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListOptimizeRunsWithOptions(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the run records of a specified optimization task. Full result references and frozen outputs are queried by calling GetOptimizeRun.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeRunsResponse
        /// </returns>
        public async Task<ListOptimizeRunsResponse> ListOptimizeRunsAsync(string agentSpace, string optimizeTaskName, ListOptimizeRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListOptimizeRunsWithOptionsAsync(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for optimization tasks in a specified AgentSpace and returns the task status, configuration, and scheduling checkpoints.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeTasksResponse
        /// </returns>
        public ListOptimizeTasksResponse ListOptimizeTasksWithOptions(string agentSpace, ListOptimizeTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasActiveRun))
            {
                query["hasActiveRun"] = request.HasActiveRun;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NamePrefix))
            {
                query["namePrefix"] = request.NamePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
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
                Action = "ListOptimizeTasks",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizeTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for optimization tasks in a specified AgentSpace and returns the task status, configuration, and scheduling checkpoints.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeTasksResponse
        /// </returns>
        public async Task<ListOptimizeTasksResponse> ListOptimizeTasksWithOptionsAsync(string agentSpace, ListOptimizeTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasActiveRun))
            {
                query["hasActiveRun"] = request.HasActiveRun;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NamePrefix))
            {
                query["namePrefix"] = request.NamePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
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
                Action = "ListOptimizeTasks",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOptimizeTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for optimization tasks in a specified AgentSpace and returns the task status, configuration, and scheduling checkpoints.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeTasksResponse
        /// </returns>
        public ListOptimizeTasksResponse ListOptimizeTasks(string agentSpace, ListOptimizeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListOptimizeTasksWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for optimization tasks in a specified AgentSpace and returns the task status, configuration, and scheduling checkpoints.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOptimizeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOptimizeTasksResponse
        /// </returns>
        public async Task<ListOptimizeTasksResponse> ListOptimizeTasksAsync(string agentSpace, ListOptimizeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListOptimizeTasksWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipeline draft summaries. Supports filtering by associated pipeline name and draft type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries draft or published snapshot summaries for a specified AgentSpace by associated pipeline name and draft type. The list does not return the full draft content.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineDraftsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineDraftsResponse
        /// </returns>
        public ListPipelineDraftsResponse ListPipelineDraftsWithOptions(string agentSpace, ListPipelineDraftsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DraftType))
            {
                query["draftType"] = request.DraftType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                query["pipelineName"] = request.PipelineName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelineDrafts",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelineDraftsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipeline draft summaries. Supports filtering by associated pipeline name and draft type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries draft or published snapshot summaries for a specified AgentSpace by associated pipeline name and draft type. The list does not return the full draft content.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineDraftsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineDraftsResponse
        /// </returns>
        public async Task<ListPipelineDraftsResponse> ListPipelineDraftsWithOptionsAsync(string agentSpace, ListPipelineDraftsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DraftType))
            {
                query["draftType"] = request.DraftType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                query["pipelineName"] = request.PipelineName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelineDrafts",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelineDraftsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipeline draft summaries. Supports filtering by associated pipeline name and draft type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries draft or published snapshot summaries for a specified AgentSpace by associated pipeline name and draft type. The list does not return the full draft content.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineDraftsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineDraftsResponse
        /// </returns>
        public ListPipelineDraftsResponse ListPipelineDrafts(string agentSpace, ListPipelineDraftsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListPipelineDraftsWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipeline draft summaries. Supports filtering by associated pipeline name and draft type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries draft or published snapshot summaries for a specified AgentSpace by associated pipeline name and draft type. The list does not return the full draft content.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineDraftsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineDraftsResponse
        /// </returns>
        public async Task<ListPipelineDraftsResponse> ListPipelineDraftsAsync(string agentSpace, ListPipelineDraftsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListPipelineDraftsWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the pipeline run history. This operation supports filtering by status, trigger type, and time range, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the ListPipelineRuns operation to query the pipeline run history. You can filter the results by status, trigger type, and time range, and use cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineRunsResponse
        /// </returns>
        public ListPipelineRunsResponse ListPipelineRunsWithOptions(string agentSpace, string pipelineName, ListPipelineRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerType))
            {
                query["triggerType"] = request.TriggerType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelineRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelineRunsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the pipeline run history. This operation supports filtering by status, trigger type, and time range, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the ListPipelineRuns operation to query the pipeline run history. You can filter the results by status, trigger type, and time range, and use cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineRunsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineRunsResponse
        /// </returns>
        public async Task<ListPipelineRunsResponse> ListPipelineRunsWithOptionsAsync(string agentSpace, string pipelineName, ListPipelineRunsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerType))
            {
                query["triggerType"] = request.TriggerType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelineRuns",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/runs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelineRunsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the pipeline run history. This operation supports filtering by status, trigger type, and time range, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the ListPipelineRuns operation to query the pipeline run history. You can filter the results by status, trigger type, and time range, and use cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineRunsResponse
        /// </returns>
        public ListPipelineRunsResponse ListPipelineRuns(string agentSpace, string pipelineName, ListPipelineRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListPipelineRunsWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the pipeline run history. This operation supports filtering by status, trigger type, and time range, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the ListPipelineRuns operation to query the pipeline run history. You can filter the results by status, trigger type, and time range, and use cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelineRunsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelineRunsResponse
        /// </returns>
        public async Task<ListPipelineRunsResponse> ListPipelineRunsAsync(string agentSpace, string pipelineName, ListPipelineRunsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListPipelineRunsWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListPipelines to query a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelinesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelinesResponse
        /// </returns>
        public ListPipelinesResponse ListPipelinesWithOptions(string agentSpace, ListPipelinesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineKind))
            {
                query["pipelineKind"] = request.PipelineKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                query["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleStatus))
            {
                query["scheduleStatus"] = request.ScheduleStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                query["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SinkName))
            {
                query["sinkName"] = request.SinkName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelines",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelinesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListPipelines to query a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelinesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPipelinesResponse
        /// </returns>
        public async Task<ListPipelinesResponse> ListPipelinesWithOptionsAsync(string agentSpace, ListPipelinesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineKind))
            {
                query["pipelineKind"] = request.PipelineKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                query["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleStatus))
            {
                query["scheduleStatus"] = request.ScheduleStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                query["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SinkName))
            {
                query["sinkName"] = request.SinkName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPipelines",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPipelinesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListPipelines to query a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelinesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelinesResponse
        /// </returns>
        public ListPipelinesResponse ListPipelines(string agentSpace, ListPipelinesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListPipelinesWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls ListPipelines to query a list of pipelines. Supports filtering by name, schedule type, and schedule status, and uses cursor-based pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPipelinesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPipelinesResponse
        /// </returns>
        public async Task<ListPipelinesResponse> ListPipelinesAsync(string agentSpace, ListPipelinesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListPipelinesWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the resources associated with tags.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListTagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public ListTagResourcesResponse ListTagResourcesWithOptions(ListTagResourcesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTagResourcesShrinkRequest request = new ListTagResourcesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceId))
            {
                request.ResourceIdShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceId, "resourceId", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Tag))
            {
                request.TagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Tag, "tag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdShrink))
            {
                query["resourceId"] = request.ResourceIdShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagShrink))
            {
                query["tag"] = request.TagShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the resources associated with tags.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListTagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public async Task<ListTagResourcesResponse> ListTagResourcesWithOptionsAsync(ListTagResourcesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTagResourcesShrinkRequest request = new ListTagResourcesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceId))
            {
                request.ResourceIdShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceId, "resourceId", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Tag))
            {
                request.TagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Tag, "tag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdShrink))
            {
                query["resourceId"] = request.ResourceIdShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagShrink))
            {
                query["tag"] = request.TagShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the resources associated with tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public ListTagResourcesResponse ListTagResources(ListTagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListTagResourcesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the resources associated with tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public async Task<ListTagResourcesResponse> ListTagResourcesAsync(ListTagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListTagResourcesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PausePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PausePipelineResponse
        /// </returns>
        public PausePipelineResponse PausePipelineWithOptions(string agentSpace, string pipelineName, PausePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PausePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/pause",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PausePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PausePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PausePipelineResponse
        /// </returns>
        public async Task<PausePipelineResponse> PausePipelineWithOptionsAsync(string agentSpace, string pipelineName, PausePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PausePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/pause",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PausePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PausePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// PausePipelineResponse
        /// </returns>
        public PausePipelineResponse PausePipeline(string agentSpace, string pipelineName, PausePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return PausePipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PausePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// PausePipelineResponse
        /// </returns>
        public async Task<PausePipelineResponse> PausePipelineAsync(string agentSpace, string pipelineName, PausePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await PausePipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Previews a pipeline. Runs a trial query based on the specified data source, node orchestration, and time range without creating pipeline resources, and returns a small amount of sample data to authenticate parameter settings and preview processing results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>agentSpace must be an AgentSpace created under the current account.</description></item>
        /// <item><description>source.type supports <c>logstore</c>, <c>dataset</c>, <c>trace</c>, and <c>oss</c>. If you select <c>logstore</c>, the project and Logstore used must be authorized in the AgentSpace and reside in the same region.</description></item>
        /// <item><description>If you select <c>oss</c>, specify source.oss and omit source.inputFields. The server infers the input fields and ignores fromTime and toTime. To preview directly, set pipeline.nodes to <c>[]</c>. Audio, video (<c>media</c>), and MCAP (<c>mcap</c>) support only the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The id of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>When previewing audio, video, and MCAP, the directory still lists objects, but no HEAD requests are sent to candidate files. A successful preview does not guarantee that the files can be imported. During formal execution, the service checks whether the files exist, are non-empty, and are readable before processing records.</description></item>
        /// <item><description>For other sources, you must pass a non-empty pipeline.nodes array and provide fromTime and toTime in Unix seconds. fromTime must be less than toTime.</description></item>
        /// <item><description>The preview returns up to 5 samples and filters out internal fields of the data source. OSS tries up to 5 candidate records per batch. Records that fail to be processed or are filtered out also count towards the limit, and no additional samples are provided. If the sample is empty but the schema can be inferred, meta.schema is still returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PreviewPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PreviewPipelineResponse
        /// </returns>
        public PreviewPipelineResponse PreviewPipelineWithOptions(string agentSpace, PreviewPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromTime))
            {
                body["fromTime"] = request.FromTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ToTime))
            {
                body["toTime"] = request.ToTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PreviewPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/preview",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PreviewPipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Previews a pipeline. Runs a trial query based on the specified data source, node orchestration, and time range without creating pipeline resources, and returns a small amount of sample data to authenticate parameter settings and preview processing results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>agentSpace must be an AgentSpace created under the current account.</description></item>
        /// <item><description>source.type supports <c>logstore</c>, <c>dataset</c>, <c>trace</c>, and <c>oss</c>. If you select <c>logstore</c>, the project and Logstore used must be authorized in the AgentSpace and reside in the same region.</description></item>
        /// <item><description>If you select <c>oss</c>, specify source.oss and omit source.inputFields. The server infers the input fields and ignores fromTime and toTime. To preview directly, set pipeline.nodes to <c>[]</c>. Audio, video (<c>media</c>), and MCAP (<c>mcap</c>) support only the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The id of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>When previewing audio, video, and MCAP, the directory still lists objects, but no HEAD requests are sent to candidate files. A successful preview does not guarantee that the files can be imported. During formal execution, the service checks whether the files exist, are non-empty, and are readable before processing records.</description></item>
        /// <item><description>For other sources, you must pass a non-empty pipeline.nodes array and provide fromTime and toTime in Unix seconds. fromTime must be less than toTime.</description></item>
        /// <item><description>The preview returns up to 5 samples and filters out internal fields of the data source. OSS tries up to 5 candidate records per batch. Records that fail to be processed or are filtered out also count towards the limit, and no additional samples are provided. If the sample is empty but the schema can be inferred, meta.schema is still returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PreviewPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PreviewPipelineResponse
        /// </returns>
        public async Task<PreviewPipelineResponse> PreviewPipelineWithOptionsAsync(string agentSpace, PreviewPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromTime))
            {
                body["fromTime"] = request.FromTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ToTime))
            {
                body["toTime"] = request.ToTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PreviewPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/preview",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PreviewPipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Previews a pipeline. Runs a trial query based on the specified data source, node orchestration, and time range without creating pipeline resources, and returns a small amount of sample data to authenticate parameter settings and preview processing results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>agentSpace must be an AgentSpace created under the current account.</description></item>
        /// <item><description>source.type supports <c>logstore</c>, <c>dataset</c>, <c>trace</c>, and <c>oss</c>. If you select <c>logstore</c>, the project and Logstore used must be authorized in the AgentSpace and reside in the same region.</description></item>
        /// <item><description>If you select <c>oss</c>, specify source.oss and omit source.inputFields. The server infers the input fields and ignores fromTime and toTime. To preview directly, set pipeline.nodes to <c>[]</c>. Audio, video (<c>media</c>), and MCAP (<c>mcap</c>) support only the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The id of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>When previewing audio, video, and MCAP, the directory still lists objects, but no HEAD requests are sent to candidate files. A successful preview does not guarantee that the files can be imported. During formal execution, the service checks whether the files exist, are non-empty, and are readable before processing records.</description></item>
        /// <item><description>For other sources, you must pass a non-empty pipeline.nodes array and provide fromTime and toTime in Unix seconds. fromTime must be less than toTime.</description></item>
        /// <item><description>The preview returns up to 5 samples and filters out internal fields of the data source. OSS tries up to 5 candidate records per batch. Records that fail to be processed or are filtered out also count towards the limit, and no additional samples are provided. If the sample is empty but the schema can be inferred, meta.schema is still returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PreviewPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// PreviewPipelineResponse
        /// </returns>
        public PreviewPipelineResponse PreviewPipeline(string agentSpace, PreviewPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return PreviewPipelineWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Previews a pipeline. Runs a trial query based on the specified data source, node orchestration, and time range without creating pipeline resources, and returns a small amount of sample data to authenticate parameter settings and preview processing results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>agentSpace must be an AgentSpace created under the current account.</description></item>
        /// <item><description>source.type supports <c>logstore</c>, <c>dataset</c>, <c>trace</c>, and <c>oss</c>. If you select <c>logstore</c>, the project and Logstore used must be authorized in the AgentSpace and reside in the same region.</description></item>
        /// <item><description>If you select <c>oss</c>, specify source.oss and omit source.inputFields. The server infers the input fields and ignores fromTime and toTime. To preview directly, set pipeline.nodes to <c>[]</c>. Audio, video (<c>media</c>), and MCAP (<c>mcap</c>) support only the <c>where</c>, <c>extend</c>, and <c>project</c> row-by-row processing nodes. The id of each node must be non-empty and unique within the same pipeline.</description></item>
        /// <item><description>When previewing audio, video, and MCAP, the directory still lists objects, but no HEAD requests are sent to candidate files. A successful preview does not guarantee that the files can be imported. During formal execution, the service checks whether the files exist, are non-empty, and are readable before processing records.</description></item>
        /// <item><description>For other sources, you must pass a non-empty pipeline.nodes array and provide fromTime and toTime in Unix seconds. fromTime must be less than toTime.</description></item>
        /// <item><description>The preview returns up to 5 samples and filters out internal fields of the data source. OSS tries up to 5 candidate records per batch. Records that fail to be processed or are filtered out also count towards the limit, and no additional samples are provided. If the sample is empty but the schema can be inferred, meta.schema is still returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PreviewPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// PreviewPipelineResponse
        /// </returns>
        public async Task<PreviewPipelineResponse> PreviewPipelineAsync(string agentSpace, PreviewPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await PreviewPipelineWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves or updates a single pipeline draft or published snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates or updates a draft by draft ID in the specified AgentSpace. To save a published snapshot, provide the pipeline name and use published:<pipelineName> as the draft ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PutPipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PutPipelineDraftResponse
        /// </returns>
        public PutPipelineDraftResponse PutPipelineDraftWithOptions(string agentSpace, string draftId, PutPipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DraftType))
            {
                body["draftType"] = request.DraftType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Payload))
            {
                body["payload"] = request.Payload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Summary))
            {
                body["summary"] = request.Summary;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PutPipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PutPipelineDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves or updates a single pipeline draft or published snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates or updates a draft by draft ID in the specified AgentSpace. To save a published snapshot, provide the pipeline name and use published:<pipelineName> as the draft ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PutPipelineDraftRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PutPipelineDraftResponse
        /// </returns>
        public async Task<PutPipelineDraftResponse> PutPipelineDraftWithOptionsAsync(string agentSpace, string draftId, PutPipelineDraftRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DraftType))
            {
                body["draftType"] = request.DraftType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Payload))
            {
                body["payload"] = request.Payload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Summary))
            {
                body["summary"] = request.Summary;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PutPipelineDraft",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(draftId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<PutPipelineDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves or updates a single pipeline draft or published snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates or updates a draft by draft ID in the specified AgentSpace. To save a published snapshot, provide the pipeline name and use published:<pipelineName> as the draft ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PutPipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// PutPipelineDraftResponse
        /// </returns>
        public PutPipelineDraftResponse PutPipelineDraft(string agentSpace, string draftId, PutPipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return PutPipelineDraftWithOptions(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves or updates a single pipeline draft or published snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates or updates a draft by draft ID in the specified AgentSpace. To save a published snapshot, provide the pipeline name and use published:<pipelineName> as the draft ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PutPipelineDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// PutPipelineDraftResponse
        /// </returns>
        public async Task<PutPipelineDraftResponse> PutPipelineDraftAsync(string agentSpace, string draftId, PutPipelineDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await PutPipelineDraftWithOptionsAsync(agentSpace, draftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an audit transformation object from the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>DELETE /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} includes only three required path parameters and does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Data is isolated by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only the ID in configJson.audit_enabled_gateway_instances is removed. If type is set to trace, only the ID in configJson.audit_enabled_trace_apps is removed. Other configuration fields are retained.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the unselected state. Repeated calls when the member is unselected also return 204 instead of 404. If the current AgentSpace does not have an audit configuration, a new configuration is not created for the delete operation.</description></item>
        /// <item><description>The removal operation only modifies the list membership and does not synchronously stop the transformation task. After the change takes effect, the coordinator asynchronously processes the task changes.</description></item>
        /// <item><description>The error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through from the backend as-is.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveAuditConversionSourceResponse
        /// </returns>
        public RemoveAuditConversionSourceResponse RemoveAuditConversionSourceWithOptions(string agentSpace, string type, string instanceID, RemoveAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveAuditConversionSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an audit transformation object from the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>DELETE /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} includes only three required path parameters and does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Data is isolated by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only the ID in configJson.audit_enabled_gateway_instances is removed. If type is set to trace, only the ID in configJson.audit_enabled_trace_apps is removed. Other configuration fields are retained.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the unselected state. Repeated calls when the member is unselected also return 204 instead of 404. If the current AgentSpace does not have an audit configuration, a new configuration is not created for the delete operation.</description></item>
        /// <item><description>The removal operation only modifies the list membership and does not synchronously stop the transformation task. After the change takes effect, the coordinator asynchronously processes the task changes.</description></item>
        /// <item><description>The error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through from the backend as-is.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveAuditConversionSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveAuditConversionSourceResponse
        /// </returns>
        public async Task<RemoveAuditConversionSourceResponse> RemoveAuditConversionSourceWithOptionsAsync(string agentSpace, string type, string instanceID, RemoveAuditConversionSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveAuditConversionSource",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/audit/sources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceID),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveAuditConversionSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an audit transformation object from the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>DELETE /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} includes only three required path parameters and does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Data is isolated by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only the ID in configJson.audit_enabled_gateway_instances is removed. If type is set to trace, only the ID in configJson.audit_enabled_trace_apps is removed. Other configuration fields are retained.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the unselected state. Repeated calls when the member is unselected also return 204 instead of 404. If the current AgentSpace does not have an audit configuration, a new configuration is not created for the delete operation.</description></item>
        /// <item><description>The removal operation only modifies the list membership and does not synchronously stop the transformation task. After the change takes effect, the coordinator asynchronously processes the task changes.</description></item>
        /// <item><description>The error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through from the backend as-is.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveAuditConversionSourceResponse
        /// </returns>
        public RemoveAuditConversionSourceResponse RemoveAuditConversionSource(string agentSpace, string type, string instanceID, RemoveAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RemoveAuditConversionSourceWithOptions(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an audit transformation object from the list.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>DELETE /agentspace/{agentSpace}/audit/sources/{type}/{instanceID} includes only three required path parameters and does not include a JSON request body or query parameters.</description></item>
        /// <item><description>Data is isolated by the complete tenant key consisting of user_id, agent_space, and region_id. The agentSpace parameter is obtained from the path. The user ID and region are obtained from the trusted identity headers of the gateway. The region header is X-Acs-System-Region-Id and cannot be overridden by the request body or query parameters. The service verifies the access permissions and region matching for the AgentSpace.</description></item>
        /// <item><description>If type is set to gateway, only the ID in configJson.audit_enabled_gateway_instances is removed. If type is set to trace, only the ID in configJson.audit_enabled_trace_apps is removed. Other configuration fields are retained.</description></item>
        /// <item><description>An HTTP 204 response with no response body indicates that the member is already in the unselected state. Repeated calls when the member is unselected also return 204 instead of 404. If the current AgentSpace does not have an audit configuration, a new configuration is not created for the delete operation.</description></item>
        /// <item><description>The removal operation only modifies the list membership and does not synchronously stop the transformation task. After the change takes effect, the coordinator asynchronously processes the task changes.</description></item>
        /// <item><description>The error response is an ErrorResponse object that includes requestId (the value of the request ID header, which may be an empty string if missing), code, and message. Error HTTP status codes and response bodies are passed through from the backend as-is.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveAuditConversionSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveAuditConversionSourceResponse
        /// </returns>
        public async Task<RemoveAuditConversionSourceResponse> RemoveAuditConversionSourceAsync(string agentSpace, string type, string instanceID, RemoveAuditConversionSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RemoveAuditConversionSourceWithOptionsAsync(agentSpace, type, instanceID, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ResumePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResumePipelineResponse
        /// </returns>
        public ResumePipelineResponse ResumePipelineWithOptions(string agentSpace, string pipelineName, ResumePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ResumePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/resume",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResumePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ResumePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResumePipelineResponse
        /// </returns>
        public async Task<ResumePipelineResponse> ResumePipelineWithOptionsAsync(string agentSpace, string pipelineName, ResumePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ResumePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/resume",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResumePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ResumePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// ResumePipelineResponse
        /// </returns>
        public ResumePipelineResponse ResumePipeline(string agentSpace, string pipelineName, ResumePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ResumePipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ResumePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// ResumePipelineResponse
        /// </returns>
        public async Task<ResumePipelineResponse> ResumePipelineAsync(string agentSpace, string pipelineName, ResumePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ResumePipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manually triggers a pipeline execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RunPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RunPipelineResponse
        /// </returns>
        public RunPipelineResponse RunPipelineWithOptions(string agentSpace, string pipelineName, RunPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Backfill))
            {
                body["backfill"] = request.Backfill;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromTime))
            {
                body["fromTime"] = request.FromTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ToTime))
            {
                body["toTime"] = request.ToTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RunPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/run",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RunPipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manually triggers a pipeline execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RunPipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RunPipelineResponse
        /// </returns>
        public async Task<RunPipelineResponse> RunPipelineWithOptionsAsync(string agentSpace, string pipelineName, RunPipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Backfill))
            {
                body["backfill"] = request.Backfill;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromTime))
            {
                body["fromTime"] = request.FromTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ToTime))
            {
                body["toTime"] = request.ToTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RunPipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/run",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RunPipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manually triggers a pipeline execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RunPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// RunPipelineResponse
        /// </returns>
        public RunPipelineResponse RunPipeline(string agentSpace, string pipelineName, RunPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RunPipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manually triggers a pipeline execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RunPipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// RunPipelineResponse
        /// </returns>
        public async Task<RunPipelineResponse> RunPipelineAsync(string agentSpace, string pipelineName, RunPipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RunPipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the context.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchContextRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SearchContextResponse
        /// </returns>
        public SearchContextResponse SearchContextWithOptions(string agentSpace, string contextStoreName, SearchContextRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                body["filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Formatted))
            {
                body["formatted"] = request.Formatted;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeInactive))
            {
                body["includeInactive"] = request.IncludeInactive;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetrievalOption))
            {
                body["retrievalOption"] = request.RetrievalOption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StrategyIds))
            {
                body["strategyIds"] = request.StrategyIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Threshold))
            {
                body["threshold"] = request.Threshold;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SearchContext",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/context/search",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SearchContextResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the context.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchContextRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SearchContextResponse
        /// </returns>
        public async Task<SearchContextResponse> SearchContextWithOptionsAsync(string agentSpace, string contextStoreName, SearchContextRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                body["filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Formatted))
            {
                body["formatted"] = request.Formatted;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeInactive))
            {
                body["includeInactive"] = request.IncludeInactive;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetrievalOption))
            {
                body["retrievalOption"] = request.RetrievalOption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StrategyIds))
            {
                body["strategyIds"] = request.StrategyIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Threshold))
            {
                body["threshold"] = request.Threshold;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SearchContext",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName) + "/context/search",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SearchContextResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the context.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchContextRequest
        /// </param>
        /// 
        /// <returns>
        /// SearchContextResponse
        /// </returns>
        public SearchContextResponse SearchContext(string agentSpace, string contextStoreName, SearchContextRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SearchContextWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the context.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchContextRequest
        /// </param>
        /// 
        /// <returns>
        /// SearchContextResponse
        /// </returns>
        public async Task<SearchContextResponse> SearchContextAsync(string agentSpace, string contextStoreName, SearchContextRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SearchContextWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or updates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public TagResourcesResponse TagResourcesWithOptions(TagResourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                body["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                body["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                body["tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or updates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public async Task<TagResourcesResponse> TagResourcesWithOptionsAsync(TagResourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                body["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                body["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                body["tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or updates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public TagResourcesResponse TagResources(TagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return TagResourcesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or updates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public async Task<TagResourcesResponse> TagResourcesAsync(TagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await TagResourcesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Terminates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TerminatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TerminatePipelineResponse
        /// </returns>
        public TerminatePipelineResponse TerminatePipelineWithOptions(string agentSpace, string pipelineName, TerminatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TerminatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/terminate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TerminatePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Terminates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TerminatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TerminatePipelineResponse
        /// </returns>
        public async Task<TerminatePipelineResponse> TerminatePipelineWithOptionsAsync(string agentSpace, string pipelineName, TerminatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TerminatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName) + "/terminate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TerminatePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Terminates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TerminatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// TerminatePipelineResponse
        /// </returns>
        public TerminatePipelineResponse TerminatePipeline(string agentSpace, string pipelineName, TerminatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return TerminatePipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Terminates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TerminatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// TerminatePipelineResponse
        /// </returns>
        public async Task<TerminatePipelineResponse> TerminatePipelineAsync(string agentSpace, string pipelineName, TerminatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await TerminatePipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disassociates tags.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UntagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public UntagResourcesResponse UntagResourcesWithOptions(UntagResourcesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UntagResourcesShrinkRequest request = new UntagResourcesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceId))
            {
                request.ResourceIdShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceId, "resourceId", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TagKey))
            {
                request.TagKeyShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TagKey, "tagKey", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.All))
            {
                query["all"] = request.All;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdShrink))
            {
                query["resourceId"] = request.ResourceIdShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKeyShrink))
            {
                query["tagKey"] = request.TagKeyShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UntagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UntagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disassociates tags.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UntagResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public async Task<UntagResourcesResponse> UntagResourcesWithOptionsAsync(UntagResourcesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UntagResourcesShrinkRequest request = new UntagResourcesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceId))
            {
                request.ResourceIdShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceId, "resourceId", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TagKey))
            {
                request.TagKeyShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TagKey, "tagKey", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.All))
            {
                query["all"] = request.All;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdShrink))
            {
                query["resourceId"] = request.ResourceIdShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKeyShrink))
            {
                query["tagKey"] = request.TagKeyShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UntagResources",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/tags",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UntagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disassociates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UntagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public UntagResourcesResponse UntagResources(UntagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UntagResourcesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disassociates tags.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UntagResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public async Task<UntagResourcesResponse> UntagResourcesAsync(UntagResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UntagResourcesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentSpaceResponse
        /// </returns>
        public UpdateAgentSpaceResponse UpdateAgentSpaceWithOptions(string agentSpace, UpdateAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CmsWorkspace))
            {
                body["cmsWorkspace"] = request.CmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAgentSpaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAgentSpaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentSpaceResponse
        /// </returns>
        public async Task<UpdateAgentSpaceResponse> UpdateAgentSpaceWithOptionsAsync(string agentSpace, UpdateAgentSpaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CmsWorkspace))
            {
                body["cmsWorkspace"] = request.CmsWorkspace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAgentSpace",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAgentSpaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentSpaceResponse
        /// </returns>
        public UpdateAgentSpaceResponse UpdateAgentSpace(string agentSpace, UpdateAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateAgentSpaceWithOptions(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an AgentSpace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAgentSpaceRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentSpaceResponse
        /// </returns>
        public async Task<UpdateAgentSpaceResponse> UpdateAgentSpaceAsync(string agentSpace, UpdateAgentSpaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateAgentSpaceWithOptionsAsync(agentSpace, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the context store configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateContextStoreResponse
        /// </returns>
        public UpdateContextStoreResponse UpdateContextStoreWithOptions(string agentSpace, string contextStoreName, UpdateContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChangeNote))
            {
                body["changeNote"] = request.ChangeNote;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                body["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRuntimeRecallRevision))
            {
                body["expectedRuntimeRecallRevision"] = request.ExpectedRuntimeRecallRevision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateContextStoreResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the context store configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateContextStoreRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateContextStoreResponse
        /// </returns>
        public async Task<UpdateContextStoreResponse> UpdateContextStoreWithOptionsAsync(string agentSpace, string contextStoreName, UpdateContextStoreRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChangeNote))
            {
                body["changeNote"] = request.ChangeNote;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextType))
            {
                body["contextType"] = request.ContextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRuntimeRecallRevision))
            {
                body["expectedRuntimeRecallRevision"] = request.ExpectedRuntimeRecallRevision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reason))
            {
                body["reason"] = request.Reason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateContextStore",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/contextstore/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(contextStoreName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateContextStoreResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the context store configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateContextStoreResponse
        /// </returns>
        public UpdateContextStoreResponse UpdateContextStore(string agentSpace, string contextStoreName, UpdateContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateContextStoreWithOptions(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the context store configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateContextStoreRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateContextStoreResponse
        /// </returns>
        public async Task<UpdateContextStoreResponse> UpdateContextStoreAsync(string agentSpace, string contextStoreName, UpdateContextStoreRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateContextStoreWithOptionsAsync(agentSpace, contextStoreName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the description of a dataset and adds, renames, or deletes fields based on the target schema.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDatasetResponse
        /// </returns>
        public UpdateDatasetResponse UpdateDatasetWithOptions(string agentSpace, string datasetName, UpdateDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Renames))
            {
                body["renames"] = request.Renames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                body["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TtlDays))
            {
                body["ttlDays"] = request.TtlDays;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDatasetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the description of a dataset and adds, renames, or deletes fields based on the target schema.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDatasetRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDatasetResponse
        /// </returns>
        public async Task<UpdateDatasetResponse> UpdateDatasetWithOptionsAsync(string agentSpace, string datasetName, UpdateDatasetRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Renames))
            {
                body["renames"] = request.Renames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                body["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TtlDays))
            {
                body["ttlDays"] = request.TtlDays;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDataset",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/dataset/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(datasetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDatasetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the description of a dataset and adds, renames, or deletes fields based on the target schema.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDatasetResponse
        /// </returns>
        public UpdateDatasetResponse UpdateDataset(string agentSpace, string datasetName, UpdateDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateDatasetWithOptions(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the description of a dataset and adds, renames, or deletes fields based on the target schema.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDatasetRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDatasetResponse
        /// </returns>
        public async Task<UpdateDatasetResponse> UpdateDatasetAsync(string agentSpace, string datasetName, UpdateDatasetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateDatasetWithOptionsAsync(agentSpace, datasetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationRunResponse
        /// </returns>
        public UpdateEvaluationRunResponse UpdateEvaluationRunWithOptions(string agentSpace, string taskId, string runId, UpdateEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "UpdateEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluationRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationRunResponse
        /// </returns>
        public async Task<UpdateEvaluationRunResponse> UpdateEvaluationRunWithOptionsAsync(string agentSpace, string taskId, string runId, UpdateEvaluationRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "UpdateEvaluationRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/run/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(runId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluationRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationRunResponse
        /// </returns>
        public UpdateEvaluationRunResponse UpdateEvaluationRun(string agentSpace, string taskId, string runId, UpdateEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateEvaluationRunWithOptions(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation run.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationRunResponse
        /// </returns>
        public async Task<UpdateEvaluationRunResponse> UpdateEvaluationRunAsync(string agentSpace, string taskId, string runId, UpdateEvaluationRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateEvaluationRunWithOptionsAsync(agentSpace, taskId, runId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationTaskResponse
        /// </returns>
        public UpdateEvaluationTaskResponse UpdateEvaluationTaskWithOptions(string agentSpace, string taskId, UpdateEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataFilter))
            {
                body["dataFilter"] = request.DataFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunStrategies))
            {
                body["runStrategies"] = request.RunStrategies;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tags))
            {
                body["tags"] = request.Tags;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationTaskResponse
        /// </returns>
        public async Task<UpdateEvaluationTaskResponse> UpdateEvaluationTaskWithOptionsAsync(string agentSpace, string taskId, UpdateEvaluationTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataFilter))
            {
                body["dataFilter"] = request.DataFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunStrategies))
            {
                body["runStrategies"] = request.RunStrategies;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tags))
            {
                body["tags"] = request.Tags;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluationTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluation-task/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationTaskResponse
        /// </returns>
        public UpdateEvaluationTaskResponse UpdateEvaluationTask(string agentSpace, string taskId, UpdateEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateEvaluationTaskWithOptions(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluationTaskResponse
        /// </returns>
        public async Task<UpdateEvaluationTaskResponse> UpdateEvaluationTaskAsync(string agentSpace, string taskId, UpdateEvaluationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateEvaluationTaskWithOptionsAsync(agentSpace, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorResponse
        /// </returns>
        public UpdateEvaluatorResponse UpdateEvaluatorWithOptions(string agentSpace, string name, UpdateEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Annotations))
            {
                body["annotations"] = request.Annotations;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateVersion))
            {
                body["createVersion"] = request.CreateVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorResponse
        /// </returns>
        public async Task<UpdateEvaluatorResponse> UpdateEvaluatorWithOptionsAsync(string agentSpace, string name, UpdateEvaluatorRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Annotations))
            {
                body["annotations"] = request.Annotations;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateVersion))
            {
                body["createVersion"] = request.CreateVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluator",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorResponse
        /// </returns>
        public UpdateEvaluatorResponse UpdateEvaluator(string agentSpace, string name, UpdateEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateEvaluatorWithOptions(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorResponse
        /// </returns>
        public async Task<UpdateEvaluatorResponse> UpdateEvaluatorAsync(string agentSpace, string name, UpdateEvaluatorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateEvaluatorWithOptionsAsync(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorSkillResponse
        /// </returns>
        public UpdateEvaluatorSkillResponse UpdateEvaluatorSkillWithOptions(string name, string skillName, UpdateEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enable))
            {
                body["enable"] = request.Enable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                body["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Files))
            {
                body["files"] = request.Files;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorSkillRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorSkillResponse
        /// </returns>
        public async Task<UpdateEvaluatorSkillResponse> UpdateEvaluatorSkillWithOptionsAsync(string name, string skillName, UpdateEvaluatorSkillRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentSpace))
            {
                query["agentSpace"] = request.AgentSpace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enable))
            {
                body["enable"] = request.Enable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EvaluatorVersion))
            {
                body["evaluatorVersion"] = request.EvaluatorVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Files))
            {
                body["files"] = request.Files;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluatorSkill",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluator/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/skill/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(skillName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorSkillResponse
        /// </returns>
        public UpdateEvaluatorSkillResponse UpdateEvaluatorSkill(string name, string skillName, UpdateEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateEvaluatorSkillWithOptions(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an evaluator skill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorSkillResponse
        /// </returns>
        public async Task<UpdateEvaluatorSkillResponse> UpdateEvaluatorSkillAsync(string name, string skillName, UpdateEvaluatorSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateEvaluatorSkillWithOptionsAsync(name, skillName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status of an evaluator version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Publishes a saved evaluator draft, takes a published version offline, or brings an offline version back online.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorVersionStatusRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorVersionStatusResponse
        /// </returns>
        public UpdateEvaluatorVersionStatusResponse UpdateEvaluatorVersionStatusWithOptions(string agentSpace, string name, UpdateEvaluatorVersionStatusRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedStatus))
            {
                body["expectedStatus"] = request.ExpectedStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluatorVersionStatus",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/version-status",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorVersionStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status of an evaluator version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Publishes a saved evaluator draft, takes a published version offline, or brings an offline version back online.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorVersionStatusRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorVersionStatusResponse
        /// </returns>
        public async Task<UpdateEvaluatorVersionStatusResponse> UpdateEvaluatorVersionStatusWithOptionsAsync(string agentSpace, string name, UpdateEvaluatorVersionStatusRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedStatus))
            {
                body["expectedStatus"] = request.ExpectedStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Version))
            {
                body["version"] = request.Version;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VersionDescription))
            {
                body["versionDescription"] = request.VersionDescription;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEvaluatorVersionStatus",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/evaluators/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name) + "/version-status",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEvaluatorVersionStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status of an evaluator version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Publishes a saved evaluator draft, takes a published version offline, or brings an offline version back online.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorVersionStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorVersionStatusResponse
        /// </returns>
        public UpdateEvaluatorVersionStatusResponse UpdateEvaluatorVersionStatus(string agentSpace, string name, UpdateEvaluatorVersionStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateEvaluatorVersionStatusWithOptions(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status of an evaluator version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Publishes a saved evaluator draft, takes a published version offline, or brings an offline version back online.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateEvaluatorVersionStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEvaluatorVersionStatusResponse
        /// </returns>
        public async Task<UpdateEvaluatorVersionStatusResponse> UpdateEvaluatorVersionStatusAsync(string agentSpace, string name, UpdateEvaluatorVersionStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateEvaluatorVersionStatusWithOptionsAsync(agentSpace, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a specified experiment plan by calling UpdateExperimentPlan. Unpassed fields remain unchanged. Only plans created by the current account can be updated.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentPlanResponse
        /// </returns>
        public UpdateExperimentPlanResponse UpdateExperimentPlanWithOptions(string agentSpace, string planId, UpdateExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                body["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetProject))
            {
                body["datasetProject"] = request.DatasetProject;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetVersion))
            {
                body["datasetVersion"] = request.DatasetVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentType))
            {
                body["experimentType"] = request.ExperimentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Experiments))
            {
                body["experiments"] = request.Experiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                body["planName"] = request.PlanName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuerySql))
            {
                body["querySql"] = request.QuerySql;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SelectedItemIds))
            {
                body["selectedItemIds"] = request.SelectedItemIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExperimentPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a specified experiment plan by calling UpdateExperimentPlan. Unpassed fields remain unchanged. Only plans created by the current account can be updated.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentPlanResponse
        /// </returns>
        public async Task<UpdateExperimentPlanResponse> UpdateExperimentPlanWithOptionsAsync(string agentSpace, string planId, UpdateExperimentPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetId))
            {
                body["datasetId"] = request.DatasetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetProject))
            {
                body["datasetProject"] = request.DatasetProject;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasetVersion))
            {
                body["datasetVersion"] = request.DatasetVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Evaluators))
            {
                body["evaluators"] = request.Evaluators;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExperimentType))
            {
                body["experimentType"] = request.ExperimentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Experiments))
            {
                body["experiments"] = request.Experiments;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PipelineName))
            {
                body["pipelineName"] = request.PipelineName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanName))
            {
                body["planName"] = request.PlanName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuerySql))
            {
                body["querySql"] = request.QuerySql;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SelectedItemIds))
            {
                body["selectedItemIds"] = request.SelectedItemIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExperimentPlan",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experiments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExperimentPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a specified experiment plan by calling UpdateExperimentPlan. Unpassed fields remain unchanged. Only plans created by the current account can be updated.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentPlanResponse
        /// </returns>
        public UpdateExperimentPlanResponse UpdateExperimentPlan(string agentSpace, string planId, UpdateExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateExperimentPlanWithOptions(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a specified experiment plan by calling UpdateExperimentPlan. Unpassed fields remain unchanged. Only plans created by the current account can be updated.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentPlanResponse
        /// </returns>
        public async Task<UpdateExperimentPlanResponse> UpdateExperimentPlanAsync(string agentSpace, string planId, UpdateExperimentPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateExperimentPlanWithOptionsAsync(agentSpace, planId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls UpdateExperimentRun to update the name, status, and task counts of an experiment record. Fields that are not specified remain unchanged. Typical sequence for an offline experiment: running → progress writeback → completed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentRunResponse
        /// </returns>
        public UpdateExperimentRunResponse UpdateExperimentRunWithOptions(string agentSpace, string recordId, UpdateExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedAt))
            {
                body["completedAt"] = request.CompletedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedTasks))
            {
                body["completedTasks"] = request.CompletedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutedAt))
            {
                body["executedAt"] = request.ExecutedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FailedTasks))
            {
                body["failedTasks"] = request.FailedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordName))
            {
                body["recordName"] = request.RecordName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TotalTasks))
            {
                body["totalTasks"] = request.TotalTasks;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExperimentRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls UpdateExperimentRun to update the name, status, and task counts of an experiment record. Fields that are not specified remain unchanged. Typical sequence for an offline experiment: running → progress writeback → completed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentRunResponse
        /// </returns>
        public async Task<UpdateExperimentRunResponse> UpdateExperimentRunWithOptionsAsync(string agentSpace, string recordId, UpdateExperimentRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedAt))
            {
                body["completedAt"] = request.CompletedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompletedTasks))
            {
                body["completedTasks"] = request.CompletedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutedAt))
            {
                body["executedAt"] = request.ExecutedAt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FailedTasks))
            {
                body["failedTasks"] = request.FailedTasks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordName))
            {
                body["recordName"] = request.RecordName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TotalTasks))
            {
                body["totalTasks"] = request.TotalTasks;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExperimentRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/api/v1/experimentruns/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/records/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(recordId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExperimentRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls UpdateExperimentRun to update the name, status, and task counts of an experiment record. Fields that are not specified remain unchanged. Typical sequence for an offline experiment: running → progress writeback → completed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentRunResponse
        /// </returns>
        public UpdateExperimentRunResponse UpdateExperimentRun(string agentSpace, string recordId, UpdateExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateExperimentRunWithOptions(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an experiment run.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls UpdateExperimentRun to update the name, status, and task counts of an experiment record. Fields that are not specified remain unchanged. Typical sequence for an offline experiment: running → progress writeback → completed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateExperimentRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExperimentRunResponse
        /// </returns>
        public async Task<UpdateExperimentRunResponse> UpdateExperimentRunAsync(string agentSpace, string recordId, UpdateExperimentRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateExperimentRunWithOptionsAsync(agentSpace, recordId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGymResponse
        /// </returns>
        public UpdateGymResponse UpdateGymWithOptions(string agentSpace, string gymId, UpdateGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DesiredState))
            {
                body["desiredState"] = request.DesiredState;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGymResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateGymRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGymResponse
        /// </returns>
        public async Task<UpdateGymResponse> UpdateGymWithOptionsAsync(string agentSpace, string gymId, UpdateGymRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DesiredState))
            {
                body["desiredState"] = request.DesiredState;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGym",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/gyms/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(gymId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGymResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateGymRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGymResponse
        /// </returns>
        public UpdateGymResponse UpdateGym(string agentSpace, string gymId, UpdateGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateGymWithOptions(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gym.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateGymRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGymResponse
        /// </returns>
        public async Task<UpdateGymResponse> UpdateGymAsync(string agentSpace, string gymId, UpdateGymRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateGymWithOptionsAsync(agentSpace, gymId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the configurations explicitly passed in the request body and synchronizes only the task policies affected by the changes. Returns 400 InvalidParameter if a parameter is invalid. Returns 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist if the space or project does not exist. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs. Returns 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizationProjectResponse
        /// </returns>
        public UpdateOptimizationProjectResponse UpdateOptimizationProjectWithOptions(string agentSpace, string projectName, UpdateOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizationProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the configurations explicitly passed in the request body and synchronizes only the task policies affected by the changes. Returns 400 InvalidParameter if a parameter is invalid. Returns 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist if the space or project does not exist. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs. Returns 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateOptimizationProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizationProjectResponse
        /// </returns>
        public async Task<UpdateOptimizationProjectResponse> UpdateOptimizationProjectWithOptionsAsync(string agentSpace, string projectName, UpdateOptimizationProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizationProject",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizationprojects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizationProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the configurations explicitly passed in the request body and synchronizes only the task policies affected by the changes. Returns 400 InvalidParameter if a parameter is invalid. Returns 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist if the space or project does not exist. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs. Returns 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizationProjectResponse
        /// </returns>
        public UpdateOptimizationProjectResponse UpdateOptimizationProject(string agentSpace, string projectName, UpdateOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateOptimizationProjectWithOptions(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an optimization project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the configurations explicitly passed in the request body and synchronizes only the task policies affected by the changes. Returns 400 InvalidParameter if a parameter is invalid. Returns 404 AgentSpaceNotExist or 404 OptimizationProjectNotExist if the space or project does not exist. Returns 409 IdempotentParameterMismatch if the same token is used for different requests. Returns 409 OptimizationProjectConflict if a resource status conflict occurs. Returns 409 AgentSpaceOperationInProgress if the AgentSpace is processing other resource operations. The error response includes requestId, code, and message.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateOptimizationProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizationProjectResponse
        /// </returns>
        public async Task<UpdateOptimizationProjectResponse> UpdateOptimizationProjectAsync(string agentSpace, string projectName, UpdateOptimizationProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateOptimizationProjectWithOptionsAsync(agentSpace, projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run by setting status to Cancelled, or retries a failed artifact application by setting extra.application.action to retry without specifying status.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeRunResponse
        /// </returns>
        public UpdateOptimizeRunResponse UpdateOptimizeRunWithOptions(string agentSpace, string optimizeTaskName, string optimizeRunId, UpdateOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Extra))
            {
                body["extra"] = request.Extra;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeRunId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizeRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run by setting status to Cancelled, or retries a failed artifact application by setting extra.application.action to retry without specifying status.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeRunRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeRunResponse
        /// </returns>
        public async Task<UpdateOptimizeRunResponse> UpdateOptimizeRunWithOptionsAsync(string agentSpace, string optimizeTaskName, string optimizeRunId, UpdateOptimizeRunRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Extra))
            {
                body["extra"] = request.Extra;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizeRun",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName) + "/runs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeRunId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizeRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run by setting status to Cancelled, or retries a failed artifact application by setting extra.application.action to retry without specifying status.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeRunResponse
        /// </returns>
        public UpdateOptimizeRunResponse UpdateOptimizeRun(string agentSpace, string optimizeTaskName, string optimizeRunId, UpdateOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateOptimizeRunWithOptions(agentSpace, optimizeTaskName, optimizeRunId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a run by setting status to Cancelled, or retries a failed artifact application by setting extra.application.action to retry without specifying status.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeRunRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeRunResponse
        /// </returns>
        public async Task<UpdateOptimizeRunResponse> UpdateOptimizeRunAsync(string agentSpace, string optimizeTaskName, string optimizeRunId, UpdateOptimizeRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateOptimizeRunWithOptionsAsync(agentSpace, optimizeTaskName, optimizeRunId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status and type-specific configurations of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeTaskResponse
        /// </returns>
        public UpdateOptimizeTaskResponse UpdateOptimizeTaskWithOptions(string agentSpace, string optimizeTaskName, UpdateOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedUpdateTime))
            {
                body["expectedUpdateTime"] = request.ExpectedUpdateTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizeTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status and type-specific configurations of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeTaskResponse
        /// </returns>
        public async Task<UpdateOptimizeTaskResponse> UpdateOptimizeTaskWithOptionsAsync(string agentSpace, string optimizeTaskName, UpdateOptimizeTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedUpdateTime))
            {
                body["expectedUpdateTime"] = request.ExpectedUpdateTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOptimizeTask",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/optimizetasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(optimizeTaskName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOptimizeTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status and type-specific configurations of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeTaskResponse
        /// </returns>
        public UpdateOptimizeTaskResponse UpdateOptimizeTask(string agentSpace, string optimizeTaskName, UpdateOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateOptimizeTaskWithOptions(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the status and type-specific configurations of a specified optimization task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOptimizeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOptimizeTaskResponse
        /// </returns>
        public async Task<UpdateOptimizeTaskResponse> UpdateOptimizeTaskAsync(string agentSpace, string optimizeTaskName, UpdateOptimizeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateOptimizeTaskWithOptionsAsync(agentSpace, optimizeTaskName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePipelineResponse
        /// </returns>
        public UpdatePipelineResponse UpdatePipelineWithOptions(string agentSpace, string pipelineName, UpdatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutePolicy))
            {
                body["executePolicy"] = request.ExecutePolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sink))
            {
                body["sink"] = request.Sink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePipelineResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePipelineRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePipelineResponse
        /// </returns>
        public async Task<UpdatePipelineResponse> UpdatePipelineWithOptionsAsync(string agentSpace, string pipelineName, UpdatePipelineRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["clientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutePolicy))
            {
                body["executePolicy"] = request.ExecutePolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Pipeline))
            {
                body["pipeline"] = request.Pipeline;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sink))
            {
                body["sink"] = request.Sink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["source"] = request.Source;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePipeline",
                Version = "2026-05-20",
                Protocol = "HTTPS",
                Pathname = "/agentspace/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(agentSpace) + "/pipeline/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(pipelineName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePipelineResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePipelineResponse
        /// </returns>
        public UpdatePipelineResponse UpdatePipeline(string agentSpace, string pipelineName, UpdatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdatePipelineWithOptions(agentSpace, pipelineName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a pipeline.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePipelineRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePipelineResponse
        /// </returns>
        public async Task<UpdatePipelineResponse> UpdatePipelineAsync(string agentSpace, string pipelineName, UpdatePipelineRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdatePipelineWithOptionsAsync(agentSpace, pipelineName, request, headers, runtime);
        }

    }
}
