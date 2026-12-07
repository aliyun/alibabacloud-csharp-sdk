// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.AgentHITLData20260810.Models;

namespace AlibabaCloud.SDK.AgentHITLData20260810
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "AgentHITLData";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "";
            CheckConfig(config);
            this._endpoint = GetEndpoint("agenthitldata", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Queries the details of an approval ticket by approval ticket ID, including the action plan, risk summary, approval status, assigned approvers, and actual processing records. You can obtain the approval ticket ID by calling ListApprovals.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetApprovalRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApprovalResponse
        /// </returns>
        public GetApprovalResponse GetApprovalWithOptions(GetApprovalRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApprovalReqId))
            {
                query["ApprovalReqId"] = request.ApprovalReqId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApproval",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApprovalResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an approval ticket by approval ticket ID, including the action plan, risk summary, approval status, assigned approvers, and actual processing records. You can obtain the approval ticket ID by calling ListApprovals.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetApprovalRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApprovalResponse
        /// </returns>
        public async Task<GetApprovalResponse> GetApprovalWithOptionsAsync(GetApprovalRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApprovalReqId))
            {
                query["ApprovalReqId"] = request.ApprovalReqId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApproval",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApprovalResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an approval ticket by approval ticket ID, including the action plan, risk summary, approval status, assigned approvers, and actual processing records. You can obtain the approval ticket ID by calling ListApprovals.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetApprovalRequest
        /// </param>
        /// 
        /// <returns>
        /// GetApprovalResponse
        /// </returns>
        public GetApprovalResponse GetApproval(GetApprovalRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetApprovalWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an approval ticket by approval ticket ID, including the action plan, risk summary, approval status, assigned approvers, and actual processing records. You can obtain the approval ticket ID by calling ListApprovals.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetApprovalRequest
        /// </param>
        /// 
        /// <returns>
        /// GetApprovalResponse
        /// </returns>
        public async Task<GetApprovalResponse> GetApprovalAsync(GetApprovalRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetApprovalWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries approval summaries by view with paging and supports filtering by approval status. You can invoke GetApprovalDetail with the returned approval ID to view the operation plan and approver information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApprovalsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListApprovalsResponse
        /// </returns>
        public ListApprovalsResponse ListApprovalsWithOptions(ListApprovalsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusFilter))
            {
                query["StatusFilter"] = request.StatusFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewType))
            {
                query["ViewType"] = request.ViewType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListApprovals",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListApprovalsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries approval summaries by view with paging and supports filtering by approval status. You can invoke GetApprovalDetail with the returned approval ID to view the operation plan and approver information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApprovalsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListApprovalsResponse
        /// </returns>
        public async Task<ListApprovalsResponse> ListApprovalsWithOptionsAsync(ListApprovalsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusFilter))
            {
                query["StatusFilter"] = request.StatusFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewType))
            {
                query["ViewType"] = request.ViewType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListApprovals",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListApprovalsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries approval summaries by view with paging and supports filtering by approval status. You can invoke GetApprovalDetail with the returned approval ID to view the operation plan and approver information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApprovalsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListApprovalsResponse
        /// </returns>
        public ListApprovalsResponse ListApprovals(ListApprovalsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListApprovalsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries approval summaries by view with paging and supports filtering by approval status. You can invoke GetApprovalDetail with the returned approval ID to view the operation plan and approver information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApprovalsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListApprovalsResponse
        /// </returns>
        public async Task<ListApprovalsResponse> ListApprovalsAsync(ListApprovalsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListApprovalsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Approves, rejects, or recalls a pending approval request and returns the updated status. You can call GetApprovalDetail to view the operation plan, current status, and designated approvers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ProcessApprovalRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ProcessApprovalResponse
        /// </returns>
        public ProcessApprovalResponse ProcessApprovalWithOptions(ProcessApprovalRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApprovalReqId))
            {
                query["ApprovalReqId"] = request.ApprovalReqId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Decision))
            {
                query["Decision"] = request.Decision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ProcessApproval",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ProcessApprovalResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Approves, rejects, or recalls a pending approval request and returns the updated status. You can call GetApprovalDetail to view the operation plan, current status, and designated approvers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ProcessApprovalRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ProcessApprovalResponse
        /// </returns>
        public async Task<ProcessApprovalResponse> ProcessApprovalWithOptionsAsync(ProcessApprovalRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApprovalReqId))
            {
                query["ApprovalReqId"] = request.ApprovalReqId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Decision))
            {
                query["Decision"] = request.Decision;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ProcessApproval",
                Version = "2026-08-10",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ProcessApprovalResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Approves, rejects, or recalls a pending approval request and returns the updated status. You can call GetApprovalDetail to view the operation plan, current status, and designated approvers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ProcessApprovalRequest
        /// </param>
        /// 
        /// <returns>
        /// ProcessApprovalResponse
        /// </returns>
        public ProcessApprovalResponse ProcessApproval(ProcessApprovalRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ProcessApprovalWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Approves, rejects, or recalls a pending approval request and returns the updated status. You can call GetApprovalDetail to view the operation plan, current status, and designated approvers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ProcessApprovalRequest
        /// </param>
        /// 
        /// <returns>
        /// ProcessApprovalResponse
        /// </returns>
        public async Task<ProcessApprovalResponse> ProcessApprovalAsync(ProcessApprovalRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ProcessApprovalWithOptionsAsync(request, runtime);
        }

    }
}
