// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Ada20260701.Models;

namespace AlibabaCloud.SDK.Ada20260701
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Ada";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("ada", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Stops a session execution or cancels a specified turn.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If <c>Params._meta.promptId</c> is provided, only that turn is canceled. If omitted, the current execution of the session is canceled. To avoid affecting other turns, use the actual <c>promptId</c> obtained from the response stream instead of the request <c>Id</c>. A cancellation receipt does not mean the turn has ended, nor does it revoke external operations that have already occurred. After calling this operation, continue reading the original response stream or resume reading through <c>LoadAgentSession</c> to confirm the desired state of the target turn. Disconnecting the stream connection cannot replace a cancellation request.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CancelAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentSessionResponse
        /// </returns>
        public CancelAgentSessionResponse CancelAgentSessionWithOptions(CancelAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CancelAgentSessionShrinkRequest request = new CancelAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session execution or cancels a specified turn.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If <c>Params._meta.promptId</c> is provided, only that turn is canceled. If omitted, the current execution of the session is canceled. To avoid affecting other turns, use the actual <c>promptId</c> obtained from the response stream instead of the request <c>Id</c>. A cancellation receipt does not mean the turn has ended, nor does it revoke external operations that have already occurred. After calling this operation, continue reading the original response stream or resume reading through <c>LoadAgentSession</c> to confirm the desired state of the target turn. Disconnecting the stream connection cannot replace a cancellation request.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CancelAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentSessionResponse
        /// </returns>
        public async Task<CancelAgentSessionResponse> CancelAgentSessionWithOptionsAsync(CancelAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CancelAgentSessionShrinkRequest request = new CancelAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session execution or cancels a specified turn.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If <c>Params._meta.promptId</c> is provided, only that turn is canceled. If omitted, the current execution of the session is canceled. To avoid affecting other turns, use the actual <c>promptId</c> obtained from the response stream instead of the request <c>Id</c>. A cancellation receipt does not mean the turn has ended, nor does it revoke external operations that have already occurred. After calling this operation, continue reading the original response stream or resume reading through <c>LoadAgentSession</c> to confirm the desired state of the target turn. Disconnecting the stream connection cannot replace a cancellation request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentSessionResponse
        /// </returns>
        public CancelAgentSessionResponse CancelAgentSession(CancelAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session execution or cancels a specified turn.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If <c>Params._meta.promptId</c> is provided, only that turn is canceled. If omitted, the current execution of the session is canceled. To avoid affecting other turns, use the actual <c>promptId</c> obtained from the response stream instead of the request <c>Id</c>. A cancellation receipt does not mean the turn has ended, nor does it revoke external operations that have already occurred. After calling this operation, continue reading the original response stream or resume reading through <c>LoadAgentSession</c> to confirm the desired state of the target turn. Disconnecting the stream connection cannot replace a cancellation request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentSessionResponse
        /// </returns>
        public async Task<CancelAgentSessionResponse> CancelAgentSessionAsync(CancelAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a running dashboard query job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can cancel queries that execute under this dashboard.</description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only cancel queries that they initiated to execute in the current published version (<c>PublishedVersion</c>). Querying or canceling execution records of other users or non-published versions returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>If the caller does not have access permissions for the dashboard, <c>403 Forbidden.Dashboard</c> is returned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Cancellation results:<list type="bullet">
        /// <item><description>A returned <c>Status: &quot;CANCELLED&quot;</c> indicates that the job is still in the queue and has been directly marked as canceled locally.</description></item>
        /// <item><description>A returned <c>Status: &quot;CANCELLING&quot;</c> indicates that the cancellation request has been accepted but the stop is not yet confirmed. This includes cases where the cancellation instruction has been sent to the upstream data source, the job has entered the result writing phase, or the queue status is undergoing concurrent transitions. You can invoke <c>GetDashboardExecution</c> to check the final status.</description></item>
        /// <item><description>A returned <c>Status: &quot;ALREADY_FINISHED&quot;</c> indicates that the job reached a desired state (succeeded or failed) before the cancellation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelDashboardExecutionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelDashboardExecutionResponse
        /// </returns>
        public CancelDashboardExecutionResponse CancelDashboardExecutionWithOptions(CancelDashboardExecutionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelDashboardExecution",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelDashboardExecutionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a running dashboard query job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can cancel queries that execute under this dashboard.</description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only cancel queries that they initiated to execute in the current published version (<c>PublishedVersion</c>). Querying or canceling execution records of other users or non-published versions returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>If the caller does not have access permissions for the dashboard, <c>403 Forbidden.Dashboard</c> is returned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Cancellation results:<list type="bullet">
        /// <item><description>A returned <c>Status: &quot;CANCELLED&quot;</c> indicates that the job is still in the queue and has been directly marked as canceled locally.</description></item>
        /// <item><description>A returned <c>Status: &quot;CANCELLING&quot;</c> indicates that the cancellation request has been accepted but the stop is not yet confirmed. This includes cases where the cancellation instruction has been sent to the upstream data source, the job has entered the result writing phase, or the queue status is undergoing concurrent transitions. You can invoke <c>GetDashboardExecution</c> to check the final status.</description></item>
        /// <item><description>A returned <c>Status: &quot;ALREADY_FINISHED&quot;</c> indicates that the job reached a desired state (succeeded or failed) before the cancellation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelDashboardExecutionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelDashboardExecutionResponse
        /// </returns>
        public async Task<CancelDashboardExecutionResponse> CancelDashboardExecutionWithOptionsAsync(CancelDashboardExecutionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelDashboardExecution",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelDashboardExecutionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a running dashboard query job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can cancel queries that execute under this dashboard.</description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only cancel queries that they initiated to execute in the current published version (<c>PublishedVersion</c>). Querying or canceling execution records of other users or non-published versions returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>If the caller does not have access permissions for the dashboard, <c>403 Forbidden.Dashboard</c> is returned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Cancellation results:<list type="bullet">
        /// <item><description>A returned <c>Status: &quot;CANCELLED&quot;</c> indicates that the job is still in the queue and has been directly marked as canceled locally.</description></item>
        /// <item><description>A returned <c>Status: &quot;CANCELLING&quot;</c> indicates that the cancellation request has been accepted but the stop is not yet confirmed. This includes cases where the cancellation instruction has been sent to the upstream data source, the job has entered the result writing phase, or the queue status is undergoing concurrent transitions. You can invoke <c>GetDashboardExecution</c> to check the final status.</description></item>
        /// <item><description>A returned <c>Status: &quot;ALREADY_FINISHED&quot;</c> indicates that the job reached a desired state (succeeded or failed) before the cancellation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelDashboardExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelDashboardExecutionResponse
        /// </returns>
        public CancelDashboardExecutionResponse CancelDashboardExecution(CancelDashboardExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelDashboardExecutionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a running dashboard query job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can cancel queries that execute under this dashboard.</description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only cancel queries that they initiated to execute in the current published version (<c>PublishedVersion</c>). Querying or canceling execution records of other users or non-published versions returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>If the caller does not have access permissions for the dashboard, <c>403 Forbidden.Dashboard</c> is returned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Cancellation results:<list type="bullet">
        /// <item><description>A returned <c>Status: &quot;CANCELLED&quot;</c> indicates that the job is still in the queue and has been directly marked as canceled locally.</description></item>
        /// <item><description>A returned <c>Status: &quot;CANCELLING&quot;</c> indicates that the cancellation request has been accepted but the stop is not yet confirmed. This includes cases where the cancellation instruction has been sent to the upstream data source, the job has entered the result writing phase, or the queue status is undergoing concurrent transitions. You can invoke <c>GetDashboardExecution</c> to check the final status.</description></item>
        /// <item><description>A returned <c>Status: &quot;ALREADY_FINISHED&quot;</c> indicates that the job reached a desired state (succeeded or failed) before the cancellation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelDashboardExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelDashboardExecutionResponse
        /// </returns>
        public async Task<CancelDashboardExecutionResponse> CancelDashboardExecutionAsync(CancelDashboardExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelDashboardExecutionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is the unique identifier of the agent within the current tenant. It can only contain English letters, digits, underscores, and hyphens, and must be 1 to 128 characters in length. It cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentResponse
        /// </returns>
        public CreateAgentResponse CreateAgentWithOptions(CreateAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBases))
            {
                body["KnowledgeBases"] = request.KnowledgeBases;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["Skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SystemPrompt))
            {
                body["SystemPrompt"] = request.SystemPrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tools))
            {
                body["Tools"] = request.Tools;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is the unique identifier of the agent within the current tenant. It can only contain English letters, digits, underscores, and hyphens, and must be 1 to 128 characters in length. It cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentResponse
        /// </returns>
        public async Task<CreateAgentResponse> CreateAgentWithOptionsAsync(CreateAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBases))
            {
                body["KnowledgeBases"] = request.KnowledgeBases;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["Skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SystemPrompt))
            {
                body["SystemPrompt"] = request.SystemPrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tools))
            {
                body["Tools"] = request.Tools;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is the unique identifier of the agent within the current tenant. It can only contain English letters, digits, underscores, and hyphens, and must be 1 to 128 characters in length. It cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentResponse
        /// </returns>
        public CreateAgentResponse CreateAgent(CreateAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateAgentWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is the unique identifier of the agent within the current tenant. It can only contain English letters, digits, underscores, and hyphens, and must be 1 to 128 characters in length. It cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentResponse
        /// </returns>
        public async Task<CreateAgentResponse> CreateAgentAsync(CreateAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateAgentWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text session for a specified agent and obtains the session ID required for subsequent calls.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, obtain the name of an agent accessible to the current identity. After the session is created, save <c>JsonRpcResponse.result.sessionId</c> and use it as <c>Params.sessionId</c> for subsequent operations such as <c>PromptAgentSession</c> and <c>LoadAgentSession</c>.
        /// You can set the approval mode during creation. If omitted, the mode defaults to <c>default</c>. The availability of <c>yolo</c> depends on the target agent. An error is returned if it is not supported. This mode does not change the caller\&quot;s permissions or replace business Q&amp;A. To retry the same creation request, reuse the same <c>clientToken</c> and the same business parameters.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSessionResponse
        /// </returns>
        public CreateAgentSessionResponse CreateAgentSessionWithOptions(CreateAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateAgentSessionShrinkRequest request = new CreateAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text session for a specified agent and obtains the session ID required for subsequent calls.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, obtain the name of an agent accessible to the current identity. After the session is created, save <c>JsonRpcResponse.result.sessionId</c> and use it as <c>Params.sessionId</c> for subsequent operations such as <c>PromptAgentSession</c> and <c>LoadAgentSession</c>.
        /// You can set the approval mode during creation. If omitted, the mode defaults to <c>default</c>. The availability of <c>yolo</c> depends on the target agent. An error is returned if it is not supported. This mode does not change the caller\&quot;s permissions or replace business Q&amp;A. To retry the same creation request, reuse the same <c>clientToken</c> and the same business parameters.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSessionResponse
        /// </returns>
        public async Task<CreateAgentSessionResponse> CreateAgentSessionWithOptionsAsync(CreateAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateAgentSessionShrinkRequest request = new CreateAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text session for a specified agent and obtains the session ID required for subsequent calls.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, obtain the name of an agent accessible to the current identity. After the session is created, save <c>JsonRpcResponse.result.sessionId</c> and use it as <c>Params.sessionId</c> for subsequent operations such as <c>PromptAgentSession</c> and <c>LoadAgentSession</c>.
        /// You can set the approval mode during creation. If omitted, the mode defaults to <c>default</c>. The availability of <c>yolo</c> depends on the target agent. An error is returned if it is not supported. This mode does not change the caller\&quot;s permissions or replace business Q&amp;A. To retry the same creation request, reuse the same <c>clientToken</c> and the same business parameters.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSessionResponse
        /// </returns>
        public CreateAgentSessionResponse CreateAgentSession(CreateAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text session for a specified agent and obtains the session ID required for subsequent calls.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, obtain the name of an agent accessible to the current identity. After the session is created, save <c>JsonRpcResponse.result.sessionId</c> and use it as <c>Params.sessionId</c> for subsequent operations such as <c>PromptAgentSession</c> and <c>LoadAgentSession</c>.
        /// You can set the approval mode during creation. If omitted, the mode defaults to <c>default</c>. The availability of <c>yolo</c> depends on the target agent. An error is returned if it is not supported. This mode does not change the caller\&quot;s permissions or replace business Q&amp;A. To retry the same creation request, reuse the same <c>clientToken</c> and the same business parameters.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAgentSessionResponse
        /// </returns>
        public async Task<CreateAgentSessionResponse> CreateAgentSessionAsync(CreateAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dashboard and saves the initial version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You must specify either <c>Source</c> or <c>SourceUploadId</c>, but not both. To use the upload method, first call <c>CreateDashboardSourceUpload</c> to obtain a ticket and upload the envelope JSON (<c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>), and then pass the <c>SourceUploadId</c>.</description></item>
        /// <item><description>If the uploaded envelope already contains <c>filterValues</c>, do not pass <c>FilterValues</c> again in the request. If <c>FilterValues</c> is omitted, the server automatically populates it with the default filter values from the descriptor object.</description></item>
        /// <item><description><c>Title</c> and <c>Description</c> are persisted in the dashboard body and overwrite the fields with the same names in <c>Source.descriptor.metadata</c>. <c>CommitMessage</c> similarly overwrites <c>descriptor.commitMessage</c>. To modify metadata later, call <c>UpdateDashboard</c>.</description></item>
        /// <item><description><c>Name</c> must be unique within the current tenant. If <c>Name</c> is not provided, the server uses the generated <c>DashboardId</c> by default.</description></item>
        /// <item><description>Repeated calls using the same <c>SourceUploadId</c> are idempotent and return the same dashboard and initial version.</description></item>
        /// <item><description>Creation does not automatically publish the dashboard or execute queries. To publish the dashboard, first execute and automatically pin the required query results by calling <c>ExecuteDashboardQueries(AutoPin=true)</c> and polling <c>GetDashboardExecution</c> until <c>Status=SUCCEEDED</c> and <c>AutoPinStatus=PINNED</c>, and then call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardResponse
        /// </returns>
        public CreateDashboardResponse CreateDashboardWithOptions(CreateDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommitMessage))
            {
                body["CommitMessage"] = request.CommitMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUploadId))
            {
                body["SourceUploadId"] = request.SourceUploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDashboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dashboard and saves the initial version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You must specify either <c>Source</c> or <c>SourceUploadId</c>, but not both. To use the upload method, first call <c>CreateDashboardSourceUpload</c> to obtain a ticket and upload the envelope JSON (<c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>), and then pass the <c>SourceUploadId</c>.</description></item>
        /// <item><description>If the uploaded envelope already contains <c>filterValues</c>, do not pass <c>FilterValues</c> again in the request. If <c>FilterValues</c> is omitted, the server automatically populates it with the default filter values from the descriptor object.</description></item>
        /// <item><description><c>Title</c> and <c>Description</c> are persisted in the dashboard body and overwrite the fields with the same names in <c>Source.descriptor.metadata</c>. <c>CommitMessage</c> similarly overwrites <c>descriptor.commitMessage</c>. To modify metadata later, call <c>UpdateDashboard</c>.</description></item>
        /// <item><description><c>Name</c> must be unique within the current tenant. If <c>Name</c> is not provided, the server uses the generated <c>DashboardId</c> by default.</description></item>
        /// <item><description>Repeated calls using the same <c>SourceUploadId</c> are idempotent and return the same dashboard and initial version.</description></item>
        /// <item><description>Creation does not automatically publish the dashboard or execute queries. To publish the dashboard, first execute and automatically pin the required query results by calling <c>ExecuteDashboardQueries(AutoPin=true)</c> and polling <c>GetDashboardExecution</c> until <c>Status=SUCCEEDED</c> and <c>AutoPinStatus=PINNED</c>, and then call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardResponse
        /// </returns>
        public async Task<CreateDashboardResponse> CreateDashboardWithOptionsAsync(CreateDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommitMessage))
            {
                body["CommitMessage"] = request.CommitMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUploadId))
            {
                body["SourceUploadId"] = request.SourceUploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDashboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dashboard and saves the initial version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You must specify either <c>Source</c> or <c>SourceUploadId</c>, but not both. To use the upload method, first call <c>CreateDashboardSourceUpload</c> to obtain a ticket and upload the envelope JSON (<c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>), and then pass the <c>SourceUploadId</c>.</description></item>
        /// <item><description>If the uploaded envelope already contains <c>filterValues</c>, do not pass <c>FilterValues</c> again in the request. If <c>FilterValues</c> is omitted, the server automatically populates it with the default filter values from the descriptor object.</description></item>
        /// <item><description><c>Title</c> and <c>Description</c> are persisted in the dashboard body and overwrite the fields with the same names in <c>Source.descriptor.metadata</c>. <c>CommitMessage</c> similarly overwrites <c>descriptor.commitMessage</c>. To modify metadata later, call <c>UpdateDashboard</c>.</description></item>
        /// <item><description><c>Name</c> must be unique within the current tenant. If <c>Name</c> is not provided, the server uses the generated <c>DashboardId</c> by default.</description></item>
        /// <item><description>Repeated calls using the same <c>SourceUploadId</c> are idempotent and return the same dashboard and initial version.</description></item>
        /// <item><description>Creation does not automatically publish the dashboard or execute queries. To publish the dashboard, first execute and automatically pin the required query results by calling <c>ExecuteDashboardQueries(AutoPin=true)</c> and polling <c>GetDashboardExecution</c> until <c>Status=SUCCEEDED</c> and <c>AutoPinStatus=PINNED</c>, and then call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardResponse
        /// </returns>
        public CreateDashboardResponse CreateDashboard(CreateDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDashboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dashboard and saves the initial version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You must specify either <c>Source</c> or <c>SourceUploadId</c>, but not both. To use the upload method, first call <c>CreateDashboardSourceUpload</c> to obtain a ticket and upload the envelope JSON (<c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>), and then pass the <c>SourceUploadId</c>.</description></item>
        /// <item><description>If the uploaded envelope already contains <c>filterValues</c>, do not pass <c>FilterValues</c> again in the request. If <c>FilterValues</c> is omitted, the server automatically populates it with the default filter values from the descriptor object.</description></item>
        /// <item><description><c>Title</c> and <c>Description</c> are persisted in the dashboard body and overwrite the fields with the same names in <c>Source.descriptor.metadata</c>. <c>CommitMessage</c> similarly overwrites <c>descriptor.commitMessage</c>. To modify metadata later, call <c>UpdateDashboard</c>.</description></item>
        /// <item><description><c>Name</c> must be unique within the current tenant. If <c>Name</c> is not provided, the server uses the generated <c>DashboardId</c> by default.</description></item>
        /// <item><description>Repeated calls using the same <c>SourceUploadId</c> are idempotent and return the same dashboard and initial version.</description></item>
        /// <item><description>Creation does not automatically publish the dashboard or execute queries. To publish the dashboard, first execute and automatically pin the required query results by calling <c>ExecuteDashboardQueries(AutoPin=true)</c> and polling <c>GetDashboardExecution</c> until <c>Status=SUCCEEDED</c> and <c>AutoPinStatus=PINNED</c>, and then call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardResponse
        /// </returns>
        public async Task<CreateDashboardResponse> CreateDashboardAsync(CreateDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDashboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a temporary upload ticket for the dashboard authoring source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When the dashboard authoring source is large or needs to be uploaded through Object Storage Service (OSS) as an intermediary, call this operation first to obtain an upload ticket (valid for 15 minutes). Then, use an HTTP <c>POST</c> request with <c>multipart/form-data</c> to upload the envelope JSON file according to the returned FormFields and UploadUrl. Finally, pass the UploadId to the SourceUploadId parameter of CreateDashboard or UpdateDashboard.</description></item>
        /// <item><description>The uploaded file content must be a UTF-8 encoded JSON object envelope: <c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>. The actual byte length must strictly match the SizeBytes value passed in the request (1 byte to 2 MiB).</description></item>
        /// <item><description>UploadUrl, FormFields, and UploadId contain temporary authorization credentials and can only be used by the current caller within the validity period. Keep them secure, do not log them, and do not disclose them to third parties.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardSourceUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardSourceUploadResponse
        /// </returns>
        public CreateDashboardSourceUploadResponse CreateDashboardSourceUploadWithOptions(CreateDashboardSourceUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Endpoint))
            {
                body["Endpoint"] = request.Endpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SizeBytes))
            {
                body["SizeBytes"] = request.SizeBytes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDashboardSourceUpload",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDashboardSourceUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a temporary upload ticket for the dashboard authoring source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When the dashboard authoring source is large or needs to be uploaded through Object Storage Service (OSS) as an intermediary, call this operation first to obtain an upload ticket (valid for 15 minutes). Then, use an HTTP <c>POST</c> request with <c>multipart/form-data</c> to upload the envelope JSON file according to the returned FormFields and UploadUrl. Finally, pass the UploadId to the SourceUploadId parameter of CreateDashboard or UpdateDashboard.</description></item>
        /// <item><description>The uploaded file content must be a UTF-8 encoded JSON object envelope: <c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>. The actual byte length must strictly match the SizeBytes value passed in the request (1 byte to 2 MiB).</description></item>
        /// <item><description>UploadUrl, FormFields, and UploadId contain temporary authorization credentials and can only be used by the current caller within the validity period. Keep them secure, do not log them, and do not disclose them to third parties.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardSourceUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardSourceUploadResponse
        /// </returns>
        public async Task<CreateDashboardSourceUploadResponse> CreateDashboardSourceUploadWithOptionsAsync(CreateDashboardSourceUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Endpoint))
            {
                body["Endpoint"] = request.Endpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SizeBytes))
            {
                body["SizeBytes"] = request.SizeBytes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDashboardSourceUpload",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDashboardSourceUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a temporary upload ticket for the dashboard authoring source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When the dashboard authoring source is large or needs to be uploaded through Object Storage Service (OSS) as an intermediary, call this operation first to obtain an upload ticket (valid for 15 minutes). Then, use an HTTP <c>POST</c> request with <c>multipart/form-data</c> to upload the envelope JSON file according to the returned FormFields and UploadUrl. Finally, pass the UploadId to the SourceUploadId parameter of CreateDashboard or UpdateDashboard.</description></item>
        /// <item><description>The uploaded file content must be a UTF-8 encoded JSON object envelope: <c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>. The actual byte length must strictly match the SizeBytes value passed in the request (1 byte to 2 MiB).</description></item>
        /// <item><description>UploadUrl, FormFields, and UploadId contain temporary authorization credentials and can only be used by the current caller within the validity period. Keep them secure, do not log them, and do not disclose them to third parties.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardSourceUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardSourceUploadResponse
        /// </returns>
        public CreateDashboardSourceUploadResponse CreateDashboardSourceUpload(CreateDashboardSourceUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDashboardSourceUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a temporary upload ticket for the dashboard authoring source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When the dashboard authoring source is large or needs to be uploaded through Object Storage Service (OSS) as an intermediary, call this operation first to obtain an upload ticket (valid for 15 minutes). Then, use an HTTP <c>POST</c> request with <c>multipart/form-data</c> to upload the envelope JSON file according to the returned FormFields and UploadUrl. Finally, pass the UploadId to the SourceUploadId parameter of CreateDashboard or UpdateDashboard.</description></item>
        /// <item><description>The uploaded file content must be a UTF-8 encoded JSON object envelope: <c>{&quot;source&quot;: {...}, &quot;filterValues&quot;?: {...}}</c>. The actual byte length must strictly match the SizeBytes value passed in the request (1 byte to 2 MiB).</description></item>
        /// <item><description>UploadUrl, FormFields, and UploadId contain temporary authorization credentials and can only be used by the current caller within the validity period. Keep them secure, do not log them, and do not disclose them to third parties.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDashboardSourceUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDashboardSourceUploadResponse
        /// </returns>
        public async Task<CreateDashboardSourceUploadResponse> CreateDashboardSourceUploadAsync(CreateDashboardSourceUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDashboardSourceUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creation rules:<list type="bullet">
        /// <item><description><c>Name</c> must be unique within the current tenant and cannot be the same as an official skill.</description></item>
        /// <item><description><c>Description</c> and <c>Metadata</c> are required. <c>Metadata</c> must contain one and only one valid content source. Different sources cannot be mixed.</description></item>
        /// <item><description>After the skill is created, you can modify it by calling <c>UpdateSkill</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description><c>skillMd</c>: Directly enter the Markdown body. No YAML front matter is required. Use <c>Name</c> and <c>Description</c> for the name and description respectively.</description></item>
        /// <item><description><c>transitId</c>: Upload and confirm a ZIP file through Transit. The call sequence is as follows:<ol>
        /// <item><description>Call <c>CreateTransitUploadPolicy</c> and pass in <c>FileShowName</c> to obtain <c>TransitId</c>, <c>FilePath</c>, and <c>PolicyInfo</c>.</description></item>
        /// <item><description>Use <c>PolicyInfo</c> and <c>FilePath</c> to upload the ZIP file to Object Storage Service (OSS).</description></item>
        /// <item><description>Call <c>ConfirmTransitUpload</c> and pass in <c>TransitId</c>. Proceed with creation only if <c>Confirmed=true</c> is returned.</description></item>
        /// <item><description>Call <c>CreateSkill</c> and pass the confirmed <c>TransitId</c> in <c>Metadata.transitId</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><c>bundleUrl</c>: Pass in a public HTTPS ZIP direct link. The platform downloads and saves it as an artifact. The original URL is not saved or echoed.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSkillResponse
        /// </returns>
        public CreateSkillResponse CreateSkillWithOptions(CreateSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metadata))
            {
                body["Metadata"] = request.Metadata;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creation rules:<list type="bullet">
        /// <item><description><c>Name</c> must be unique within the current tenant and cannot be the same as an official skill.</description></item>
        /// <item><description><c>Description</c> and <c>Metadata</c> are required. <c>Metadata</c> must contain one and only one valid content source. Different sources cannot be mixed.</description></item>
        /// <item><description>After the skill is created, you can modify it by calling <c>UpdateSkill</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description><c>skillMd</c>: Directly enter the Markdown body. No YAML front matter is required. Use <c>Name</c> and <c>Description</c> for the name and description respectively.</description></item>
        /// <item><description><c>transitId</c>: Upload and confirm a ZIP file through Transit. The call sequence is as follows:<ol>
        /// <item><description>Call <c>CreateTransitUploadPolicy</c> and pass in <c>FileShowName</c> to obtain <c>TransitId</c>, <c>FilePath</c>, and <c>PolicyInfo</c>.</description></item>
        /// <item><description>Use <c>PolicyInfo</c> and <c>FilePath</c> to upload the ZIP file to Object Storage Service (OSS).</description></item>
        /// <item><description>Call <c>ConfirmTransitUpload</c> and pass in <c>TransitId</c>. Proceed with creation only if <c>Confirmed=true</c> is returned.</description></item>
        /// <item><description>Call <c>CreateSkill</c> and pass the confirmed <c>TransitId</c> in <c>Metadata.transitId</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><c>bundleUrl</c>: Pass in a public HTTPS ZIP direct link. The platform downloads and saves it as an artifact. The original URL is not saved or echoed.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSkillResponse
        /// </returns>
        public async Task<CreateSkillResponse> CreateSkillWithOptionsAsync(CreateSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metadata))
            {
                body["Metadata"] = request.Metadata;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creation rules:<list type="bullet">
        /// <item><description><c>Name</c> must be unique within the current tenant and cannot be the same as an official skill.</description></item>
        /// <item><description><c>Description</c> and <c>Metadata</c> are required. <c>Metadata</c> must contain one and only one valid content source. Different sources cannot be mixed.</description></item>
        /// <item><description>After the skill is created, you can modify it by calling <c>UpdateSkill</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description><c>skillMd</c>: Directly enter the Markdown body. No YAML front matter is required. Use <c>Name</c> and <c>Description</c> for the name and description respectively.</description></item>
        /// <item><description><c>transitId</c>: Upload and confirm a ZIP file through Transit. The call sequence is as follows:<ol>
        /// <item><description>Call <c>CreateTransitUploadPolicy</c> and pass in <c>FileShowName</c> to obtain <c>TransitId</c>, <c>FilePath</c>, and <c>PolicyInfo</c>.</description></item>
        /// <item><description>Use <c>PolicyInfo</c> and <c>FilePath</c> to upload the ZIP file to Object Storage Service (OSS).</description></item>
        /// <item><description>Call <c>ConfirmTransitUpload</c> and pass in <c>TransitId</c>. Proceed with creation only if <c>Confirmed=true</c> is returned.</description></item>
        /// <item><description>Call <c>CreateSkill</c> and pass the confirmed <c>TransitId</c> in <c>Metadata.transitId</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><c>bundleUrl</c>: Pass in a public HTTPS ZIP direct link. The platform downloads and saves it as an artifact. The original URL is not saved or echoed.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSkillResponse
        /// </returns>
        public CreateSkillResponse CreateSkill(CreateSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSkillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creation rules:<list type="bullet">
        /// <item><description><c>Name</c> must be unique within the current tenant and cannot be the same as an official skill.</description></item>
        /// <item><description><c>Description</c> and <c>Metadata</c> are required. <c>Metadata</c> must contain one and only one valid content source. Different sources cannot be mixed.</description></item>
        /// <item><description>After the skill is created, you can modify it by calling <c>UpdateSkill</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description><c>skillMd</c>: Directly enter the Markdown body. No YAML front matter is required. Use <c>Name</c> and <c>Description</c> for the name and description respectively.</description></item>
        /// <item><description><c>transitId</c>: Upload and confirm a ZIP file through Transit. The call sequence is as follows:<ol>
        /// <item><description>Call <c>CreateTransitUploadPolicy</c> and pass in <c>FileShowName</c> to obtain <c>TransitId</c>, <c>FilePath</c>, and <c>PolicyInfo</c>.</description></item>
        /// <item><description>Use <c>PolicyInfo</c> and <c>FilePath</c> to upload the ZIP file to Object Storage Service (OSS).</description></item>
        /// <item><description>Call <c>ConfirmTransitUpload</c> and pass in <c>TransitId</c>. Proceed with creation only if <c>Confirmed=true</c> is returned.</description></item>
        /// <item><description>Call <c>CreateSkill</c> and pass the confirmed <c>TransitId</c> in <c>Metadata.transitId</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description><c>bundleUrl</c>: Pass in a public HTTPS ZIP direct link. The platform downloads and saves it as an artifact. The original URL is not saved or echoed.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSkillResponse
        /// </returns>
        public async Task<CreateSkillResponse> CreateSkillAsync(CreateSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSkillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates credentials for direct file upload. Callers can use the returned upload policy to upload files directly to object storage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The Network parameter can be set to public or internal to generate a public network or same-region internal network upload address, respectively. The default value is public.</description></item>
        /// <item><description>The maximum size of a single file is 50 MiB.</description></item>
        /// <item><description>PolicyInfo contains short-term upload authorization information and is only used for the current file upload. Do not log, permanently store, or forward it to other users.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the upload policy and the transit record in milliseconds, not an absolute timestamp. The default and maximum values are both 604800000 (7 days), and the minimum value is 1000 (1 second). The validity period is rounded down to the nearest whole second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>You can call GetTransitMeta to read ExpireAt and obtain the expiration time of the transit record. Confirming the upload and querying the record do not extend its validity period.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTransitUploadPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTransitUploadPolicyResponse
        /// </returns>
        public CreateTransitUploadPolicyResponse CreateTransitUploadPolicyWithOptions(CreateTransitUploadPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireMs))
            {
                body["ExpireMs"] = request.ExpireMs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileShowName))
            {
                body["FileShowName"] = request.FileShowName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                body["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PathPrefix))
            {
                body["PathPrefix"] = request.PathPrefix;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTransitUploadPolicy",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTransitUploadPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates credentials for direct file upload. Callers can use the returned upload policy to upload files directly to object storage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The Network parameter can be set to public or internal to generate a public network or same-region internal network upload address, respectively. The default value is public.</description></item>
        /// <item><description>The maximum size of a single file is 50 MiB.</description></item>
        /// <item><description>PolicyInfo contains short-term upload authorization information and is only used for the current file upload. Do not log, permanently store, or forward it to other users.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the upload policy and the transit record in milliseconds, not an absolute timestamp. The default and maximum values are both 604800000 (7 days), and the minimum value is 1000 (1 second). The validity period is rounded down to the nearest whole second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>You can call GetTransitMeta to read ExpireAt and obtain the expiration time of the transit record. Confirming the upload and querying the record do not extend its validity period.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTransitUploadPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTransitUploadPolicyResponse
        /// </returns>
        public async Task<CreateTransitUploadPolicyResponse> CreateTransitUploadPolicyWithOptionsAsync(CreateTransitUploadPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireMs))
            {
                body["ExpireMs"] = request.ExpireMs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileShowName))
            {
                body["FileShowName"] = request.FileShowName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                body["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PathPrefix))
            {
                body["PathPrefix"] = request.PathPrefix;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTransitUploadPolicy",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTransitUploadPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates credentials for direct file upload. Callers can use the returned upload policy to upload files directly to object storage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The Network parameter can be set to public or internal to generate a public network or same-region internal network upload address, respectively. The default value is public.</description></item>
        /// <item><description>The maximum size of a single file is 50 MiB.</description></item>
        /// <item><description>PolicyInfo contains short-term upload authorization information and is only used for the current file upload. Do not log, permanently store, or forward it to other users.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the upload policy and the transit record in milliseconds, not an absolute timestamp. The default and maximum values are both 604800000 (7 days), and the minimum value is 1000 (1 second). The validity period is rounded down to the nearest whole second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>You can call GetTransitMeta to read ExpireAt and obtain the expiration time of the transit record. Confirming the upload and querying the record do not extend its validity period.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTransitUploadPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTransitUploadPolicyResponse
        /// </returns>
        public CreateTransitUploadPolicyResponse CreateTransitUploadPolicy(CreateTransitUploadPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateTransitUploadPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates credentials for direct file upload. Callers can use the returned upload policy to upload files directly to object storage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The Network parameter can be set to public or internal to generate a public network or same-region internal network upload address, respectively. The default value is public.</description></item>
        /// <item><description>The maximum size of a single file is 50 MiB.</description></item>
        /// <item><description>PolicyInfo contains short-term upload authorization information and is only used for the current file upload. Do not log, permanently store, or forward it to other users.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the upload policy and the transit record in milliseconds, not an absolute timestamp. The default and maximum values are both 604800000 (7 days), and the minimum value is 1000 (1 second). The validity period is rounded down to the nearest whole second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>You can call GetTransitMeta to read ExpireAt and obtain the expiration time of the transit record. Confirming the upload and querying the record do not extend its validity period.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTransitUploadPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTransitUploadPolicyResponse
        /// </returns>
        public async Task<CreateTransitUploadPolicyResponse> CreateTransitUploadPolicyAsync(CreateTransitUploadPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateTransitUploadPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creators can delete the agents they created.</description></item>
        /// <item><description>After deletion, the agent can no longer be queried, updated, or run.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentResponse
        /// </returns>
        public DeleteAgentResponse DeleteAgentWithOptions(DeleteAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creators can delete the agents they created.</description></item>
        /// <item><description>After deletion, the agent can no longer be queried, updated, or run.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentResponse
        /// </returns>
        public async Task<DeleteAgentResponse> DeleteAgentWithOptionsAsync(DeleteAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creators can delete the agents they created.</description></item>
        /// <item><description>After deletion, the agent can no longer be queried, updated, or run.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentResponse
        /// </returns>
        public DeleteAgentResponse DeleteAgent(DeleteAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteAgentWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Creators can delete the agents they created.</description></item>
        /// <item><description>After deletion, the agent can no longer be queried, updated, or run.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentResponse
        /// </returns>
        public async Task<DeleteAgentResponse> DeleteAgentAsync(DeleteAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteAgentWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an idle session that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A session cannot be directly deleted while it is being executed or waiting for interaction. You must first call <c>CancelAgentSession</c> and continue reading the original response stream, or resume reading through <c>LoadAgentSession</c>. Delete the session only after confirming that the target turn has ended.
        /// A successful deletion indicates that the session deletion operation is complete, but it does not mean that external operations that have already occurred are rolled back. Deleting a session does not delete the associated agent or assistant.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// DeleteAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSessionResponse
        /// </returns>
        public DeleteAgentSessionResponse DeleteAgentSessionWithOptions(DeleteAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            DeleteAgentSessionShrinkRequest request = new DeleteAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an idle session that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A session cannot be directly deleted while it is being executed or waiting for interaction. You must first call <c>CancelAgentSession</c> and continue reading the original response stream, or resume reading through <c>LoadAgentSession</c>. Delete the session only after confirming that the target turn has ended.
        /// A successful deletion indicates that the session deletion operation is complete, but it does not mean that external operations that have already occurred are rolled back. Deleting a session does not delete the associated agent or assistant.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// DeleteAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSessionResponse
        /// </returns>
        public async Task<DeleteAgentSessionResponse> DeleteAgentSessionWithOptionsAsync(DeleteAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            DeleteAgentSessionShrinkRequest request = new DeleteAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an idle session that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A session cannot be directly deleted while it is being executed or waiting for interaction. You must first call <c>CancelAgentSession</c> and continue reading the original response stream, or resume reading through <c>LoadAgentSession</c>. Delete the session only after confirming that the target turn has ended.
        /// A successful deletion indicates that the session deletion operation is complete, but it does not mean that external operations that have already occurred are rolled back. Deleting a session does not delete the associated agent or assistant.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSessionResponse
        /// </returns>
        public DeleteAgentSessionResponse DeleteAgentSession(DeleteAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an idle session that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A session cannot be directly deleted while it is being executed or waiting for interaction. You must first call <c>CancelAgentSession</c> and continue reading the original response stream, or resume reading through <c>LoadAgentSession</c>. Delete the session only after confirming that the target turn has ended.
        /// A successful deletion indicates that the session deletion operation is complete, but it does not mean that external operations that have already occurred are rolled back. Deleting a session does not delete the associated agent or assistant.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAgentSessionResponse
        /// </returns>
        public async Task<DeleteAgentSessionResponse> DeleteAgentSessionAsync(DeleteAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only the dashboard owner (<c>OWNER</c>) can delete the dashboard. Callers with <c>EDIT</c> or <c>READ</c> permissions, or without permissions, receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>After deletion, the dashboard and its versions can no longer be accessed or recovered through the API. The original URL name can be reused by subsequently created dashboards.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDashboardResponse
        /// </returns>
        public DeleteDashboardResponse DeleteDashboardWithOptions(DeleteDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDashboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only the dashboard owner (<c>OWNER</c>) can delete the dashboard. Callers with <c>EDIT</c> or <c>READ</c> permissions, or without permissions, receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>After deletion, the dashboard and its versions can no longer be accessed or recovered through the API. The original URL name can be reused by subsequently created dashboards.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDashboardResponse
        /// </returns>
        public async Task<DeleteDashboardResponse> DeleteDashboardWithOptionsAsync(DeleteDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDashboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only the dashboard owner (<c>OWNER</c>) can delete the dashboard. Callers with <c>EDIT</c> or <c>READ</c> permissions, or without permissions, receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>After deletion, the dashboard and its versions can no longer be accessed or recovered through the API. The original URL name can be reused by subsequently created dashboards.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDashboardResponse
        /// </returns>
        public DeleteDashboardResponse DeleteDashboard(DeleteDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteDashboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only the dashboard owner (<c>OWNER</c>) can delete the dashboard. Callers with <c>EDIT</c> or <c>READ</c> permissions, or without permissions, receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>After deletion, the dashboard and its versions can no longer be accessed or recovered through the API. The original URL name can be reused by subsequently created dashboards.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDashboardResponse
        /// </returns>
        public async Task<DeleteDashboardResponse> DeleteDashboardAsync(DeleteDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteDashboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Soft-deletes a skill that the current caller has permission to modify.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Deletion permissions:<list type="bullet">
        /// <item><description>You can delete only custom skills that you have permission to modify.</description></item>
        /// <item><description>You must be the creator of the skill or the root account of the tenant that has permission to manage the tenant-level skill. Official skills cannot be deleted.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Deletion results:<list type="bullet">
        /// <item><description>This operation performs a soft delete. After the skill is deleted, the <c>GetSkill</c> and <c>ListSkills</c> operations no longer return the skill, and you can create a new skill with the same name.</description></item>
        /// <item><description>Recovery is not supported. You cannot delete a skill multiple times or delete a non-existent skill.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSkillResponse
        /// </returns>
        public DeleteSkillResponse DeleteSkillWithOptions(DeleteSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Soft-deletes a skill that the current caller has permission to modify.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Deletion permissions:<list type="bullet">
        /// <item><description>You can delete only custom skills that you have permission to modify.</description></item>
        /// <item><description>You must be the creator of the skill or the root account of the tenant that has permission to manage the tenant-level skill. Official skills cannot be deleted.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Deletion results:<list type="bullet">
        /// <item><description>This operation performs a soft delete. After the skill is deleted, the <c>GetSkill</c> and <c>ListSkills</c> operations no longer return the skill, and you can create a new skill with the same name.</description></item>
        /// <item><description>Recovery is not supported. You cannot delete a skill multiple times or delete a non-existent skill.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSkillResponse
        /// </returns>
        public async Task<DeleteSkillResponse> DeleteSkillWithOptionsAsync(DeleteSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Soft-deletes a skill that the current caller has permission to modify.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Deletion permissions:<list type="bullet">
        /// <item><description>You can delete only custom skills that you have permission to modify.</description></item>
        /// <item><description>You must be the creator of the skill or the root account of the tenant that has permission to manage the tenant-level skill. Official skills cannot be deleted.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Deletion results:<list type="bullet">
        /// <item><description>This operation performs a soft delete. After the skill is deleted, the <c>GetSkill</c> and <c>ListSkills</c> operations no longer return the skill, and you can create a new skill with the same name.</description></item>
        /// <item><description>Recovery is not supported. You cannot delete a skill multiple times or delete a non-existent skill.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSkillResponse
        /// </returns>
        public DeleteSkillResponse DeleteSkill(DeleteSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSkillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Soft-deletes a skill that the current caller has permission to modify.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Deletion permissions:<list type="bullet">
        /// <item><description>You can delete only custom skills that you have permission to modify.</description></item>
        /// <item><description>You must be the creator of the skill or the root account of the tenant that has permission to manage the tenant-level skill. Official skills cannot be deleted.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Deletion results:<list type="bullet">
        /// <item><description>This operation performs a soft delete. After the skill is deleted, the <c>GetSkill</c> and <c>ListSkills</c> operations no longer return the skill, and you can create a new skill with the same name.</description></item>
        /// <item><description>Recovery is not supported. You cannot delete a skill multiple times or delete a non-existent skill.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSkillResponse
        /// </returns>
        public async Task<DeleteSkillResponse> DeleteSkillAsync(DeleteSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSkillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously triggers the execution of one or more queries for a specified version of a dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permissions:<list type="bullet">
        /// <item><description><c>OWNER</c> or <c>EDIT</c> can execute queries on any saved version and can set <c>AutoPin=true</c>.</description></item>
        /// <item><description><c>READ</c> can only trigger query execution on the <c>PublishedVersion</c> (for real-time queries or filter switching by readers). Setting <c>AutoPin=true</c> and not reusing author results is strictly prohibited. This role is subject to single-user concurrency and per-minute rate limits. Exceeding the limit returns <c>429 Throttling.Dashboard</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Write operations and <c>AutoPin</c> semantics (RAM authorization is required for write operations):<list type="bullet">
        /// <item><description><c>AutoPin=true</c> indicates that after all queries in the current batch succeed, the results are automatically and atomically pinned to the target version without incrementing the <c>Revision</c>, and the current <c>FilterValues</c> are confirmed as the default filter values for this version. If the target version is a published version, the data visible to readers is updated immediately. <c>AutoPin=true</c> is only allowed for the current latest version or a published version. Calls to other historical versions return <c>409 Conflict.VersionNotPinnable</c>.</description></item>
        /// <item><description>If <c>AutoPin=true</c> and <c>FilterValues</c> change, <c>QueryIds</c> must cover all queries affected by the changed filters. Otherwise, the submission phase returns <c>400 InvalidParameter</c>.</description></item>
        /// <item><description><c>ReuseSucceededResults=true</c> only reuses valid results that have been pinned in the current version and have identical inputs. It does not reuse executions that have not yet been pinned. If the previous <c>AutoPin=true</c> failed to complete pinning due to a lost background callback, resubmission may re-execute the queries.</description></item>
        /// <item><description>When <c>AutoPin=true</c> and all queries in the batch hit <c>REUSED</c>, the server synchronously completes pinning with a new batch and returns the original <c>ExecutionId</c>. Because the original execution belongs to the old batch, subsequent polling of <c>GetDashboardExecution</c> may observe <c>AutoPinStatus: &quot;SUPERSEDED&quot;</c>. In this case, call <c>GetDashboard</c> with <c>IncludeContent=true</c> to verify the version binding results.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>If <c>QueryIds</c> is omitted, all queries declared in the target version are executed. If <c>QueryIds</c> is provided, only the specified queries (1 to 50, no duplicates) are executed.</description></item>
        /// <item><description>This operation asynchronously returns an execution receipt (<c>ExecutionId</c>). Poll <c>GetDashboardExecution</c> (strictly read-only, including <c>AutoPinStatus</c>) until the status changes to <c>SUCCEEDED</c>, and then call <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ExecuteDashboardQueriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteDashboardQueriesResponse
        /// </returns>
        public ExecuteDashboardQueriesResponse ExecuteDashboardQueriesWithOptions(ExecuteDashboardQueriesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ExecuteDashboardQueriesShrinkRequest request = new ExecuteDashboardQueriesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QueryIds))
            {
                request.QueryIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QueryIds, "QueryIds", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoPin))
            {
                body["AutoPin"] = request.AutoPin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryIdsShrink))
            {
                body["QueryIds"] = request.QueryIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReuseSucceededResults))
            {
                body["ReuseSucceededResults"] = request.ReuseSucceededResults;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteDashboardQueries",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteDashboardQueriesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously triggers the execution of one or more queries for a specified version of a dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permissions:<list type="bullet">
        /// <item><description><c>OWNER</c> or <c>EDIT</c> can execute queries on any saved version and can set <c>AutoPin=true</c>.</description></item>
        /// <item><description><c>READ</c> can only trigger query execution on the <c>PublishedVersion</c> (for real-time queries or filter switching by readers). Setting <c>AutoPin=true</c> and not reusing author results is strictly prohibited. This role is subject to single-user concurrency and per-minute rate limits. Exceeding the limit returns <c>429 Throttling.Dashboard</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Write operations and <c>AutoPin</c> semantics (RAM authorization is required for write operations):<list type="bullet">
        /// <item><description><c>AutoPin=true</c> indicates that after all queries in the current batch succeed, the results are automatically and atomically pinned to the target version without incrementing the <c>Revision</c>, and the current <c>FilterValues</c> are confirmed as the default filter values for this version. If the target version is a published version, the data visible to readers is updated immediately. <c>AutoPin=true</c> is only allowed for the current latest version or a published version. Calls to other historical versions return <c>409 Conflict.VersionNotPinnable</c>.</description></item>
        /// <item><description>If <c>AutoPin=true</c> and <c>FilterValues</c> change, <c>QueryIds</c> must cover all queries affected by the changed filters. Otherwise, the submission phase returns <c>400 InvalidParameter</c>.</description></item>
        /// <item><description><c>ReuseSucceededResults=true</c> only reuses valid results that have been pinned in the current version and have identical inputs. It does not reuse executions that have not yet been pinned. If the previous <c>AutoPin=true</c> failed to complete pinning due to a lost background callback, resubmission may re-execute the queries.</description></item>
        /// <item><description>When <c>AutoPin=true</c> and all queries in the batch hit <c>REUSED</c>, the server synchronously completes pinning with a new batch and returns the original <c>ExecutionId</c>. Because the original execution belongs to the old batch, subsequent polling of <c>GetDashboardExecution</c> may observe <c>AutoPinStatus: &quot;SUPERSEDED&quot;</c>. In this case, call <c>GetDashboard</c> with <c>IncludeContent=true</c> to verify the version binding results.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>If <c>QueryIds</c> is omitted, all queries declared in the target version are executed. If <c>QueryIds</c> is provided, only the specified queries (1 to 50, no duplicates) are executed.</description></item>
        /// <item><description>This operation asynchronously returns an execution receipt (<c>ExecutionId</c>). Poll <c>GetDashboardExecution</c> (strictly read-only, including <c>AutoPinStatus</c>) until the status changes to <c>SUCCEEDED</c>, and then call <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ExecuteDashboardQueriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteDashboardQueriesResponse
        /// </returns>
        public async Task<ExecuteDashboardQueriesResponse> ExecuteDashboardQueriesWithOptionsAsync(ExecuteDashboardQueriesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ExecuteDashboardQueriesShrinkRequest request = new ExecuteDashboardQueriesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QueryIds))
            {
                request.QueryIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QueryIds, "QueryIds", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoPin))
            {
                body["AutoPin"] = request.AutoPin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryIdsShrink))
            {
                body["QueryIds"] = request.QueryIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReuseSucceededResults))
            {
                body["ReuseSucceededResults"] = request.ReuseSucceededResults;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteDashboardQueries",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteDashboardQueriesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously triggers the execution of one or more queries for a specified version of a dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permissions:<list type="bullet">
        /// <item><description><c>OWNER</c> or <c>EDIT</c> can execute queries on any saved version and can set <c>AutoPin=true</c>.</description></item>
        /// <item><description><c>READ</c> can only trigger query execution on the <c>PublishedVersion</c> (for real-time queries or filter switching by readers). Setting <c>AutoPin=true</c> and not reusing author results is strictly prohibited. This role is subject to single-user concurrency and per-minute rate limits. Exceeding the limit returns <c>429 Throttling.Dashboard</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Write operations and <c>AutoPin</c> semantics (RAM authorization is required for write operations):<list type="bullet">
        /// <item><description><c>AutoPin=true</c> indicates that after all queries in the current batch succeed, the results are automatically and atomically pinned to the target version without incrementing the <c>Revision</c>, and the current <c>FilterValues</c> are confirmed as the default filter values for this version. If the target version is a published version, the data visible to readers is updated immediately. <c>AutoPin=true</c> is only allowed for the current latest version or a published version. Calls to other historical versions return <c>409 Conflict.VersionNotPinnable</c>.</description></item>
        /// <item><description>If <c>AutoPin=true</c> and <c>FilterValues</c> change, <c>QueryIds</c> must cover all queries affected by the changed filters. Otherwise, the submission phase returns <c>400 InvalidParameter</c>.</description></item>
        /// <item><description><c>ReuseSucceededResults=true</c> only reuses valid results that have been pinned in the current version and have identical inputs. It does not reuse executions that have not yet been pinned. If the previous <c>AutoPin=true</c> failed to complete pinning due to a lost background callback, resubmission may re-execute the queries.</description></item>
        /// <item><description>When <c>AutoPin=true</c> and all queries in the batch hit <c>REUSED</c>, the server synchronously completes pinning with a new batch and returns the original <c>ExecutionId</c>. Because the original execution belongs to the old batch, subsequent polling of <c>GetDashboardExecution</c> may observe <c>AutoPinStatus: &quot;SUPERSEDED&quot;</c>. In this case, call <c>GetDashboard</c> with <c>IncludeContent=true</c> to verify the version binding results.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>If <c>QueryIds</c> is omitted, all queries declared in the target version are executed. If <c>QueryIds</c> is provided, only the specified queries (1 to 50, no duplicates) are executed.</description></item>
        /// <item><description>This operation asynchronously returns an execution receipt (<c>ExecutionId</c>). Poll <c>GetDashboardExecution</c> (strictly read-only, including <c>AutoPinStatus</c>) until the status changes to <c>SUCCEEDED</c>, and then call <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteDashboardQueriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteDashboardQueriesResponse
        /// </returns>
        public ExecuteDashboardQueriesResponse ExecuteDashboardQueries(ExecuteDashboardQueriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ExecuteDashboardQueriesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously triggers the execution of one or more queries for a specified version of a dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permissions:<list type="bullet">
        /// <item><description><c>OWNER</c> or <c>EDIT</c> can execute queries on any saved version and can set <c>AutoPin=true</c>.</description></item>
        /// <item><description><c>READ</c> can only trigger query execution on the <c>PublishedVersion</c> (for real-time queries or filter switching by readers). Setting <c>AutoPin=true</c> and not reusing author results is strictly prohibited. This role is subject to single-user concurrency and per-minute rate limits. Exceeding the limit returns <c>429 Throttling.Dashboard</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Write operations and <c>AutoPin</c> semantics (RAM authorization is required for write operations):<list type="bullet">
        /// <item><description><c>AutoPin=true</c> indicates that after all queries in the current batch succeed, the results are automatically and atomically pinned to the target version without incrementing the <c>Revision</c>, and the current <c>FilterValues</c> are confirmed as the default filter values for this version. If the target version is a published version, the data visible to readers is updated immediately. <c>AutoPin=true</c> is only allowed for the current latest version or a published version. Calls to other historical versions return <c>409 Conflict.VersionNotPinnable</c>.</description></item>
        /// <item><description>If <c>AutoPin=true</c> and <c>FilterValues</c> change, <c>QueryIds</c> must cover all queries affected by the changed filters. Otherwise, the submission phase returns <c>400 InvalidParameter</c>.</description></item>
        /// <item><description><c>ReuseSucceededResults=true</c> only reuses valid results that have been pinned in the current version and have identical inputs. It does not reuse executions that have not yet been pinned. If the previous <c>AutoPin=true</c> failed to complete pinning due to a lost background callback, resubmission may re-execute the queries.</description></item>
        /// <item><description>When <c>AutoPin=true</c> and all queries in the batch hit <c>REUSED</c>, the server synchronously completes pinning with a new batch and returns the original <c>ExecutionId</c>. Because the original execution belongs to the old batch, subsequent polling of <c>GetDashboardExecution</c> may observe <c>AutoPinStatus: &quot;SUPERSEDED&quot;</c>. In this case, call <c>GetDashboard</c> with <c>IncludeContent=true</c> to verify the version binding results.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>If <c>QueryIds</c> is omitted, all queries declared in the target version are executed. If <c>QueryIds</c> is provided, only the specified queries (1 to 50, no duplicates) are executed.</description></item>
        /// <item><description>This operation asynchronously returns an execution receipt (<c>ExecutionId</c>). Poll <c>GetDashboardExecution</c> (strictly read-only, including <c>AutoPinStatus</c>) until the status changes to <c>SUCCEEDED</c>, and then call <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteDashboardQueriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteDashboardQueriesResponse
        /// </returns>
        public async Task<ExecuteDashboardQueriesResponse> ExecuteDashboardQueriesAsync(ExecuteDashboardQueriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ExecuteDashboardQueriesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries agents visible to the current identity by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can retrieve agents created by yourself, agents visible within the current tenant, and official agents provided by the platform.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentResponse
        /// </returns>
        public GetAgentResponse GetAgentWithOptions(GetAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries agents visible to the current identity by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can retrieve agents created by yourself, agents visible within the current tenant, and official agents provided by the platform.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentResponse
        /// </returns>
        public async Task<GetAgentResponse> GetAgentWithOptionsAsync(GetAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries agents visible to the current identity by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can retrieve agents created by yourself, agents visible within the current tenant, and official agents provided by the platform.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentResponse
        /// </returns>
        public GetAgentResponse GetAgent(GetAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAgentWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries agents visible to the current identity by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can retrieve agents created by yourself, agents visible within the current tenant, and official agents provided by the platform.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentResponse
        /// </returns>
        public async Task<GetAgentResponse> GetAgentAsync(GetAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAgentWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries session details such as the title, associated agent, and core timestamps based on the session ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>For <c>Params.sessionId</c>, use the session ID returned by <c>CreateAgentSession</c> or <c>ListAgentSessions</c>. The business result is located in <c>JsonRpcResponse.result</c>, which is of type <c>any</c>. The fields within the object retain their actual casing.
        /// This operation provides a session summary and does not return the complete message history, pending interactions, or the final state of real-time turns. For history and disconnection recovery, use <c>LoadAgentSession</c>. For approvals and Q&amp;A, read from the streaming notifications of <c>PromptAgentSession</c> or <c>LoadAgentSession</c>.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionResponse
        /// </returns>
        public GetAgentSessionResponse GetAgentSessionWithOptions(GetAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetAgentSessionShrinkRequest request = new GetAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                query["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                query["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries session details such as the title, associated agent, and core timestamps based on the session ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>For <c>Params.sessionId</c>, use the session ID returned by <c>CreateAgentSession</c> or <c>ListAgentSessions</c>. The business result is located in <c>JsonRpcResponse.result</c>, which is of type <c>any</c>. The fields within the object retain their actual casing.
        /// This operation provides a session summary and does not return the complete message history, pending interactions, or the final state of real-time turns. For history and disconnection recovery, use <c>LoadAgentSession</c>. For approvals and Q&amp;A, read from the streaming notifications of <c>PromptAgentSession</c> or <c>LoadAgentSession</c>.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionResponse
        /// </returns>
        public async Task<GetAgentSessionResponse> GetAgentSessionWithOptionsAsync(GetAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetAgentSessionShrinkRequest request = new GetAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                query["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                query["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries session details such as the title, associated agent, and core timestamps based on the session ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>For <c>Params.sessionId</c>, use the session ID returned by <c>CreateAgentSession</c> or <c>ListAgentSessions</c>. The business result is located in <c>JsonRpcResponse.result</c>, which is of type <c>any</c>. The fields within the object retain their actual casing.
        /// This operation provides a session summary and does not return the complete message history, pending interactions, or the final state of real-time turns. For history and disconnection recovery, use <c>LoadAgentSession</c>. For approvals and Q&amp;A, read from the streaming notifications of <c>PromptAgentSession</c> or <c>LoadAgentSession</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionResponse
        /// </returns>
        public GetAgentSessionResponse GetAgentSession(GetAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries session details such as the title, associated agent, and core timestamps based on the session ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>For <c>Params.sessionId</c>, use the session ID returned by <c>CreateAgentSession</c> or <c>ListAgentSessions</c>. The business result is located in <c>JsonRpcResponse.result</c>, which is of type <c>any</c>. The fields within the object retain their actual casing.
        /// This operation provides a session summary and does not return the complete message history, pending interactions, or the final state of real-time turns. For history and disconnection recovery, use <c>LoadAgentSession</c>. For approvals and Q&amp;A, read from the streaming notifications of <c>PromptAgentSession</c> or <c>LoadAgentSession</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionResponse
        /// </returns>
        public async Task<GetAgentSessionResponse> GetAgentSessionAsync(GetAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model and thinking level configurations currently used by the session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Use the <c>sessionId</c> returned by CreateAgentSession to query the configurations. This operation does not send messages or replay session history.</description></item>
        /// <item><description>Read the current model from <c>JsonRpcResponse.result.modelId</c>. To modify it, call SetAgentSessionModel.</description></item>
        /// <item><description>The thinking level is an optional advanced configuration. The supported levels and current values are subject to the actual response of this operation, which may vary across different agents, models, and sessions.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetAgentSessionModelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionModelResponse
        /// </returns>
        public GetAgentSessionModelResponse GetAgentSessionModelWithOptions(GetAgentSessionModelRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetAgentSessionModelShrinkRequest request = new GetAgentSessionModelShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                query["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                query["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSessionModel",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSessionModelResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model and thinking level configurations currently used by the session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Use the <c>sessionId</c> returned by CreateAgentSession to query the configurations. This operation does not send messages or replay session history.</description></item>
        /// <item><description>Read the current model from <c>JsonRpcResponse.result.modelId</c>. To modify it, call SetAgentSessionModel.</description></item>
        /// <item><description>The thinking level is an optional advanced configuration. The supported levels and current values are subject to the actual response of this operation, which may vary across different agents, models, and sessions.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetAgentSessionModelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionModelResponse
        /// </returns>
        public async Task<GetAgentSessionModelResponse> GetAgentSessionModelWithOptionsAsync(GetAgentSessionModelRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetAgentSessionModelShrinkRequest request = new GetAgentSessionModelShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                query["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                query["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentSessionModel",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentSessionModelResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model and thinking level configurations currently used by the session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Use the <c>sessionId</c> returned by CreateAgentSession to query the configurations. This operation does not send messages or replay session history.</description></item>
        /// <item><description>Read the current model from <c>JsonRpcResponse.result.modelId</c>. To modify it, call SetAgentSessionModel.</description></item>
        /// <item><description>The thinking level is an optional advanced configuration. The supported levels and current values are subject to the actual response of this operation, which may vary across different agents, models, and sessions.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentSessionModelRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionModelResponse
        /// </returns>
        public GetAgentSessionModelResponse GetAgentSessionModel(GetAgentSessionModelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAgentSessionModelWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model and thinking level configurations currently used by the session.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Use the <c>sessionId</c> returned by CreateAgentSession to query the configurations. This operation does not send messages or replay session history.</description></item>
        /// <item><description>Read the current model from <c>JsonRpcResponse.result.modelId</c>. To modify it, call SetAgentSessionModel.</description></item>
        /// <item><description>The thinking level is an optional advanced configuration. The supported levels and current values are subject to the actual response of this operation, which may vary across different agents, models, and sessions.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAgentSessionModelRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentSessionModelResponse
        /// </returns>
        public async Task<GetAgentSessionModelResponse> GetAgentSessionModelAsync(GetAgentSessionModelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAgentSessionModelWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the metadata or unified version content of a single dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query by <c>DashboardId</c> or <c>Name</c>. Specify only one of these parameters. If <c>IncludeContent</c> is not specified or is set to <c>false</c>, only the lightweight <c>Dashboard</c> metadata is returned.</description></item>
        /// <item><description>When <c>IncludeContent</c> is set to <c>true</c>, the response parameters are filtered based on the caller\&quot;s permissions:<list type="bullet">
        /// <item><description>All authorized roles (<c>READ</c>, <c>EDIT</c>, and <c>OWNER</c>) return the server-compiled secure runtime <c>Content</c>, host configurations (<c>ViewMode</c>, <c>RefreshPolicy</c>, <c>RefreshIntervalSeconds</c>, <c>TimeZone</c>, <c>Filters</c>, <c>InsightSlots</c>, <c>HasUnpublishedChanges</c>, <c>PublishedVersion</c>, and <c>DataUpdateTime</c>), and the binding and pinned result references for each query.</description></item>
        /// <item><description>Only the <c>EDIT</c> and <c>OWNER</c> roles return edit-mode fields (<c>Source</c>, <c>FilterValues</c>, <c>CommitMessage</c>, <c>ChangeOrigin</c>, <c>RestoredFromVersion</c>, and <c>GmtCreate</c>, as well as <c>ConnectorId</c>, <c>Sql</c>, <c>Dialect</c>, and <c>ExecutionConfig</c> for each query). These fields are strictly excluded for the <c>READ</c> role, and <c>HasUnpublishedChanges</c> is always <c>false</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only read the <c>PublishedVersion</c>. A <c>403 Forbidden.Dashboard</c> error is uniformly returned for unpublished versions, unauthorized access, non-existent <c>Name</c> values, or when a non-published <c>DashboardVersion</c> is specified.</description></item>
        /// <item><description>Data reading loop: When <c>ViewMode</c> is <c>SNAPSHOT</c>, the system preferentially calls <c>GetDashboardExecutionResult</c> by <c>Queries[].PinnedExecutionId</c> to read pinned data in pages. When <c>ViewMode</c> is <c>LIVE</c>, the reader switches filters, or the pinned results have expired, the system calls <c>ExecuteDashboardQueries</c> for asynchronous execution, polls <c>GetDashboardExecution</c> until the status is <c>SUCCEEDED</c>, and then calls <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardResponse
        /// </returns>
        public GetDashboardResponse GetDashboardWithOptions(GetDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeContent))
            {
                body["IncludeContent"] = request.IncludeContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the metadata or unified version content of a single dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query by <c>DashboardId</c> or <c>Name</c>. Specify only one of these parameters. If <c>IncludeContent</c> is not specified or is set to <c>false</c>, only the lightweight <c>Dashboard</c> metadata is returned.</description></item>
        /// <item><description>When <c>IncludeContent</c> is set to <c>true</c>, the response parameters are filtered based on the caller\&quot;s permissions:<list type="bullet">
        /// <item><description>All authorized roles (<c>READ</c>, <c>EDIT</c>, and <c>OWNER</c>) return the server-compiled secure runtime <c>Content</c>, host configurations (<c>ViewMode</c>, <c>RefreshPolicy</c>, <c>RefreshIntervalSeconds</c>, <c>TimeZone</c>, <c>Filters</c>, <c>InsightSlots</c>, <c>HasUnpublishedChanges</c>, <c>PublishedVersion</c>, and <c>DataUpdateTime</c>), and the binding and pinned result references for each query.</description></item>
        /// <item><description>Only the <c>EDIT</c> and <c>OWNER</c> roles return edit-mode fields (<c>Source</c>, <c>FilterValues</c>, <c>CommitMessage</c>, <c>ChangeOrigin</c>, <c>RestoredFromVersion</c>, and <c>GmtCreate</c>, as well as <c>ConnectorId</c>, <c>Sql</c>, <c>Dialect</c>, and <c>ExecutionConfig</c> for each query). These fields are strictly excluded for the <c>READ</c> role, and <c>HasUnpublishedChanges</c> is always <c>false</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only read the <c>PublishedVersion</c>. A <c>403 Forbidden.Dashboard</c> error is uniformly returned for unpublished versions, unauthorized access, non-existent <c>Name</c> values, or when a non-published <c>DashboardVersion</c> is specified.</description></item>
        /// <item><description>Data reading loop: When <c>ViewMode</c> is <c>SNAPSHOT</c>, the system preferentially calls <c>GetDashboardExecutionResult</c> by <c>Queries[].PinnedExecutionId</c> to read pinned data in pages. When <c>ViewMode</c> is <c>LIVE</c>, the reader switches filters, or the pinned results have expired, the system calls <c>ExecuteDashboardQueries</c> for asynchronous execution, polls <c>GetDashboardExecution</c> until the status is <c>SUCCEEDED</c>, and then calls <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardResponse
        /// </returns>
        public async Task<GetDashboardResponse> GetDashboardWithOptionsAsync(GetDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeContent))
            {
                body["IncludeContent"] = request.IncludeContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the metadata or unified version content of a single dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query by <c>DashboardId</c> or <c>Name</c>. Specify only one of these parameters. If <c>IncludeContent</c> is not specified or is set to <c>false</c>, only the lightweight <c>Dashboard</c> metadata is returned.</description></item>
        /// <item><description>When <c>IncludeContent</c> is set to <c>true</c>, the response parameters are filtered based on the caller\&quot;s permissions:<list type="bullet">
        /// <item><description>All authorized roles (<c>READ</c>, <c>EDIT</c>, and <c>OWNER</c>) return the server-compiled secure runtime <c>Content</c>, host configurations (<c>ViewMode</c>, <c>RefreshPolicy</c>, <c>RefreshIntervalSeconds</c>, <c>TimeZone</c>, <c>Filters</c>, <c>InsightSlots</c>, <c>HasUnpublishedChanges</c>, <c>PublishedVersion</c>, and <c>DataUpdateTime</c>), and the binding and pinned result references for each query.</description></item>
        /// <item><description>Only the <c>EDIT</c> and <c>OWNER</c> roles return edit-mode fields (<c>Source</c>, <c>FilterValues</c>, <c>CommitMessage</c>, <c>ChangeOrigin</c>, <c>RestoredFromVersion</c>, and <c>GmtCreate</c>, as well as <c>ConnectorId</c>, <c>Sql</c>, <c>Dialect</c>, and <c>ExecutionConfig</c> for each query). These fields are strictly excluded for the <c>READ</c> role, and <c>HasUnpublishedChanges</c> is always <c>false</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only read the <c>PublishedVersion</c>. A <c>403 Forbidden.Dashboard</c> error is uniformly returned for unpublished versions, unauthorized access, non-existent <c>Name</c> values, or when a non-published <c>DashboardVersion</c> is specified.</description></item>
        /// <item><description>Data reading loop: When <c>ViewMode</c> is <c>SNAPSHOT</c>, the system preferentially calls <c>GetDashboardExecutionResult</c> by <c>Queries[].PinnedExecutionId</c> to read pinned data in pages. When <c>ViewMode</c> is <c>LIVE</c>, the reader switches filters, or the pinned results have expired, the system calls <c>ExecuteDashboardQueries</c> for asynchronous execution, polls <c>GetDashboardExecution</c> until the status is <c>SUCCEEDED</c>, and then calls <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardResponse
        /// </returns>
        public GetDashboardResponse GetDashboard(GetDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetDashboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the metadata or unified version content of a single dashboard.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query by <c>DashboardId</c> or <c>Name</c>. Specify only one of these parameters. If <c>IncludeContent</c> is not specified or is set to <c>false</c>, only the lightweight <c>Dashboard</c> metadata is returned.</description></item>
        /// <item><description>When <c>IncludeContent</c> is set to <c>true</c>, the response parameters are filtered based on the caller\&quot;s permissions:<list type="bullet">
        /// <item><description>All authorized roles (<c>READ</c>, <c>EDIT</c>, and <c>OWNER</c>) return the server-compiled secure runtime <c>Content</c>, host configurations (<c>ViewMode</c>, <c>RefreshPolicy</c>, <c>RefreshIntervalSeconds</c>, <c>TimeZone</c>, <c>Filters</c>, <c>InsightSlots</c>, <c>HasUnpublishedChanges</c>, <c>PublishedVersion</c>, and <c>DataUpdateTime</c>), and the binding and pinned result references for each query.</description></item>
        /// <item><description>Only the <c>EDIT</c> and <c>OWNER</c> roles return edit-mode fields (<c>Source</c>, <c>FilterValues</c>, <c>CommitMessage</c>, <c>ChangeOrigin</c>, <c>RestoredFromVersion</c>, and <c>GmtCreate</c>, as well as <c>ConnectorId</c>, <c>Sql</c>, <c>Dialect</c>, and <c>ExecutionConfig</c> for each query). These fields are strictly excluded for the <c>READ</c> role, and <c>HasUnpublishedChanges</c> is always <c>false</c>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Callers with only <c>READ</c> permissions can only read the <c>PublishedVersion</c>. A <c>403 Forbidden.Dashboard</c> error is uniformly returned for unpublished versions, unauthorized access, non-existent <c>Name</c> values, or when a non-published <c>DashboardVersion</c> is specified.</description></item>
        /// <item><description>Data reading loop: When <c>ViewMode</c> is <c>SNAPSHOT</c>, the system preferentially calls <c>GetDashboardExecutionResult</c> by <c>Queries[].PinnedExecutionId</c> to read pinned data in pages. When <c>ViewMode</c> is <c>LIVE</c>, the reader switches filters, or the pinned results have expired, the system calls <c>ExecuteDashboardQueries</c> for asynchronous execution, polls <c>GetDashboardExecution</c> until the status is <c>SUCCEEDED</c>, and then calls <c>GetDashboardExecutionResult</c> to read the data.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardResponse
        /// </returns>
        public async Task<GetDashboardResponse> GetDashboardAsync(GetDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetDashboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the latest status and diagnostic information of a single dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This is a strictly read-only API operation that does not trigger any write or retroactive pinning operations.</description></item>
        /// <item><description>Users with <c>OWNER</c> or <c>EDIT</c> permissions can query the query executions under the dashboard. Users with <c>READ</c> permissions can only query the execution records initiated by themselves in the current <c>PublishedVersion</c>.</description></item>
        /// <item><description><c>Status</c> state machine:<list type="bullet">
        /// <item><description>Non-terminal states: <c>QUEUED</c> (queued) and <c>RUNNING</c> (executing or writing results). The caller can continue polling.</description></item>
        /// <item><description>Terminal states: <c>SUCCEEDED</c> (execution succeeded, and you can call <c>GetDashboardExecutionResult</c> to read the results), <c>FAILED</c> (execution failed, see <c>Error</c> for details), <c>CANCELLED</c> (cancelled), and <c>EXPIRED</c> (the execution deadline <c>DeadlineAt</c> is exceeded, and you must call <c>ExecuteDashboardQueries</c> again).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>When the execution is initiated by <c>ExecuteDashboardQueries(AutoPin=true)</c>, <c>AutoPinStatus</c> is additionally returned: <c>PENDING</c> (waiting for the entire batch to complete pinning), <c>PINNED</c> (the current batch is pinned), <c>SUPERSEDED</c> (overwritten by a newer batch), and <c>FAILED</c> (failures or timeouts exist in the batch, or pinning validation fails).</description></item>
        /// <item><description>The <c>Error</c> object is returned only in non-success terminal states or when a failure occurs. You can use <c>Error.Retryable</c> to determine whether a retry is recommended.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResponse
        /// </returns>
        public GetDashboardExecutionResponse GetDashboardExecutionWithOptions(GetDashboardExecutionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboardExecution",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardExecutionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the latest status and diagnostic information of a single dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This is a strictly read-only API operation that does not trigger any write or retroactive pinning operations.</description></item>
        /// <item><description>Users with <c>OWNER</c> or <c>EDIT</c> permissions can query the query executions under the dashboard. Users with <c>READ</c> permissions can only query the execution records initiated by themselves in the current <c>PublishedVersion</c>.</description></item>
        /// <item><description><c>Status</c> state machine:<list type="bullet">
        /// <item><description>Non-terminal states: <c>QUEUED</c> (queued) and <c>RUNNING</c> (executing or writing results). The caller can continue polling.</description></item>
        /// <item><description>Terminal states: <c>SUCCEEDED</c> (execution succeeded, and you can call <c>GetDashboardExecutionResult</c> to read the results), <c>FAILED</c> (execution failed, see <c>Error</c> for details), <c>CANCELLED</c> (cancelled), and <c>EXPIRED</c> (the execution deadline <c>DeadlineAt</c> is exceeded, and you must call <c>ExecuteDashboardQueries</c> again).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>When the execution is initiated by <c>ExecuteDashboardQueries(AutoPin=true)</c>, <c>AutoPinStatus</c> is additionally returned: <c>PENDING</c> (waiting for the entire batch to complete pinning), <c>PINNED</c> (the current batch is pinned), <c>SUPERSEDED</c> (overwritten by a newer batch), and <c>FAILED</c> (failures or timeouts exist in the batch, or pinning validation fails).</description></item>
        /// <item><description>The <c>Error</c> object is returned only in non-success terminal states or when a failure occurs. You can use <c>Error.Retryable</c> to determine whether a retry is recommended.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResponse
        /// </returns>
        public async Task<GetDashboardExecutionResponse> GetDashboardExecutionWithOptionsAsync(GetDashboardExecutionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboardExecution",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardExecutionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the latest status and diagnostic information of a single dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This is a strictly read-only API operation that does not trigger any write or retroactive pinning operations.</description></item>
        /// <item><description>Users with <c>OWNER</c> or <c>EDIT</c> permissions can query the query executions under the dashboard. Users with <c>READ</c> permissions can only query the execution records initiated by themselves in the current <c>PublishedVersion</c>.</description></item>
        /// <item><description><c>Status</c> state machine:<list type="bullet">
        /// <item><description>Non-terminal states: <c>QUEUED</c> (queued) and <c>RUNNING</c> (executing or writing results). The caller can continue polling.</description></item>
        /// <item><description>Terminal states: <c>SUCCEEDED</c> (execution succeeded, and you can call <c>GetDashboardExecutionResult</c> to read the results), <c>FAILED</c> (execution failed, see <c>Error</c> for details), <c>CANCELLED</c> (cancelled), and <c>EXPIRED</c> (the execution deadline <c>DeadlineAt</c> is exceeded, and you must call <c>ExecuteDashboardQueries</c> again).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>When the execution is initiated by <c>ExecuteDashboardQueries(AutoPin=true)</c>, <c>AutoPinStatus</c> is additionally returned: <c>PENDING</c> (waiting for the entire batch to complete pinning), <c>PINNED</c> (the current batch is pinned), <c>SUPERSEDED</c> (overwritten by a newer batch), and <c>FAILED</c> (failures or timeouts exist in the batch, or pinning validation fails).</description></item>
        /// <item><description>The <c>Error</c> object is returned only in non-success terminal states or when a failure occurs. You can use <c>Error.Retryable</c> to determine whether a retry is recommended.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResponse
        /// </returns>
        public GetDashboardExecutionResponse GetDashboardExecution(GetDashboardExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetDashboardExecutionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the latest status and diagnostic information of a single dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This is a strictly read-only API operation that does not trigger any write or retroactive pinning operations.</description></item>
        /// <item><description>Users with <c>OWNER</c> or <c>EDIT</c> permissions can query the query executions under the dashboard. Users with <c>READ</c> permissions can only query the execution records initiated by themselves in the current <c>PublishedVersion</c>.</description></item>
        /// <item><description><c>Status</c> state machine:<list type="bullet">
        /// <item><description>Non-terminal states: <c>QUEUED</c> (queued) and <c>RUNNING</c> (executing or writing results). The caller can continue polling.</description></item>
        /// <item><description>Terminal states: <c>SUCCEEDED</c> (execution succeeded, and you can call <c>GetDashboardExecutionResult</c> to read the results), <c>FAILED</c> (execution failed, see <c>Error</c> for details), <c>CANCELLED</c> (cancelled), and <c>EXPIRED</c> (the execution deadline <c>DeadlineAt</c> is exceeded, and you must call <c>ExecuteDashboardQueries</c> again).</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>When the execution is initiated by <c>ExecuteDashboardQueries(AutoPin=true)</c>, <c>AutoPinStatus</c> is additionally returned: <c>PENDING</c> (waiting for the entire batch to complete pinning), <c>PINNED</c> (the current batch is pinned), <c>SUPERSEDED</c> (overwritten by a newer batch), and <c>FAILED</c> (failures or timeouts exist in the batch, or pinning validation fails).</description></item>
        /// <item><description>The <c>Error</c> object is returned only in non-success terminal states or when a failure occurs. You can use <c>Error.Retryable</c> to determine whether a retry is recommended.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResponse
        /// </returns>
        public async Task<GetDashboardExecutionResponse> GetDashboardExecutionAsync(GetDashboardExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetDashboardExecutionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves paginated tabular result data for a dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with only <c>READ</c> permissions can read the execution results pinned to the current published version (<c>PinnedExecutionId</c>), as well as the real-time or filter-switching query results they initiated in the current published version. Querying other execution IDs returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can read published results and successful trial run results that are not yet pinned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Only execution results with a status of <c>SUCCEEDED</c> are readable. If the execution is not finished, <c>409 Execution.NotFinished</c> is returned. If the result has expired, <c>409 Execution.ResultExpired</c> is returned.</description></item>
        /// <item><description><c>Rows</c> is a JSON string representing a two-dimensional array. The elements in each row correspond one-to-one with the column order in <c>Columns</c>. Cell types can be string, number, boolean, or <c>null</c>. <c>DECIMAL</c> values are uniformly output as strings, and <c>DATETIME</c> values are uniformly output in ISO 8601 UTC format.</description></item>
        /// <item><description>Use <c>NextToken</c> (an opaque pagination token returned by the server) and <c>MaxResults</c> (1 to 500 rows per page, default 100) for pagination. Do not pass <c>NextToken</c> for the first page query. When there are no more rows, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResultResponse
        /// </returns>
        public GetDashboardExecutionResultResponse GetDashboardExecutionResultWithOptions(GetDashboardExecutionResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboardExecutionResult",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardExecutionResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves paginated tabular result data for a dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with only <c>READ</c> permissions can read the execution results pinned to the current published version (<c>PinnedExecutionId</c>), as well as the real-time or filter-switching query results they initiated in the current published version. Querying other execution IDs returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can read published results and successful trial run results that are not yet pinned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Only execution results with a status of <c>SUCCEEDED</c> are readable. If the execution is not finished, <c>409 Execution.NotFinished</c> is returned. If the result has expired, <c>409 Execution.ResultExpired</c> is returned.</description></item>
        /// <item><description><c>Rows</c> is a JSON string representing a two-dimensional array. The elements in each row correspond one-to-one with the column order in <c>Columns</c>. Cell types can be string, number, boolean, or <c>null</c>. <c>DECIMAL</c> values are uniformly output as strings, and <c>DATETIME</c> values are uniformly output in ISO 8601 UTC format.</description></item>
        /// <item><description>Use <c>NextToken</c> (an opaque pagination token returned by the server) and <c>MaxResults</c> (1 to 500 rows per page, default 100) for pagination. Do not pass <c>NextToken</c> for the first page query. When there are no more rows, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResultResponse
        /// </returns>
        public async Task<GetDashboardExecutionResultResponse> GetDashboardExecutionResultWithOptionsAsync(GetDashboardExecutionResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionId))
            {
                body["ExecutionId"] = request.ExecutionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDashboardExecutionResult",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDashboardExecutionResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves paginated tabular result data for a dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with only <c>READ</c> permissions can read the execution results pinned to the current published version (<c>PinnedExecutionId</c>), as well as the real-time or filter-switching query results they initiated in the current published version. Querying other execution IDs returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can read published results and successful trial run results that are not yet pinned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Only execution results with a status of <c>SUCCEEDED</c> are readable. If the execution is not finished, <c>409 Execution.NotFinished</c> is returned. If the result has expired, <c>409 Execution.ResultExpired</c> is returned.</description></item>
        /// <item><description><c>Rows</c> is a JSON string representing a two-dimensional array. The elements in each row correspond one-to-one with the column order in <c>Columns</c>. Cell types can be string, number, boolean, or <c>null</c>. <c>DECIMAL</c> values are uniformly output as strings, and <c>DATETIME</c> values are uniformly output in ISO 8601 UTC format.</description></item>
        /// <item><description>Use <c>NextToken</c> (an opaque pagination token returned by the server) and <c>MaxResults</c> (1 to 500 rows per page, default 100) for pagination. Do not pass <c>NextToken</c> for the first page query. When there are no more rows, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResultResponse
        /// </returns>
        public GetDashboardExecutionResultResponse GetDashboardExecutionResult(GetDashboardExecutionResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetDashboardExecutionResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves paginated tabular result data for a dashboard query execution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Permission rules:<list type="bullet">
        /// <item><description>Callers with only <c>READ</c> permissions can read the execution results pinned to the current published version (<c>PinnedExecutionId</c>), as well as the real-time or filter-switching query results they initiated in the current published version. Querying other execution IDs returns <c>404 Execution.NotFound</c>.</description></item>
        /// <item><description>Callers with <c>OWNER</c> or <c>EDIT</c> permissions can read published results and successful trial run results that are not yet pinned.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Only execution results with a status of <c>SUCCEEDED</c> are readable. If the execution is not finished, <c>409 Execution.NotFinished</c> is returned. If the result has expired, <c>409 Execution.ResultExpired</c> is returned.</description></item>
        /// <item><description><c>Rows</c> is a JSON string representing a two-dimensional array. The elements in each row correspond one-to-one with the column order in <c>Columns</c>. Cell types can be string, number, boolean, or <c>null</c>. <c>DECIMAL</c> values are uniformly output as strings, and <c>DATETIME</c> values are uniformly output in ISO 8601 UTC format.</description></item>
        /// <item><description>Use <c>NextToken</c> (an opaque pagination token returned by the server) and <c>MaxResults</c> (1 to 500 rows per page, default 100) for pagination. Do not pass <c>NextToken</c> for the first page query. When there are no more rows, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDashboardExecutionResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDashboardExecutionResultResponse
        /// </returns>
        public async Task<GetDashboardExecutionResultResponse> GetDashboardExecutionResultAsync(GetDashboardExecutionResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetDashboardExecutionResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the skills visible to the current caller by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query target:<list type="bullet">
        /// <item><description>Queries by <c>Name</c>. Querying by <c>SkillId</c> is not supported.</description></item>
        /// <item><description>Preferentially returns the skill with the same name that is visible to the caller in the current tenant. If no visible record is found, queries the official skill with the same name.</description></item>
        /// <item><description>Returns the current skill if <c>SkillVersion</c> is omitted. This parameter is omitted by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Download URL:<list type="bullet">
        /// <item><description><c>Network</c> supports <c>public</c> and <c>internal</c>. If omitted, no download URL is generated.</description></item>
        /// <item><description>If the skill has an accessible artifact, returns a temporary <c>DownloadUrl</c> and the corresponding <c>DownloadUrlNetwork</c>.</description></item>
        /// <item><description>If the artifact does not exist, is inaccessible, or the URL generation fails, the skill query can still succeed, but the download URL-related fields may not be returned.</description></item>
        /// <item><description>The original <c>bundleUrl</c> used during creation is not saved and is not returned by this operation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSkillResponse
        /// </returns>
        public GetSkillResponse GetSkillWithOptions(GetSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkillVersion))
            {
                query["SkillVersion"] = request.SkillVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the skills visible to the current caller by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query target:<list type="bullet">
        /// <item><description>Queries by <c>Name</c>. Querying by <c>SkillId</c> is not supported.</description></item>
        /// <item><description>Preferentially returns the skill with the same name that is visible to the caller in the current tenant. If no visible record is found, queries the official skill with the same name.</description></item>
        /// <item><description>Returns the current skill if <c>SkillVersion</c> is omitted. This parameter is omitted by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Download URL:<list type="bullet">
        /// <item><description><c>Network</c> supports <c>public</c> and <c>internal</c>. If omitted, no download URL is generated.</description></item>
        /// <item><description>If the skill has an accessible artifact, returns a temporary <c>DownloadUrl</c> and the corresponding <c>DownloadUrlNetwork</c>.</description></item>
        /// <item><description>If the artifact does not exist, is inaccessible, or the URL generation fails, the skill query can still succeed, but the download URL-related fields may not be returned.</description></item>
        /// <item><description>The original <c>bundleUrl</c> used during creation is not saved and is not returned by this operation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSkillResponse
        /// </returns>
        public async Task<GetSkillResponse> GetSkillWithOptionsAsync(GetSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkillVersion))
            {
                query["SkillVersion"] = request.SkillVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the skills visible to the current caller by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query target:<list type="bullet">
        /// <item><description>Queries by <c>Name</c>. Querying by <c>SkillId</c> is not supported.</description></item>
        /// <item><description>Preferentially returns the skill with the same name that is visible to the caller in the current tenant. If no visible record is found, queries the official skill with the same name.</description></item>
        /// <item><description>Returns the current skill if <c>SkillVersion</c> is omitted. This parameter is omitted by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Download URL:<list type="bullet">
        /// <item><description><c>Network</c> supports <c>public</c> and <c>internal</c>. If omitted, no download URL is generated.</description></item>
        /// <item><description>If the skill has an accessible artifact, returns a temporary <c>DownloadUrl</c> and the corresponding <c>DownloadUrlNetwork</c>.</description></item>
        /// <item><description>If the artifact does not exist, is inaccessible, or the URL generation fails, the skill query can still succeed, but the download URL-related fields may not be returned.</description></item>
        /// <item><description>The original <c>bundleUrl</c> used during creation is not saved and is not returned by this operation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSkillResponse
        /// </returns>
        public GetSkillResponse GetSkill(GetSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSkillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the skills visible to the current caller by name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query target:<list type="bullet">
        /// <item><description>Queries by <c>Name</c>. Querying by <c>SkillId</c> is not supported.</description></item>
        /// <item><description>Preferentially returns the skill with the same name that is visible to the caller in the current tenant. If no visible record is found, queries the official skill with the same name.</description></item>
        /// <item><description>Returns the current skill if <c>SkillVersion</c> is omitted. This parameter is omitted by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Download URL:<list type="bullet">
        /// <item><description><c>Network</c> supports <c>public</c> and <c>internal</c>. If omitted, no download URL is generated.</description></item>
        /// <item><description>If the skill has an accessible artifact, returns a temporary <c>DownloadUrl</c> and the corresponding <c>DownloadUrlNetwork</c>.</description></item>
        /// <item><description>If the artifact does not exist, is inaccessible, or the URL generation fails, the skill query can still succeed, but the download URL-related fields may not be returned.</description></item>
        /// <item><description>The original <c>bundleUrl</c> used during creation is not saved and is not returned by this operation.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSkillResponse
        /// </returns>
        public async Task<GetSkillResponse> GetSkillAsync(GetSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSkillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metadata of a transit file, such as the upload status, file size, and expiration time, and retrieves a temporary download URL on demand.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Specify at least one of TransitId and FilePath. If both are provided, TransitId takes precedence.</description></item>
        /// <item><description>Use the TransitId returned by CreateTransitUploadPolicy. TransitId is a temporary capability identifier in the file upload process. Do not forward it to unrelated users.</description></item>
        /// <item><description>FilePath is the opaque object path returned by CreateTransitUploadPolicy. Callers must use it as is. Do not parse, modify, or concatenate it.</description></item>
        /// <item><description>When you query by FilePath, an error is returned if the record does not exist or is inaccessible to the current caller.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the download URL in milliseconds. The default value is 900000, which indicates 15 minutes. The validity period is rounded down to the nearest second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>ExpireAt is the expiration time of the transit record, not the expiration time of the download URL. Querying, generating a download URL, and confirming the upload do not extend the validity period of the record.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTransitMetaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTransitMetaResponse
        /// </returns>
        public GetTransitMetaResponse GetTransitMetaWithOptions(GetTransitMetaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireMs))
            {
                query["ExpireMs"] = request.ExpireMs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilePath))
            {
                query["FilePath"] = request.FilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransitId))
            {
                query["TransitId"] = request.TransitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTransitMeta",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTransitMetaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metadata of a transit file, such as the upload status, file size, and expiration time, and retrieves a temporary download URL on demand.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Specify at least one of TransitId and FilePath. If both are provided, TransitId takes precedence.</description></item>
        /// <item><description>Use the TransitId returned by CreateTransitUploadPolicy. TransitId is a temporary capability identifier in the file upload process. Do not forward it to unrelated users.</description></item>
        /// <item><description>FilePath is the opaque object path returned by CreateTransitUploadPolicy. Callers must use it as is. Do not parse, modify, or concatenate it.</description></item>
        /// <item><description>When you query by FilePath, an error is returned if the record does not exist or is inaccessible to the current caller.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the download URL in milliseconds. The default value is 900000, which indicates 15 minutes. The validity period is rounded down to the nearest second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>ExpireAt is the expiration time of the transit record, not the expiration time of the download URL. Querying, generating a download URL, and confirming the upload do not extend the validity period of the record.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTransitMetaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTransitMetaResponse
        /// </returns>
        public async Task<GetTransitMetaResponse> GetTransitMetaWithOptionsAsync(GetTransitMetaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireMs))
            {
                query["ExpireMs"] = request.ExpireMs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilePath))
            {
                query["FilePath"] = request.FilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransitId))
            {
                query["TransitId"] = request.TransitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTransitMeta",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTransitMetaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metadata of a transit file, such as the upload status, file size, and expiration time, and retrieves a temporary download URL on demand.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Specify at least one of TransitId and FilePath. If both are provided, TransitId takes precedence.</description></item>
        /// <item><description>Use the TransitId returned by CreateTransitUploadPolicy. TransitId is a temporary capability identifier in the file upload process. Do not forward it to unrelated users.</description></item>
        /// <item><description>FilePath is the opaque object path returned by CreateTransitUploadPolicy. Callers must use it as is. Do not parse, modify, or concatenate it.</description></item>
        /// <item><description>When you query by FilePath, an error is returned if the record does not exist or is inaccessible to the current caller.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the download URL in milliseconds. The default value is 900000, which indicates 15 minutes. The validity period is rounded down to the nearest second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>ExpireAt is the expiration time of the transit record, not the expiration time of the download URL. Querying, generating a download URL, and confirming the upload do not extend the validity period of the record.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTransitMetaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTransitMetaResponse
        /// </returns>
        public GetTransitMetaResponse GetTransitMeta(GetTransitMetaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTransitMetaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metadata of a transit file, such as the upload status, file size, and expiration time, and retrieves a temporary download URL on demand.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Specify at least one of TransitId and FilePath. If both are provided, TransitId takes precedence.</description></item>
        /// <item><description>Use the TransitId returned by CreateTransitUploadPolicy. TransitId is a temporary capability identifier in the file upload process. Do not forward it to unrelated users.</description></item>
        /// <item><description>FilePath is the opaque object path returned by CreateTransitUploadPolicy. Callers must use it as is. Do not parse, modify, or concatenate it.</description></item>
        /// <item><description>When you query by FilePath, an error is returned if the record does not exist or is inaccessible to the current caller.</description></item>
        /// <item><description>ExpireMs specifies the validity period of the download URL in milliseconds. The default value is 900000, which indicates 15 minutes. The validity period is rounded down to the nearest second. For example, 1500 milliseconds takes effect as 1 second.</description></item>
        /// <item><description>ExpireAt is the expiration time of the transit record, not the expiration time of the download URL. Querying, generating a download URL, and confirming the upload do not extend the validity period of the record.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTransitMetaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTransitMetaResponse
        /// </returns>
        public async Task<GetTransitMetaResponse> GetTransitMetaAsync(GetTransitMetaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTransitMetaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the global workflow configuration for a tenant and region. The content is sensitive information. In addition to the permissions required for this operation, the ada:DownloadFile permission is also required.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkflowGlobalEnvRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkflowGlobalEnvResponse
        /// </returns>
        public GetWorkflowGlobalEnvResponse GetWorkflowGlobalEnvWithOptions(GetWorkflowGlobalEnvRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkflowGlobalEnv",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkflowGlobalEnvResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the global workflow configuration for a tenant and region. The content is sensitive information. In addition to the permissions required for this operation, the ada:DownloadFile permission is also required.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkflowGlobalEnvRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkflowGlobalEnvResponse
        /// </returns>
        public async Task<GetWorkflowGlobalEnvResponse> GetWorkflowGlobalEnvWithOptionsAsync(GetWorkflowGlobalEnvRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkflowGlobalEnv",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkflowGlobalEnvResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the global workflow configuration for a tenant and region. The content is sensitive information. In addition to the permissions required for this operation, the ada:DownloadFile permission is also required.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkflowGlobalEnvRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkflowGlobalEnvResponse
        /// </returns>
        public GetWorkflowGlobalEnvResponse GetWorkflowGlobalEnv(GetWorkflowGlobalEnvRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetWorkflowGlobalEnvWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the global workflow configuration for a tenant and region. The content is sensitive information. In addition to the permissions required for this operation, the ada:DownloadFile permission is also required.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkflowGlobalEnvRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkflowGlobalEnvResponse
        /// </returns>
        public async Task<GetWorkflowGlobalEnvResponse> GetWorkflowGlobalEnvAsync(GetWorkflowGlobalEnvRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetWorkflowGlobalEnvWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the session summary by paging for the caller to select or resume existing sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter sessions by agent name. Omit Params.NextToken on the first page. When querying subsequent pages, keep the filter conditions and page size unchanged, and pass the JsonRpcResponse.Result.NextToken returned from the previous page as is to Params.NextToken. Pagination ends when the token is not returned or is empty.
        /// The list returns session summaries such as session ID, title, and time, but does not provide the final state of turn execution. After selecting a session, you can use GetAgentSession to query details or LoadAgentSession to load history.
        /// Params in the request, and JsonRpcResponse and Result in the response are explicit objects. The pagination field MaxResults is of type integer<int32>, and NextToken is of type string. SessionList retains the any type. For session summary fields, see the supplementary description.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAgentSessionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSessionsResponse
        /// </returns>
        public ListAgentSessionsResponse ListAgentSessionsWithOptions(ListAgentSessionsRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAgentSessionsShrinkRequest request = new ListAgentSessionsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgentSessions",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentSessionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the session summary by paging for the caller to select or resume existing sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter sessions by agent name. Omit Params.NextToken on the first page. When querying subsequent pages, keep the filter conditions and page size unchanged, and pass the JsonRpcResponse.Result.NextToken returned from the previous page as is to Params.NextToken. Pagination ends when the token is not returned or is empty.
        /// The list returns session summaries such as session ID, title, and time, but does not provide the final state of turn execution. After selecting a session, you can use GetAgentSession to query details or LoadAgentSession to load history.
        /// Params in the request, and JsonRpcResponse and Result in the response are explicit objects. The pagination field MaxResults is of type integer<int32>, and NextToken is of type string. SessionList retains the any type. For session summary fields, see the supplementary description.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAgentSessionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSessionsResponse
        /// </returns>
        public async Task<ListAgentSessionsResponse> ListAgentSessionsWithOptionsAsync(ListAgentSessionsRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAgentSessionsShrinkRequest request = new ListAgentSessionsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgentSessions",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentSessionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the session summary by paging for the caller to select or resume existing sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter sessions by agent name. Omit Params.NextToken on the first page. When querying subsequent pages, keep the filter conditions and page size unchanged, and pass the JsonRpcResponse.Result.NextToken returned from the previous page as is to Params.NextToken. Pagination ends when the token is not returned or is empty.
        /// The list returns session summaries such as session ID, title, and time, but does not provide the final state of turn execution. After selecting a session, you can use GetAgentSession to query details or LoadAgentSession to load history.
        /// Params in the request, and JsonRpcResponse and Result in the response are explicit objects. The pagination field MaxResults is of type integer<int32>, and NextToken is of type string. SessionList retains the any type. For session summary fields, see the supplementary description.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSessionsResponse
        /// </returns>
        public ListAgentSessionsResponse ListAgentSessions(ListAgentSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListAgentSessionsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the session summary by paging for the caller to select or resume existing sessions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter sessions by agent name. Omit Params.NextToken on the first page. When querying subsequent pages, keep the filter conditions and page size unchanged, and pass the JsonRpcResponse.Result.NextToken returned from the previous page as is to Params.NextToken. Pagination ends when the token is not returned or is empty.
        /// The list returns session summaries such as session ID, title, and time, but does not provide the final state of turn execution. After selecting a session, you can use GetAgentSession to query details or LoadAgentSession to load history.
        /// Params in the request, and JsonRpcResponse and Result in the response are explicit objects. The pagination field MaxResults is of type integer<int32>, and NextToken is of type string. SessionList retains the any type. For session summary fields, see the supplementary description.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentSessionsResponse
        /// </returns>
        public async Task<ListAgentSessionsResponse> ListAgentSessionsAsync(ListAgentSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListAgentSessionsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the agents visible to the current identity by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>By default, the API returns the official agents provided by the platform and the tenant agents visible to the current identity.</description></item>
        /// <item><description>If Scope is set to SYSTEM, only official agents are queried. If Scope is set to CUSTOM, only custom agents are queried.</description></item>
        /// <item><description>Supports both cursor-based pagination and page number-based pagination. When using cursor-based pagination, pass the NextToken value exactly as returned in the next request, and keep the calling identity, filter conditions, and MaxResults unchanged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentsResponse
        /// </returns>
        public ListAgentsResponse ListAgentsWithOptions(ListAgentsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorId))
            {
                query["CreatorId"] = request.CreatorId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Q))
            {
                query["Q"] = request.Q;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RequiredRuntime))
            {
                query["RequiredRuntime"] = request.RequiredRuntime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["Scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                query["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgents",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the agents visible to the current identity by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>By default, the API returns the official agents provided by the platform and the tenant agents visible to the current identity.</description></item>
        /// <item><description>If Scope is set to SYSTEM, only official agents are queried. If Scope is set to CUSTOM, only custom agents are queried.</description></item>
        /// <item><description>Supports both cursor-based pagination and page number-based pagination. When using cursor-based pagination, pass the NextToken value exactly as returned in the next request, and keep the calling identity, filter conditions, and MaxResults unchanged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAgentsResponse
        /// </returns>
        public async Task<ListAgentsResponse> ListAgentsWithOptionsAsync(ListAgentsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorId))
            {
                query["CreatorId"] = request.CreatorId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Q))
            {
                query["Q"] = request.Q;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RequiredRuntime))
            {
                query["RequiredRuntime"] = request.RequiredRuntime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["Scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                query["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAgents",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAgentsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the agents visible to the current identity by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>By default, the API returns the official agents provided by the platform and the tenant agents visible to the current identity.</description></item>
        /// <item><description>If Scope is set to SYSTEM, only official agents are queried. If Scope is set to CUSTOM, only custom agents are queried.</description></item>
        /// <item><description>Supports both cursor-based pagination and page number-based pagination. When using cursor-based pagination, pass the NextToken value exactly as returned in the next request, and keep the calling identity, filter conditions, and MaxResults unchanged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentsResponse
        /// </returns>
        public ListAgentsResponse ListAgents(ListAgentsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListAgentsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the agents visible to the current identity by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>By default, the API returns the official agents provided by the platform and the tenant agents visible to the current identity.</description></item>
        /// <item><description>If Scope is set to SYSTEM, only official agents are queried. If Scope is set to CUSTOM, only custom agents are queried.</description></item>
        /// <item><description>Supports both cursor-based pagination and page number-based pagination. When using cursor-based pagination, pass the NextToken value exactly as returned in the next request, and keep the calling identity, filter conditions, and MaxResults unchanged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAgentsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAgentsResponse
        /// </returns>
        public async Task<ListAgentsResponse> ListAgentsAsync(ListAgentsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListAgentsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of historical versions of a dashboard by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only callers with <c>OWNER</c> or <c>EDIT</c> permissions can query the version history. Callers with <c>READ</c> or no permissions will receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>Versions are returned in descending order of version number, with the latest version first.</description></item>
        /// <item><description>Cursor-based pagination is used. If the response returns a non-empty <c>NextToken</c>, use it as the <c>NextToken</c> in the next request to retrieve more results. If no more results are available, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardVersionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardVersionsResponse
        /// </returns>
        public ListDashboardVersionsResponse ListDashboardVersionsWithOptions(ListDashboardVersionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDashboardVersions",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDashboardVersionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of historical versions of a dashboard by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only callers with <c>OWNER</c> or <c>EDIT</c> permissions can query the version history. Callers with <c>READ</c> or no permissions will receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>Versions are returned in descending order of version number, with the latest version first.</description></item>
        /// <item><description>Cursor-based pagination is used. If the response returns a non-empty <c>NextToken</c>, use it as the <c>NextToken</c> in the next request to retrieve more results. If no more results are available, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardVersionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardVersionsResponse
        /// </returns>
        public async Task<ListDashboardVersionsResponse> ListDashboardVersionsWithOptionsAsync(ListDashboardVersionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDashboardVersions",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDashboardVersionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of historical versions of a dashboard by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only callers with <c>OWNER</c> or <c>EDIT</c> permissions can query the version history. Callers with <c>READ</c> or no permissions will receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>Versions are returned in descending order of version number, with the latest version first.</description></item>
        /// <item><description>Cursor-based pagination is used. If the response returns a non-empty <c>NextToken</c>, use it as the <c>NextToken</c> in the next request to retrieve more results. If no more results are available, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardVersionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardVersionsResponse
        /// </returns>
        public ListDashboardVersionsResponse ListDashboardVersions(ListDashboardVersionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListDashboardVersionsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of historical versions of a dashboard by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Only callers with <c>OWNER</c> or <c>EDIT</c> permissions can query the version history. Callers with <c>READ</c> or no permissions will receive a <c>403 Forbidden.Dashboard</c> error.</description></item>
        /// <item><description>Versions are returned in descending order of version number, with the latest version first.</description></item>
        /// <item><description>Cursor-based pagination is used. If the response returns a non-empty <c>NextToken</c>, use it as the <c>NextToken</c> in the next request to retrieve more results. If no more results are available, <c>NextToken</c> is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardVersionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardVersionsResponse
        /// </returns>
        public async Task<ListDashboardVersionsResponse> ListDashboardVersionsAsync(ListDashboardVersionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListDashboardVersionsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the dashboards accessible to the current caller by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Returns only the dashboards that the caller has permission to access. Dashboards with OWNER or EDIT permissions are visible. Dashboards with only READ permission are visible only if at least one version has been published.</description></item>
        /// <item><description>Supports exact match by name, substring match by keyword on the display title (or the URL name if no title is set), and sorting by update time or creation time.</description></item>
        /// <item><description>Uses cursor-based pagination. If the response returns a non-empty NextToken, pass it as the NextToken in the next request to retrieve the next page. If no more results are available, NextToken is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardsResponse
        /// </returns>
        public ListDashboardsResponse ListDashboardsWithOptions(ListDashboardsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                body["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                body["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                body["SortOrder"] = request.SortOrder;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDashboards",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDashboardsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the dashboards accessible to the current caller by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Returns only the dashboards that the caller has permission to access. Dashboards with OWNER or EDIT permissions are visible. Dashboards with only READ permission are visible only if at least one version has been published.</description></item>
        /// <item><description>Supports exact match by name, substring match by keyword on the display title (or the URL name if no title is set), and sorting by update time or creation time.</description></item>
        /// <item><description>Uses cursor-based pagination. If the response returns a non-empty NextToken, pass it as the NextToken in the next request to retrieve the next page. If no more results are available, NextToken is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardsResponse
        /// </returns>
        public async Task<ListDashboardsResponse> ListDashboardsWithOptionsAsync(ListDashboardsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                body["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                body["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                body["SortOrder"] = request.SortOrder;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDashboards",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDashboardsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the dashboards accessible to the current caller by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Returns only the dashboards that the caller has permission to access. Dashboards with OWNER or EDIT permissions are visible. Dashboards with only READ permission are visible only if at least one version has been published.</description></item>
        /// <item><description>Supports exact match by name, substring match by keyword on the display title (or the URL name if no title is set), and sorting by update time or creation time.</description></item>
        /// <item><description>Uses cursor-based pagination. If the response returns a non-empty NextToken, pass it as the NextToken in the next request to retrieve the next page. If no more results are available, NextToken is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardsResponse
        /// </returns>
        public ListDashboardsResponse ListDashboards(ListDashboardsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListDashboardsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the dashboards accessible to the current caller by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Returns only the dashboards that the caller has permission to access. Dashboards with OWNER or EDIT permissions are visible. Dashboards with only READ permission are visible only if at least one version has been published.</description></item>
        /// <item><description>Supports exact match by name, substring match by keyword on the display title (or the URL name if no title is set), and sorting by update time or creation time.</description></item>
        /// <item><description>Uses cursor-based pagination. If the response returns a non-empty NextToken, pass it as the NextToken in the next request to retrieve the next page. If no more results are available, NextToken is empty or not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDashboardsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDashboardsResponse
        /// </returns>
        public async Task<ListDashboardsResponse> ListDashboardsAsync(ListDashboardsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListDashboardsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the text models visible to the current caller for selection when setting a session model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For text sessions, pass <c>ModelType=text</c> and use <c>MaxResults</c> and <c>NextToken</c> for paging. Obtain the model identifier from <c>Models[].Id</c> and pass it as <c>Params.modelId</c> to SetAgentSessionModel.</description></item>
        /// <item><description>Visibility in the model catalog does not mean the target session supports the model. After setting the model, refer to the return value of SetAgentSessionModel or the query result of GetAgentSessionModel.</description></item>
        /// <item><description><c>ThinkingLevels</c> and <c>ThinkingLevel</c> are used for optional thinking level configurations and do not affect the integration flow for selecting a model only.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public ListModelsResponse ListModelsWithOptions(ListModelsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelType))
            {
                query["ModelType"] = request.ModelType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModels",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the text models visible to the current caller for selection when setting a session model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For text sessions, pass <c>ModelType=text</c> and use <c>MaxResults</c> and <c>NextToken</c> for paging. Obtain the model identifier from <c>Models[].Id</c> and pass it as <c>Params.modelId</c> to SetAgentSessionModel.</description></item>
        /// <item><description>Visibility in the model catalog does not mean the target session supports the model. After setting the model, refer to the return value of SetAgentSessionModel or the query result of GetAgentSessionModel.</description></item>
        /// <item><description><c>ThinkingLevels</c> and <c>ThinkingLevel</c> are used for optional thinking level configurations and do not affect the integration flow for selecting a model only.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public async Task<ListModelsResponse> ListModelsWithOptionsAsync(ListModelsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelType))
            {
                query["ModelType"] = request.ModelType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModels",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the text models visible to the current caller for selection when setting a session model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For text sessions, pass <c>ModelType=text</c> and use <c>MaxResults</c> and <c>NextToken</c> for paging. Obtain the model identifier from <c>Models[].Id</c> and pass it as <c>Params.modelId</c> to SetAgentSessionModel.</description></item>
        /// <item><description>Visibility in the model catalog does not mean the target session supports the model. After setting the model, refer to the return value of SetAgentSessionModel or the query result of GetAgentSessionModel.</description></item>
        /// <item><description><c>ThinkingLevels</c> and <c>ThinkingLevel</c> are used for optional thinking level configurations and do not affect the integration flow for selecting a model only.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public ListModelsResponse ListModels(ListModelsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListModelsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the text models visible to the current caller for selection when setting a session model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For text sessions, pass <c>ModelType=text</c> and use <c>MaxResults</c> and <c>NextToken</c> for paging. Obtain the model identifier from <c>Models[].Id</c> and pass it as <c>Params.modelId</c> to SetAgentSessionModel.</description></item>
        /// <item><description>Visibility in the model catalog does not mean the target session supports the model. After setting the model, refer to the return value of SetAgentSessionModel or the query result of GetAgentSessionModel.</description></item>
        /// <item><description><c>ThinkingLevels</c> and <c>ThinkingLevel</c> are used for optional thinking level configurations and do not affect the integration flow for selecting a model only.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public async Task<ListModelsResponse> ListModelsAsync(ListModelsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListModelsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for skills visible to the current invoker.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query and filter: <list type="bullet">
        /// <item><description><c>Scope=SYSTEM</c> queries only official skills, and <c>Scope=CUSTOM</c> queries only custom skills. If omitted, both are queried.</description></item>
        /// <item><description>Custom skills with <c>user</c> visibility are visible only to the creator, while skills with <c>tenant</c> visibility are visible to the current tenant.</description></item>
        /// <item><description>Supports filtering by <c>CreatorId</c>, <c>Q</c>, and <c>Visibility</c>. <c>Q</c> performs a fuzzy match on the skill name or description.</description></item>
        /// <item><description>Results are sorted by update time in descending order by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Pagination: <list type="bullet">
        /// <item><description>Cursor-based pagination uses <c>MaxResults</c> and <c>NextToken</c>. Do not pass <c>NextToken</c> for the first query. For subsequent pages, use the token from the previous response. When using <c>NextToken</c> for subsequent pages, <c>CreatorId</c>, <c>Q</c>, <c>Visibility</c>, <c>Scope</c>, and <c>MaxResults</c> must remain the same as the previous page. If you modify the query conditions, you must restart the query from the first page.</description></item>
        /// <item><description>Page number-based pagination uses <c>PageNumber</c> and <c>PageSize</c>. If <c>MaxResults</c> is explicitly passed, cursor-based pagination takes precedence. If <c>NextToken</c> is passed, <c>PageNumber</c> is ignored.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Returned content: <list type="bullet">
        /// <item><description>This operation returns only skill summaries and does not generate bundle download URLs. To obtain a download URL, call <c>GetSkill</c> and specify <c>Network</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSkillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSkillsResponse
        /// </returns>
        public ListSkillsResponse ListSkillsWithOptions(ListSkillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorId))
            {
                query["CreatorId"] = request.CreatorId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Q))
            {
                query["Q"] = request.Q;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["Scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                query["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSkills",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSkillsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for skills visible to the current invoker.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query and filter: <list type="bullet">
        /// <item><description><c>Scope=SYSTEM</c> queries only official skills, and <c>Scope=CUSTOM</c> queries only custom skills. If omitted, both are queried.</description></item>
        /// <item><description>Custom skills with <c>user</c> visibility are visible only to the creator, while skills with <c>tenant</c> visibility are visible to the current tenant.</description></item>
        /// <item><description>Supports filtering by <c>CreatorId</c>, <c>Q</c>, and <c>Visibility</c>. <c>Q</c> performs a fuzzy match on the skill name or description.</description></item>
        /// <item><description>Results are sorted by update time in descending order by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Pagination: <list type="bullet">
        /// <item><description>Cursor-based pagination uses <c>MaxResults</c> and <c>NextToken</c>. Do not pass <c>NextToken</c> for the first query. For subsequent pages, use the token from the previous response. When using <c>NextToken</c> for subsequent pages, <c>CreatorId</c>, <c>Q</c>, <c>Visibility</c>, <c>Scope</c>, and <c>MaxResults</c> must remain the same as the previous page. If you modify the query conditions, you must restart the query from the first page.</description></item>
        /// <item><description>Page number-based pagination uses <c>PageNumber</c> and <c>PageSize</c>. If <c>MaxResults</c> is explicitly passed, cursor-based pagination takes precedence. If <c>NextToken</c> is passed, <c>PageNumber</c> is ignored.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Returned content: <list type="bullet">
        /// <item><description>This operation returns only skill summaries and does not generate bundle download URLs. To obtain a download URL, call <c>GetSkill</c> and specify <c>Network</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSkillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSkillsResponse
        /// </returns>
        public async Task<ListSkillsResponse> ListSkillsWithOptionsAsync(ListSkillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorId))
            {
                query["CreatorId"] = request.CreatorId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Q))
            {
                query["Q"] = request.Q;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["Scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                query["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSkills",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSkillsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for skills visible to the current invoker.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query and filter: <list type="bullet">
        /// <item><description><c>Scope=SYSTEM</c> queries only official skills, and <c>Scope=CUSTOM</c> queries only custom skills. If omitted, both are queried.</description></item>
        /// <item><description>Custom skills with <c>user</c> visibility are visible only to the creator, while skills with <c>tenant</c> visibility are visible to the current tenant.</description></item>
        /// <item><description>Supports filtering by <c>CreatorId</c>, <c>Q</c>, and <c>Visibility</c>. <c>Q</c> performs a fuzzy match on the skill name or description.</description></item>
        /// <item><description>Results are sorted by update time in descending order by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Pagination: <list type="bullet">
        /// <item><description>Cursor-based pagination uses <c>MaxResults</c> and <c>NextToken</c>. Do not pass <c>NextToken</c> for the first query. For subsequent pages, use the token from the previous response. When using <c>NextToken</c> for subsequent pages, <c>CreatorId</c>, <c>Q</c>, <c>Visibility</c>, <c>Scope</c>, and <c>MaxResults</c> must remain the same as the previous page. If you modify the query conditions, you must restart the query from the first page.</description></item>
        /// <item><description>Page number-based pagination uses <c>PageNumber</c> and <c>PageSize</c>. If <c>MaxResults</c> is explicitly passed, cursor-based pagination takes precedence. If <c>NextToken</c> is passed, <c>PageNumber</c> is ignored.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Returned content: <list type="bullet">
        /// <item><description>This operation returns only skill summaries and does not generate bundle download URLs. To obtain a download URL, call <c>GetSkill</c> and specify <c>Network</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSkillsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSkillsResponse
        /// </returns>
        public ListSkillsResponse ListSkills(ListSkillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListSkillsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query for skills visible to the current invoker.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Query and filter: <list type="bullet">
        /// <item><description><c>Scope=SYSTEM</c> queries only official skills, and <c>Scope=CUSTOM</c> queries only custom skills. If omitted, both are queried.</description></item>
        /// <item><description>Custom skills with <c>user</c> visibility are visible only to the creator, while skills with <c>tenant</c> visibility are visible to the current tenant.</description></item>
        /// <item><description>Supports filtering by <c>CreatorId</c>, <c>Q</c>, and <c>Visibility</c>. <c>Q</c> performs a fuzzy match on the skill name or description.</description></item>
        /// <item><description>Results are sorted by update time in descending order by default.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Pagination: <list type="bullet">
        /// <item><description>Cursor-based pagination uses <c>MaxResults</c> and <c>NextToken</c>. Do not pass <c>NextToken</c> for the first query. For subsequent pages, use the token from the previous response. When using <c>NextToken</c> for subsequent pages, <c>CreatorId</c>, <c>Q</c>, <c>Visibility</c>, <c>Scope</c>, and <c>MaxResults</c> must remain the same as the previous page. If you modify the query conditions, you must restart the query from the first page.</description></item>
        /// <item><description>Page number-based pagination uses <c>PageNumber</c> and <c>PageSize</c>. If <c>MaxResults</c> is explicitly passed, cursor-based pagination takes precedence. If <c>NextToken</c> is passed, <c>PageNumber</c> is ignored.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Returned content: <list type="bullet">
        /// <item><description>This operation returns only skill summaries and does not generate bundle download URLs. To obtain a download URL, call <c>GetSkill</c> and specify <c>Network</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSkillsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSkillsResponse
        /// </returns>
        public async Task<ListSkillsResponse> ListSkillsAsync(ListSkillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListSkillsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Loads session history, receives subsequent output, or resumes Server-Sent Events (SSE) from a saved read position.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>A standard load requires only the session ID. It returns the configuration, history, and output to be continuously received. The response is SSE, not a standard JSON message list.</description></item>
        /// <item><description>When resuming from a stream interruption, pass back the actually received cursor, event epoch, and turn ID. History and incremental data may be returned simultaneously. Existing pages should be rebuilt or deduplicated based on the confirmed cursor. Do not directly append all returned data.</description></item>
        /// <item><description>During the load process, you may receive pending approvals or questions again. Use the interaction notification that is still valid for this session to call ReplyAgentSession.</description></item>
        /// <item><description>For an idle session, <c>stopReason=end_turn</c> may only indicate the end of the current load. It cannot be used to determine the success of a previously interrupted turn. You must associate it with the actual desired state of the target turn. If it cannot be determined, keep the result for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// LoadAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LoadAgentSessionResponse
        /// </returns>
        public LoadAgentSessionResponse LoadAgentSessionWithOptions(LoadAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            LoadAgentSessionShrinkRequest request = new LoadAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LoadAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LoadAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Loads session history, receives subsequent output, or resumes Server-Sent Events (SSE) from a saved read position.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>A standard load requires only the session ID. It returns the configuration, history, and output to be continuously received. The response is SSE, not a standard JSON message list.</description></item>
        /// <item><description>When resuming from a stream interruption, pass back the actually received cursor, event epoch, and turn ID. History and incremental data may be returned simultaneously. Existing pages should be rebuilt or deduplicated based on the confirmed cursor. Do not directly append all returned data.</description></item>
        /// <item><description>During the load process, you may receive pending approvals or questions again. Use the interaction notification that is still valid for this session to call ReplyAgentSession.</description></item>
        /// <item><description>For an idle session, <c>stopReason=end_turn</c> may only indicate the end of the current load. It cannot be used to determine the success of a previously interrupted turn. You must associate it with the actual desired state of the target turn. If it cannot be determined, keep the result for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// LoadAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LoadAgentSessionResponse
        /// </returns>
        public async Task<LoadAgentSessionResponse> LoadAgentSessionWithOptionsAsync(LoadAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            LoadAgentSessionShrinkRequest request = new LoadAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LoadAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LoadAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Loads session history, receives subsequent output, or resumes Server-Sent Events (SSE) from a saved read position.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>A standard load requires only the session ID. It returns the configuration, history, and output to be continuously received. The response is SSE, not a standard JSON message list.</description></item>
        /// <item><description>When resuming from a stream interruption, pass back the actually received cursor, event epoch, and turn ID. History and incremental data may be returned simultaneously. Existing pages should be rebuilt or deduplicated based on the confirmed cursor. Do not directly append all returned data.</description></item>
        /// <item><description>During the load process, you may receive pending approvals or questions again. Use the interaction notification that is still valid for this session to call ReplyAgentSession.</description></item>
        /// <item><description>For an idle session, <c>stopReason=end_turn</c> may only indicate the end of the current load. It cannot be used to determine the success of a previously interrupted turn. You must associate it with the actual desired state of the target turn. If it cannot be determined, keep the result for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// LoadAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// LoadAgentSessionResponse
        /// </returns>
        public LoadAgentSessionResponse LoadAgentSession(LoadAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LoadAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Loads session history, receives subsequent output, or resumes Server-Sent Events (SSE) from a saved read position.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>A standard load requires only the session ID. It returns the configuration, history, and output to be continuously received. The response is SSE, not a standard JSON message list.</description></item>
        /// <item><description>When resuming from a stream interruption, pass back the actually received cursor, event epoch, and turn ID. History and incremental data may be returned simultaneously. Existing pages should be rebuilt or deduplicated based on the confirmed cursor. Do not directly append all returned data.</description></item>
        /// <item><description>During the load process, you may receive pending approvals or questions again. Use the interaction notification that is still valid for this session to call ReplyAgentSession.</description></item>
        /// <item><description>For an idle session, <c>stopReason=end_turn</c> may only indicate the end of the current load. It cannot be used to determine the success of a previously interrupted turn. You must associate it with the actual desired state of the target turn. If it cannot be determined, keep the result for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// LoadAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// LoadAgentSessionResponse
        /// </returns>
        public async Task<LoadAgentSessionResponse> LoadAgentSessionAsync(LoadAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LoadAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text to an existing session and continuously receives agent output over Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the session ID returned by CreateAgentSession to Params.sessionId and place the user text in Params.prompt.</description></item>
        /// <item><description>When an execution or pending interaction is already in progress, the default call path rejects new prompts. After receiving an approval or Q&amp;A notification, submit your choice or answer through ReplyAgentSession before continuing to read the original stream.</description></item>
        /// <item><description>A connection interruption does not cancel the execution. If the result is unknown, call LoadAgentSession to resume reading. Submitting duplicate prompts may generate new messages, and duplicate Id values are not deduplicated.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// PromptAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PromptAgentSessionResponse
        /// </returns>
        public PromptAgentSessionResponse PromptAgentSessionWithOptions(PromptAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            PromptAgentSessionShrinkRequest request = new PromptAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PromptAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PromptAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text to an existing session and continuously receives agent output over Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the session ID returned by CreateAgentSession to Params.sessionId and place the user text in Params.prompt.</description></item>
        /// <item><description>When an execution or pending interaction is already in progress, the default call path rejects new prompts. After receiving an approval or Q&amp;A notification, submit your choice or answer through ReplyAgentSession before continuing to read the original stream.</description></item>
        /// <item><description>A connection interruption does not cancel the execution. If the result is unknown, call LoadAgentSession to resume reading. Submitting duplicate prompts may generate new messages, and duplicate Id values are not deduplicated.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// PromptAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PromptAgentSessionResponse
        /// </returns>
        public async Task<PromptAgentSessionResponse> PromptAgentSessionWithOptionsAsync(PromptAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            PromptAgentSessionShrinkRequest request = new PromptAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PromptAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PromptAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text to an existing session and continuously receives agent output over Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the session ID returned by CreateAgentSession to Params.sessionId and place the user text in Params.prompt.</description></item>
        /// <item><description>When an execution or pending interaction is already in progress, the default call path rejects new prompts. After receiving an approval or Q&amp;A notification, submit your choice or answer through ReplyAgentSession before continuing to read the original stream.</description></item>
        /// <item><description>A connection interruption does not cancel the execution. If the result is unknown, call LoadAgentSession to resume reading. Submitting duplicate prompts may generate new messages, and duplicate Id values are not deduplicated.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PromptAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// PromptAgentSessionResponse
        /// </returns>
        public PromptAgentSessionResponse PromptAgentSession(PromptAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return PromptAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text to an existing session and continuously receives agent output over Server-Sent Events (SSE).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the session ID returned by CreateAgentSession to Params.sessionId and place the user text in Params.prompt.</description></item>
        /// <item><description>When an execution or pending interaction is already in progress, the default call path rejects new prompts. After receiving an approval or Q&amp;A notification, submit your choice or answer through ReplyAgentSession before continuing to read the original stream.</description></item>
        /// <item><description>A connection interruption does not cancel the execution. If the result is unknown, call LoadAgentSession to resume reading. Submitting duplicate prompts may generate new messages, and duplicate Id values are not deduplicated.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PromptAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// PromptAgentSessionResponse
        /// </returns>
        public async Task<PromptAgentSessionResponse> PromptAgentSessionAsync(PromptAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await PromptAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Publishes a specified version of a dashboard as an externally visible version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions. Returns <c>403 Forbidden.Dashboard</c> if you lack the required permissions.</description></item>
        /// <item><description>When the target version is in snapshot pattern (<c>viewMode: &quot;snapshot&quot;</c>), all queries in the version must have been executed by using <c>ExecuteDashboardQueries</c> (Settings <c>AutoPin=true</c>) to automatically pin valid results. The results must meet the output contract and budget limits. Returns <c>409 Dashboard.ResultsNotPinned</c> if any query lacks pinned valid results. Returns <c>400 InvalidParameter</c> if the pinned results do not meet the output contract or budget limits. The real-time mode (<c>viewMode: &quot;live&quot;</c>) does not require pre-pinned query results.</description></item>
        /// <item><description>Blank HTML dashboards that contain no valid display content and no query definitions cannot be published externally. The invoke returns <c>409 Conflict</c>.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrent control. Returns <c>409 Conflict.ResourceVersion</c> if the dashboard has been modified by another request.</description></item>
        /// <item><description>After the version is published, callers with only <c>READ</c> permissions can retrieve the published version and its compiled runtime content by calling <c>GetDashboard</c> (Settings <c>IncludeContent=true</c>).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PublishDashboardVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PublishDashboardVersionResponse
        /// </returns>
        public PublishDashboardVersionResponse PublishDashboardVersionWithOptions(PublishDashboardVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PublishDashboardVersion",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PublishDashboardVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Publishes a specified version of a dashboard as an externally visible version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions. Returns <c>403 Forbidden.Dashboard</c> if you lack the required permissions.</description></item>
        /// <item><description>When the target version is in snapshot pattern (<c>viewMode: &quot;snapshot&quot;</c>), all queries in the version must have been executed by using <c>ExecuteDashboardQueries</c> (Settings <c>AutoPin=true</c>) to automatically pin valid results. The results must meet the output contract and budget limits. Returns <c>409 Dashboard.ResultsNotPinned</c> if any query lacks pinned valid results. Returns <c>400 InvalidParameter</c> if the pinned results do not meet the output contract or budget limits. The real-time mode (<c>viewMode: &quot;live&quot;</c>) does not require pre-pinned query results.</description></item>
        /// <item><description>Blank HTML dashboards that contain no valid display content and no query definitions cannot be published externally. The invoke returns <c>409 Conflict</c>.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrent control. Returns <c>409 Conflict.ResourceVersion</c> if the dashboard has been modified by another request.</description></item>
        /// <item><description>After the version is published, callers with only <c>READ</c> permissions can retrieve the published version and its compiled runtime content by calling <c>GetDashboard</c> (Settings <c>IncludeContent=true</c>).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PublishDashboardVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PublishDashboardVersionResponse
        /// </returns>
        public async Task<PublishDashboardVersionResponse> PublishDashboardVersionWithOptionsAsync(PublishDashboardVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PublishDashboardVersion",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PublishDashboardVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Publishes a specified version of a dashboard as an externally visible version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions. Returns <c>403 Forbidden.Dashboard</c> if you lack the required permissions.</description></item>
        /// <item><description>When the target version is in snapshot pattern (<c>viewMode: &quot;snapshot&quot;</c>), all queries in the version must have been executed by using <c>ExecuteDashboardQueries</c> (Settings <c>AutoPin=true</c>) to automatically pin valid results. The results must meet the output contract and budget limits. Returns <c>409 Dashboard.ResultsNotPinned</c> if any query lacks pinned valid results. Returns <c>400 InvalidParameter</c> if the pinned results do not meet the output contract or budget limits. The real-time mode (<c>viewMode: &quot;live&quot;</c>) does not require pre-pinned query results.</description></item>
        /// <item><description>Blank HTML dashboards that contain no valid display content and no query definitions cannot be published externally. The invoke returns <c>409 Conflict</c>.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrent control. Returns <c>409 Conflict.ResourceVersion</c> if the dashboard has been modified by another request.</description></item>
        /// <item><description>After the version is published, callers with only <c>READ</c> permissions can retrieve the published version and its compiled runtime content by calling <c>GetDashboard</c> (Settings <c>IncludeContent=true</c>).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PublishDashboardVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// PublishDashboardVersionResponse
        /// </returns>
        public PublishDashboardVersionResponse PublishDashboardVersion(PublishDashboardVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return PublishDashboardVersionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Publishes a specified version of a dashboard as an externally visible version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions. Returns <c>403 Forbidden.Dashboard</c> if you lack the required permissions.</description></item>
        /// <item><description>When the target version is in snapshot pattern (<c>viewMode: &quot;snapshot&quot;</c>), all queries in the version must have been executed by using <c>ExecuteDashboardQueries</c> (Settings <c>AutoPin=true</c>) to automatically pin valid results. The results must meet the output contract and budget limits. Returns <c>409 Dashboard.ResultsNotPinned</c> if any query lacks pinned valid results. Returns <c>400 InvalidParameter</c> if the pinned results do not meet the output contract or budget limits. The real-time mode (<c>viewMode: &quot;live&quot;</c>) does not require pre-pinned query results.</description></item>
        /// <item><description>Blank HTML dashboards that contain no valid display content and no query definitions cannot be published externally. The invoke returns <c>409 Conflict</c>.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrent control. Returns <c>409 Conflict.ResourceVersion</c> if the dashboard has been modified by another request.</description></item>
        /// <item><description>After the version is published, callers with only <c>READ</c> permissions can retrieve the published version and its compiled runtime content by calling <c>GetDashboard</c> (Settings <c>IncludeContent=true</c>).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PublishDashboardVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// PublishDashboardVersionResponse
        /// </returns>
        public async Task<PublishDashboardVersionResponse> PublishDashboardVersionAsync(PublishDashboardVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await PublishDashboardVersionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the approval choice or question answer for the current pending interaction.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Read <c>data.sessionId</c>, <c>data.requestId</c>, and <c>data.options</c> from the <c>permission_request</c> notification of PromptAgentSession or LoadAgentSession. This operation uses the interaction ID, not the tool invocation ID or the server-side RequestId.</description></item>
        /// <item><description>When selecting an action, use the <c>optionId</c> actually provided in the notification. For Q&amp;A scenarios, you must also write the question key and answer text into <c>answers</c>. Do not pass this field for regular tool approvals.</description></item>
        /// <item><description><c>accepted=true</c> only indicates that the reply has been accepted. Subsequent output is still read through Prompt/Load. <c>false</c> indicates that the reply is not adopted this time. You should reload the current interaction and not automatically change to approve other requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ReplyAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReplyAgentSessionResponse
        /// </returns>
        public ReplyAgentSessionResponse ReplyAgentSessionWithOptions(ReplyAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ReplyAgentSessionShrinkRequest request = new ReplyAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReplyAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReplyAgentSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the approval choice or question answer for the current pending interaction.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Read <c>data.sessionId</c>, <c>data.requestId</c>, and <c>data.options</c> from the <c>permission_request</c> notification of PromptAgentSession or LoadAgentSession. This operation uses the interaction ID, not the tool invocation ID or the server-side RequestId.</description></item>
        /// <item><description>When selecting an action, use the <c>optionId</c> actually provided in the notification. For Q&amp;A scenarios, you must also write the question key and answer text into <c>answers</c>. Do not pass this field for regular tool approvals.</description></item>
        /// <item><description><c>accepted=true</c> only indicates that the reply has been accepted. Subsequent output is still read through Prompt/Load. <c>false</c> indicates that the reply is not adopted this time. You should reload the current interaction and not automatically change to approve other requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ReplyAgentSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReplyAgentSessionResponse
        /// </returns>
        public async Task<ReplyAgentSessionResponse> ReplyAgentSessionWithOptionsAsync(ReplyAgentSessionRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ReplyAgentSessionShrinkRequest request = new ReplyAgentSessionShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReplyAgentSession",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReplyAgentSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the approval choice or question answer for the current pending interaction.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Read <c>data.sessionId</c>, <c>data.requestId</c>, and <c>data.options</c> from the <c>permission_request</c> notification of PromptAgentSession or LoadAgentSession. This operation uses the interaction ID, not the tool invocation ID or the server-side RequestId.</description></item>
        /// <item><description>When selecting an action, use the <c>optionId</c> actually provided in the notification. For Q&amp;A scenarios, you must also write the question key and answer text into <c>answers</c>. Do not pass this field for regular tool approvals.</description></item>
        /// <item><description><c>accepted=true</c> only indicates that the reply has been accepted. Subsequent output is still read through Prompt/Load. <c>false</c> indicates that the reply is not adopted this time. You should reload the current interaction and not automatically change to approve other requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReplyAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// ReplyAgentSessionResponse
        /// </returns>
        public ReplyAgentSessionResponse ReplyAgentSession(ReplyAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReplyAgentSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the approval choice or question answer for the current pending interaction.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Read <c>data.sessionId</c>, <c>data.requestId</c>, and <c>data.options</c> from the <c>permission_request</c> notification of PromptAgentSession or LoadAgentSession. This operation uses the interaction ID, not the tool invocation ID or the server-side RequestId.</description></item>
        /// <item><description>When selecting an action, use the <c>optionId</c> actually provided in the notification. For Q&amp;A scenarios, you must also write the question key and answer text into <c>answers</c>. Do not pass this field for regular tool approvals.</description></item>
        /// <item><description><c>accepted=true</c> only indicates that the reply has been accepted. Subsequent output is still read through Prompt/Load. <c>false</c> indicates that the reply is not adopted this time. You should reload the current interaction and not automatically change to approve other requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReplyAgentSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// ReplyAgentSessionResponse
        /// </returns>
        public async Task<ReplyAgentSessionResponse> ReplyAgentSessionAsync(ReplyAgentSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReplyAgentSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Restores a dashboard to a specified historical version and generates a new version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The restoration does not overwrite or delete historical versions. Instead, it creates a new incremented version based on the author source, filter values, and valid query bindings of the target historical version, and records the <c>ChangeOrigin</c> of the new version as <c>MANUAL</c> and the <c>RestoredFromVersion</c> as the source version number.</description></item>
        /// <item><description>You must have <c>OWNER</c> or <c>EDIT</c> permissions. If you lack the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// <item><description>The new version generated by the restoration is not automatically published. To make it take effect, call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RestoreDashboardVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RestoreDashboardVersionResponse
        /// </returns>
        public RestoreDashboardVersionResponse RestoreDashboardVersionWithOptions(RestoreDashboardVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RestoreDashboardVersion",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RestoreDashboardVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Restores a dashboard to a specified historical version and generates a new version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The restoration does not overwrite or delete historical versions. Instead, it creates a new incremented version based on the author source, filter values, and valid query bindings of the target historical version, and records the <c>ChangeOrigin</c> of the new version as <c>MANUAL</c> and the <c>RestoredFromVersion</c> as the source version number.</description></item>
        /// <item><description>You must have <c>OWNER</c> or <c>EDIT</c> permissions. If you lack the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// <item><description>The new version generated by the restoration is not automatically published. To make it take effect, call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RestoreDashboardVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RestoreDashboardVersionResponse
        /// </returns>
        public async Task<RestoreDashboardVersionResponse> RestoreDashboardVersionWithOptionsAsync(RestoreDashboardVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardVersion))
            {
                body["DashboardVersion"] = request.DashboardVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RestoreDashboardVersion",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RestoreDashboardVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Restores a dashboard to a specified historical version and generates a new version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The restoration does not overwrite or delete historical versions. Instead, it creates a new incremented version based on the author source, filter values, and valid query bindings of the target historical version, and records the <c>ChangeOrigin</c> of the new version as <c>MANUAL</c> and the <c>RestoredFromVersion</c> as the source version number.</description></item>
        /// <item><description>You must have <c>OWNER</c> or <c>EDIT</c> permissions. If you lack the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// <item><description>The new version generated by the restoration is not automatically published. To make it take effect, call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RestoreDashboardVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// RestoreDashboardVersionResponse
        /// </returns>
        public RestoreDashboardVersionResponse RestoreDashboardVersion(RestoreDashboardVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RestoreDashboardVersionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Restores a dashboard to a specified historical version and generates a new version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>The restoration does not overwrite or delete historical versions. Instead, it creates a new incremented version based on the author source, filter values, and valid query bindings of the target historical version, and records the <c>ChangeOrigin</c> of the new version as <c>MANUAL</c> and the <c>RestoredFromVersion</c> as the source version number.</description></item>
        /// <item><description>You must have <c>OWNER</c> or <c>EDIT</c> permissions. If you lack the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>Uses <c>ExpectedRevision</c> for optimistic concurrency control. If the dashboard has been modified by another request, a <c>409 Conflict.ResourceVersion</c> error is returned.</description></item>
        /// <item><description>The new version generated by the restoration is not automatically published. To make it take effect, call <c>PublishDashboardVersion</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RestoreDashboardVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// RestoreDashboardVersionResponse
        /// </returns>
        public async Task<RestoreDashboardVersionResponse> RestoreDashboardVersionAsync(RestoreDashboardVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RestoreDashboardVersionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Saves or queries the global workflow configuration by tenant and region. The content is sensitive information.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SaveWorkflowGlobalEnvRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SaveWorkflowGlobalEnvResponse
        /// </returns>
        public SaveWorkflowGlobalEnvResponse SaveWorkflowGlobalEnvWithOptions(SaveWorkflowGlobalEnvRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                body["Content"] = request.Content;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SaveWorkflowGlobalEnv",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SaveWorkflowGlobalEnvResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Saves or queries the global workflow configuration by tenant and region. The content is sensitive information.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SaveWorkflowGlobalEnvRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SaveWorkflowGlobalEnvResponse
        /// </returns>
        public async Task<SaveWorkflowGlobalEnvResponse> SaveWorkflowGlobalEnvWithOptionsAsync(SaveWorkflowGlobalEnvRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                body["Content"] = request.Content;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SaveWorkflowGlobalEnv",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SaveWorkflowGlobalEnvResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Saves or queries the global workflow configuration by tenant and region. The content is sensitive information.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SaveWorkflowGlobalEnvRequest
        /// </param>
        /// 
        /// <returns>
        /// SaveWorkflowGlobalEnvResponse
        /// </returns>
        public SaveWorkflowGlobalEnvResponse SaveWorkflowGlobalEnv(SaveWorkflowGlobalEnvRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SaveWorkflowGlobalEnvWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Saves the global workflow configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Saves or queries the global workflow configuration by tenant and region. The content is sensitive information.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SaveWorkflowGlobalEnvRequest
        /// </param>
        /// 
        /// <returns>
        /// SaveWorkflowGlobalEnvResponse
        /// </returns>
        public async Task<SaveWorkflowGlobalEnvResponse> SaveWorkflowGlobalEnvAsync(SaveWorkflowGlobalEnvRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SaveWorkflowGlobalEnvWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the model used by a session and optionally configures the thinking level.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the <c>sessionId</c> returned by CreateAgentSession and the <c>Models[].Id</c> returned by ListModels as <c>Params.sessionId</c> and <c>Params.modelId</c>, respectively. The visibility of a model in the model catalog does not mean that the target session supports the model. The final validation is performed by the target session.</description></item>
        /// <item><description><c>modelId</c> is required. When you only modify the model, you can omit <c>thinkingLevel</c>. For more information about how to configure the thinking level, see the supplementary description of request parameters.</description></item>
        /// <item><description>This operation only modifies the target session and does not modify the global default model of the agent or account. The session may deny configuration modifications during execution, and switching during runtime is not guaranteed to be supported.</description></item>
        /// <item><description>The model and thinking level settings are applied step by step. If the call fails, the model may have already been changed, and an overall rollback is not guaranteed. You should call GetAgentSessionModel to query the current configuration before deciding on subsequent operations. After a successful call, you can read the actual effective values from the returned result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SetAgentSessionModelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetAgentSessionModelResponse
        /// </returns>
        public SetAgentSessionModelResponse SetAgentSessionModelWithOptions(SetAgentSessionModelRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SetAgentSessionModelShrinkRequest request = new SetAgentSessionModelShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetAgentSessionModel",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetAgentSessionModelResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the model used by a session and optionally configures the thinking level.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the <c>sessionId</c> returned by CreateAgentSession and the <c>Models[].Id</c> returned by ListModels as <c>Params.sessionId</c> and <c>Params.modelId</c>, respectively. The visibility of a model in the model catalog does not mean that the target session supports the model. The final validation is performed by the target session.</description></item>
        /// <item><description><c>modelId</c> is required. When you only modify the model, you can omit <c>thinkingLevel</c>. For more information about how to configure the thinking level, see the supplementary description of request parameters.</description></item>
        /// <item><description>This operation only modifies the target session and does not modify the global default model of the agent or account. The session may deny configuration modifications during execution, and switching during runtime is not guaranteed to be supported.</description></item>
        /// <item><description>The model and thinking level settings are applied step by step. If the call fails, the model may have already been changed, and an overall rollback is not guaranteed. You should call GetAgentSessionModel to query the current configuration before deciding on subsequent operations. After a successful call, you can read the actual effective values from the returned result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SetAgentSessionModelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetAgentSessionModelResponse
        /// </returns>
        public async Task<SetAgentSessionModelResponse> SetAgentSessionModelWithOptionsAsync(SetAgentSessionModelRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SetAgentSessionModelShrinkRequest request = new SetAgentSessionModelShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Params))
            {
                request.ParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Params, "Params", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                body["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Jsonrpc))
            {
                body["Jsonrpc"] = request.Jsonrpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParamsShrink))
            {
                body["Params"] = request.ParamsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetAgentSessionModel",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetAgentSessionModelResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the model used by a session and optionally configures the thinking level.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the <c>sessionId</c> returned by CreateAgentSession and the <c>Models[].Id</c> returned by ListModels as <c>Params.sessionId</c> and <c>Params.modelId</c>, respectively. The visibility of a model in the model catalog does not mean that the target session supports the model. The final validation is performed by the target session.</description></item>
        /// <item><description><c>modelId</c> is required. When you only modify the model, you can omit <c>thinkingLevel</c>. For more information about how to configure the thinking level, see the supplementary description of request parameters.</description></item>
        /// <item><description>This operation only modifies the target session and does not modify the global default model of the agent or account. The session may deny configuration modifications during execution, and switching during runtime is not guaranteed to be supported.</description></item>
        /// <item><description>The model and thinking level settings are applied step by step. If the call fails, the model may have already been changed, and an overall rollback is not guaranteed. You should call GetAgentSessionModel to query the current configuration before deciding on subsequent operations. After a successful call, you can read the actual effective values from the returned result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetAgentSessionModelRequest
        /// </param>
        /// 
        /// <returns>
        /// SetAgentSessionModelResponse
        /// </returns>
        public SetAgentSessionModelResponse SetAgentSessionModel(SetAgentSessionModelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SetAgentSessionModelWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the model used by a session and optionally configures the thinking level.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Pass the <c>sessionId</c> returned by CreateAgentSession and the <c>Models[].Id</c> returned by ListModels as <c>Params.sessionId</c> and <c>Params.modelId</c>, respectively. The visibility of a model in the model catalog does not mean that the target session supports the model. The final validation is performed by the target session.</description></item>
        /// <item><description><c>modelId</c> is required. When you only modify the model, you can omit <c>thinkingLevel</c>. For more information about how to configure the thinking level, see the supplementary description of request parameters.</description></item>
        /// <item><description>This operation only modifies the target session and does not modify the global default model of the agent or account. The session may deny configuration modifications during execution, and switching during runtime is not guaranteed to be supported.</description></item>
        /// <item><description>The model and thinking level settings are applied step by step. If the call fails, the model may have already been changed, and an overall rollback is not guaranteed. You should call GetAgentSessionModel to query the current configuration before deciding on subsequent operations. After a successful call, you can read the actual effective values from the returned result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetAgentSessionModelRequest
        /// </param>
        /// 
        /// <returns>
        /// SetAgentSessionModelResponse
        /// </returns>
        public async Task<SetAgentSessionModelResponse> SetAgentSessionModelAsync(SetAgentSessionModelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SetAgentSessionModelWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the agent and cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// <item><description><c>Tools</c> is updated according to the rules below. If <c>Skills</c> or <c>KnowledgeBases</c> is not passed, the original value is retained. If a non-empty array is passed, it replaces the original value entirely. If an empty array is passed, the corresponding binding is removed. Other optional fields retain their original values if not passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentResponse
        /// </returns>
        public UpdateAgentResponse UpdateAgentWithOptions(UpdateAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedVersion))
            {
                body["ExpectedVersion"] = request.ExpectedVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBases))
            {
                body["KnowledgeBases"] = request.KnowledgeBases;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["Skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SystemPrompt))
            {
                body["SystemPrompt"] = request.SystemPrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tools))
            {
                body["Tools"] = request.Tools;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the agent and cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// <item><description><c>Tools</c> is updated according to the rules below. If <c>Skills</c> or <c>KnowledgeBases</c> is not passed, the original value is retained. If a non-empty array is passed, it replaces the original value entirely. If an empty array is passed, the corresponding binding is removed. Other optional fields retain their original values if not passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAgentRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentResponse
        /// </returns>
        public async Task<UpdateAgentResponse> UpdateAgentWithOptionsAsync(UpdateAgentRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedVersion))
            {
                body["ExpectedVersion"] = request.ExpectedVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBases))
            {
                body["KnowledgeBases"] = request.KnowledgeBases;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skills))
            {
                body["Skills"] = request.Skills;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SystemPrompt))
            {
                body["SystemPrompt"] = request.SystemPrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tools))
            {
                body["Tools"] = request.Tools;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAgent",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the agent and cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// <item><description><c>Tools</c> is updated according to the rules below. If <c>Skills</c> or <c>KnowledgeBases</c> is not passed, the original value is retained. If a non-empty array is passed, it replaces the original value entirely. If an empty array is passed, the corresponding binding is removed. Other optional fields retain their original values if not passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentResponse
        /// </returns>
        public UpdateAgentResponse UpdateAgent(UpdateAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateAgentWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of an agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the agent and cannot be modified after creation.</description></item>
        /// <item><description>Each agent can be bound to only one knowledge base.</description></item>
        /// <item><description><c>Tools</c> is updated according to the rules below. If <c>Skills</c> or <c>KnowledgeBases</c> is not passed, the original value is retained. If a non-empty array is passed, it replaces the original value entirely. If an empty array is passed, the corresponding binding is removed. Other optional fields retain their original values if not passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAgentResponse
        /// </returns>
        public async Task<UpdateAgentResponse> UpdateAgentAsync(UpdateAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateAgentWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates dashboard metadata or creates a new version based on source code or a partial patch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports two types of updates. Both types are protected by the <c>ExpectedRevision</c> optimistic concurrency lock:<list type="bullet">
        /// <item><description><b>Metadata-only update</b>: Pass only <c>Name</c>, <c>Title</c>, or <c>Description</c>. At least one parameter is required. This update does not create a new version or change the currently published version number. You cannot pass <c>FilterValues</c> or <c>CommitMessage</c> alone.</description></item>
        /// <item><description><b>Content version update</b>: Pass <c>Source</c>, <c>SourceUploadId</c>, or <c>Patch</c>. Choose one of these parameters. You can also pass it with <c>Name</c>, <c>Title</c>, <c>Description</c>, <c>FilterValues</c>, or <c>CommitMessage</c>. After the server performs static compilation and security validation, a new version is created. The <c>Version</c> and the latest <c>Revision</c> are returned. The <c>Patch</c> parameter is limited to 64 KiB and only allows partial merging of <c>meta</c>, <c>filters</c>, and <c>queries</c>. Direct modification of HTML is not supported.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions for the dashboard. If you do not have the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>An optimistic concurrency conflict returns a <c>409 Conflict.ResourceVersion</c> error. Call <c>GetDashboard</c> again to obtain the latest <c>Revision</c> and then retry.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDashboardResponse
        /// </returns>
        public UpdateDashboardResponse UpdateDashboardWithOptions(UpdateDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommitMessage))
            {
                body["CommitMessage"] = request.CommitMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Patch))
            {
                body["Patch"] = request.Patch;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUploadId))
            {
                body["SourceUploadId"] = request.SourceUploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDashboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates dashboard metadata or creates a new version based on source code or a partial patch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports two types of updates. Both types are protected by the <c>ExpectedRevision</c> optimistic concurrency lock:<list type="bullet">
        /// <item><description><b>Metadata-only update</b>: Pass only <c>Name</c>, <c>Title</c>, or <c>Description</c>. At least one parameter is required. This update does not create a new version or change the currently published version number. You cannot pass <c>FilterValues</c> or <c>CommitMessage</c> alone.</description></item>
        /// <item><description><b>Content version update</b>: Pass <c>Source</c>, <c>SourceUploadId</c>, or <c>Patch</c>. Choose one of these parameters. You can also pass it with <c>Name</c>, <c>Title</c>, <c>Description</c>, <c>FilterValues</c>, or <c>CommitMessage</c>. After the server performs static compilation and security validation, a new version is created. The <c>Version</c> and the latest <c>Revision</c> are returned. The <c>Patch</c> parameter is limited to 64 KiB and only allows partial merging of <c>meta</c>, <c>filters</c>, and <c>queries</c>. Direct modification of HTML is not supported.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions for the dashboard. If you do not have the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>An optimistic concurrency conflict returns a <c>409 Conflict.ResourceVersion</c> error. Call <c>GetDashboard</c> again to obtain the latest <c>Revision</c> and then retry.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDashboardResponse
        /// </returns>
        public async Task<UpdateDashboardResponse> UpdateDashboardWithOptionsAsync(UpdateDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommitMessage))
            {
                body["CommitMessage"] = request.CommitMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardId))
            {
                body["DashboardId"] = request.DashboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedRevision))
            {
                body["ExpectedRevision"] = request.ExpectedRevision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterValues))
            {
                body["FilterValues"] = request.FilterValues;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Patch))
            {
                body["Patch"] = request.Patch;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                body["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUploadId))
            {
                body["SourceUploadId"] = request.SourceUploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDashboard",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDashboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates dashboard metadata or creates a new version based on source code or a partial patch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports two types of updates. Both types are protected by the <c>ExpectedRevision</c> optimistic concurrency lock:<list type="bullet">
        /// <item><description><b>Metadata-only update</b>: Pass only <c>Name</c>, <c>Title</c>, or <c>Description</c>. At least one parameter is required. This update does not create a new version or change the currently published version number. You cannot pass <c>FilterValues</c> or <c>CommitMessage</c> alone.</description></item>
        /// <item><description><b>Content version update</b>: Pass <c>Source</c>, <c>SourceUploadId</c>, or <c>Patch</c>. Choose one of these parameters. You can also pass it with <c>Name</c>, <c>Title</c>, <c>Description</c>, <c>FilterValues</c>, or <c>CommitMessage</c>. After the server performs static compilation and security validation, a new version is created. The <c>Version</c> and the latest <c>Revision</c> are returned. The <c>Patch</c> parameter is limited to 64 KiB and only allows partial merging of <c>meta</c>, <c>filters</c>, and <c>queries</c>. Direct modification of HTML is not supported.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions for the dashboard. If you do not have the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>An optimistic concurrency conflict returns a <c>409 Conflict.ResourceVersion</c> error. Call <c>GetDashboard</c> again to obtain the latest <c>Revision</c> and then retry.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDashboardResponse
        /// </returns>
        public UpdateDashboardResponse UpdateDashboard(UpdateDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateDashboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates dashboard metadata or creates a new version based on source code or a partial patch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports two types of updates. Both types are protected by the <c>ExpectedRevision</c> optimistic concurrency lock:<list type="bullet">
        /// <item><description><b>Metadata-only update</b>: Pass only <c>Name</c>, <c>Title</c>, or <c>Description</c>. At least one parameter is required. This update does not create a new version or change the currently published version number. You cannot pass <c>FilterValues</c> or <c>CommitMessage</c> alone.</description></item>
        /// <item><description><b>Content version update</b>: Pass <c>Source</c>, <c>SourceUploadId</c>, or <c>Patch</c>. Choose one of these parameters. You can also pass it with <c>Name</c>, <c>Title</c>, <c>Description</c>, <c>FilterValues</c>, or <c>CommitMessage</c>. After the server performs static compilation and security validation, a new version is created. The <c>Version</c> and the latest <c>Revision</c> are returned. The <c>Patch</c> parameter is limited to 64 KiB and only allows partial merging of <c>meta</c>, <c>filters</c>, and <c>queries</c>. Direct modification of HTML is not supported.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Requires <c>OWNER</c> or <c>EDIT</c> permissions for the dashboard. If you do not have the required permissions, a <c>403 Forbidden.Dashboard</c> error is returned.</description></item>
        /// <item><description>An optimistic concurrency conflict returns a <c>409 Conflict.ResourceVersion</c> error. Call <c>GetDashboard</c> again to obtain the latest <c>Revision</c> and then retry.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDashboardResponse
        /// </returns>
        public async Task<UpdateDashboardResponse> UpdateDashboardAsync(UpdateDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateDashboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Update rules:<list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the skill and cannot be modified.</description></item>
        /// <item><description>The caller must be the creator of the skill or the root account of the tenant that has permissions to manage the tenant-level skill.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Replacement rules:<list type="bullet">
        /// <item><description>If <c>Description</c> and <c>Visibility</c> are omitted, their original values are retained. Passing <c>null</c> is treated as omission and cannot be used to clear the original values.</description></item>
        /// <item><description><c>Metadata</c> is replaced as a whole, not merged incrementally. If <c>Metadata</c> is omitted, the original content is retained. If it is passed, old fields not included in the new object are deleted.</description></item>
        /// <item><description>When modifying only <c>Description</c> or <c>Visibility</c>, do not pass <c>Metadata</c> or an empty object <c>{}</c>. An empty object replaces the original metadata with an empty object.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description>When replacing the body or bundle, you must choose exactly one of <c>skillMd</c>, <c>transitId</c>, or <c>bundleUrl</c>.</description></item>
        /// <item><description>For the field formats of the three sources, the Transit upload confirmation process, and the <c>bundleUrl</c> restrictions, refer to CreateSkill. Pass the selected source in <c>UpdateSkill.Metadata</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSkillResponse
        /// </returns>
        public UpdateSkillResponse UpdateSkillWithOptions(UpdateSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedVersion))
            {
                body["ExpectedVersion"] = request.ExpectedVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metadata))
            {
                body["Metadata"] = request.Metadata;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSkillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Update rules:<list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the skill and cannot be modified.</description></item>
        /// <item><description>The caller must be the creator of the skill or the root account of the tenant that has permissions to manage the tenant-level skill.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Replacement rules:<list type="bullet">
        /// <item><description>If <c>Description</c> and <c>Visibility</c> are omitted, their original values are retained. Passing <c>null</c> is treated as omission and cannot be used to clear the original values.</description></item>
        /// <item><description><c>Metadata</c> is replaced as a whole, not merged incrementally. If <c>Metadata</c> is omitted, the original content is retained. If it is passed, old fields not included in the new object are deleted.</description></item>
        /// <item><description>When modifying only <c>Description</c> or <c>Visibility</c>, do not pass <c>Metadata</c> or an empty object <c>{}</c>. An empty object replaces the original metadata with an empty object.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description>When replacing the body or bundle, you must choose exactly one of <c>skillMd</c>, <c>transitId</c>, or <c>bundleUrl</c>.</description></item>
        /// <item><description>For the field formats of the three sources, the Transit upload confirmation process, and the <c>bundleUrl</c> restrictions, refer to CreateSkill. Pass the selected source in <c>UpdateSkill.Metadata</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSkillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSkillResponse
        /// </returns>
        public async Task<UpdateSkillResponse> UpdateSkillWithOptionsAsync(UpdateSkillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["DisplayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedVersion))
            {
                body["ExpectedVersion"] = request.ExpectedVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metadata))
            {
                body["Metadata"] = request.Metadata;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Visibility))
            {
                body["Visibility"] = request.Visibility;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSkill",
                Version = "2026-07-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSkillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Update rules:<list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the skill and cannot be modified.</description></item>
        /// <item><description>The caller must be the creator of the skill or the root account of the tenant that has permissions to manage the tenant-level skill.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Replacement rules:<list type="bullet">
        /// <item><description>If <c>Description</c> and <c>Visibility</c> are omitted, their original values are retained. Passing <c>null</c> is treated as omission and cannot be used to clear the original values.</description></item>
        /// <item><description><c>Metadata</c> is replaced as a whole, not merged incrementally. If <c>Metadata</c> is omitted, the original content is retained. If it is passed, old fields not included in the new object are deleted.</description></item>
        /// <item><description>When modifying only <c>Description</c> or <c>Visibility</c>, do not pass <c>Metadata</c> or an empty object <c>{}</c>. An empty object replaces the original metadata with an empty object.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description>When replacing the body or bundle, you must choose exactly one of <c>skillMd</c>, <c>transitId</c>, or <c>bundleUrl</c>.</description></item>
        /// <item><description>For the field formats of the three sources, the Transit upload confirmation process, and the <c>bundleUrl</c> restrictions, refer to CreateSkill. Pass the selected source in <c>UpdateSkill.Metadata</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSkillResponse
        /// </returns>
        public UpdateSkillResponse UpdateSkill(UpdateSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSkillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a skill.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Update rules:<list type="bullet">
        /// <item><description><c>Name</c> is used only to locate the skill and cannot be modified.</description></item>
        /// <item><description>The caller must be the creator of the skill or the root account of the tenant that has permissions to manage the tenant-level skill.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Replacement rules:<list type="bullet">
        /// <item><description>If <c>Description</c> and <c>Visibility</c> are omitted, their original values are retained. Passing <c>null</c> is treated as omission and cannot be used to clear the original values.</description></item>
        /// <item><description><c>Metadata</c> is replaced as a whole, not merged incrementally. If <c>Metadata</c> is omitted, the original content is retained. If it is passed, old fields not included in the new object are deleted.</description></item>
        /// <item><description>When modifying only <c>Description</c> or <c>Visibility</c>, do not pass <c>Metadata</c> or an empty object <c>{}</c>. An empty object replaces the original metadata with an empty object.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Content sources:<list type="bullet">
        /// <item><description>When replacing the body or bundle, you must choose exactly one of <c>skillMd</c>, <c>transitId</c>, or <c>bundleUrl</c>.</description></item>
        /// <item><description>For the field formats of the three sources, the Transit upload confirmation process, and the <c>bundleUrl</c> restrictions, refer to CreateSkill. Pass the selected source in <c>UpdateSkill.Metadata</c>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSkillRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSkillResponse
        /// </returns>
        public async Task<UpdateSkillResponse> UpdateSkillAsync(UpdateSkillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSkillWithOptionsAsync(request, runtime);
        }

    }
}
