// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.ThirdswAicall20251127.Models;

namespace AlibabaCloud.SDK.ThirdswAicall20251127
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "ThirdswAicall";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "";
            CheckConfig(config);
            this._endpoint = GetEndpoint("thirdswaicall", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>发起实时外呼</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateCallOutboundInstantRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateCallOutboundInstantResponse
        /// </returns>
        public CreateCallOutboundInstantResponse CreateCallOutboundInstantWithOptions(CreateCallOutboundInstantRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CalledNumber))
            {
                body["CalledNumber"] = request.CalledNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerNumber))
            {
                body["CallerNumber"] = request.CallerNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerLineCode))
            {
                body["CustomerLineCode"] = request.CustomerLineCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EncryptCall))
            {
                body["EncryptCall"] = request.EncryptCall;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutBizId))
            {
                body["OutBizId"] = request.OutBizId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptVariables))
            {
                body["PromptVariables"] = request.PromptVariables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateCallOutboundInstant",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateCallOutboundInstantResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发起实时外呼</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateCallOutboundInstantRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateCallOutboundInstantResponse
        /// </returns>
        public async Task<CreateCallOutboundInstantResponse> CreateCallOutboundInstantWithOptionsAsync(CreateCallOutboundInstantRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CalledNumber))
            {
                body["CalledNumber"] = request.CalledNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerNumber))
            {
                body["CallerNumber"] = request.CallerNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerLineCode))
            {
                body["CustomerLineCode"] = request.CustomerLineCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EncryptCall))
            {
                body["EncryptCall"] = request.EncryptCall;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutBizId))
            {
                body["OutBizId"] = request.OutBizId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptVariables))
            {
                body["PromptVariables"] = request.PromptVariables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateCallOutboundInstant",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateCallOutboundInstantResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发起实时外呼</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateCallOutboundInstantRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateCallOutboundInstantResponse
        /// </returns>
        public CreateCallOutboundInstantResponse CreateCallOutboundInstant(CreateCallOutboundInstantRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateCallOutboundInstantWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发起实时外呼</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateCallOutboundInstantRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateCallOutboundInstantResponse
        /// </returns>
        public async Task<CreateCallOutboundInstantResponse> CreateCallOutboundInstantAsync(CreateCallOutboundInstantRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateCallOutboundInstantWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前任务的并发数</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryTaskConcurrencyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTaskConcurrencyResponse
        /// </returns>
        public QueryTaskConcurrencyResponse QueryTaskConcurrencyWithOptions(QueryTaskConcurrencyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplicationCode))
            {
                body["ApplicationCode"] = request.ApplicationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTaskConcurrency",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTaskConcurrencyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前任务的并发数</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryTaskConcurrencyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTaskConcurrencyResponse
        /// </returns>
        public async Task<QueryTaskConcurrencyResponse> QueryTaskConcurrencyWithOptionsAsync(QueryTaskConcurrencyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplicationCode))
            {
                body["ApplicationCode"] = request.ApplicationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTaskConcurrency",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTaskConcurrencyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前任务的并发数</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryTaskConcurrencyRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTaskConcurrencyResponse
        /// </returns>
        public QueryTaskConcurrencyResponse QueryTaskConcurrency(QueryTaskConcurrencyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryTaskConcurrencyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前任务的并发数</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryTaskConcurrencyRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTaskConcurrencyResponse
        /// </returns>
        public async Task<QueryTaskConcurrencyResponse> QueryTaskConcurrencyAsync(QueryTaskConcurrencyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryTaskConcurrencyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>外呼任务通话列表查询</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ReadOutboundTaskCallListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReadOutboundTaskCallListResponse
        /// </returns>
        public ReadOutboundTaskCallListResponse ReadOutboundTaskCallListWithOptions(ReadOutboundTaskCallListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ReadOutboundTaskCallListShrinkRequest request = new ReadOutboundTaskCallListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.DisplayStatusList))
            {
                request.DisplayStatusListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.DisplayStatusList, "DisplayStatusList", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.DurationRangeList))
            {
                request.DurationRangeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.DurationRangeList, "DurationRangeList", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.LabelTags))
            {
                request.LabelTagsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.LabelTags, "LabelTags", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StructuredLabelTags))
            {
                request.StructuredLabelTagsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StructuredLabelTags, "StructuredLabelTags", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.UnconnectedReasonList))
            {
                request.UnconnectedReasonListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.UnconnectedReasonList, "UnconnectedReasonList", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallEndTimeBegin))
            {
                body["CallEndTimeBegin"] = request.CallEndTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallEndTimeEnd))
            {
                body["CallEndTimeEnd"] = request.CallEndTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallId))
            {
                body["CallId"] = request.CallId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStartTimeBegin))
            {
                body["CallStartTimeBegin"] = request.CallStartTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStartTimeEnd))
            {
                body["CallStartTimeEnd"] = request.CallStartTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Current))
            {
                body["Current"] = request.Current;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerNameOrPhone))
            {
                body["CustomerNameOrPhone"] = request.CustomerNameOrPhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayStatusListShrink))
            {
                body["DisplayStatusList"] = request.DisplayStatusListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationRangeListShrink))
            {
                body["DurationRangeList"] = request.DurationRangeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelTagsShrink))
            {
                body["LabelTags"] = request.LabelTagsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                body["Size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StructuredLabelTagsShrink))
            {
                body["StructuredLabelTags"] = request.StructuredLabelTagsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnconnectedReasonListShrink))
            {
                body["UnconnectedReasonList"] = request.UnconnectedReasonListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserId))
            {
                body["UserId"] = request.UserId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReadOutboundTaskCallList",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReadOutboundTaskCallListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>外呼任务通话列表查询</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ReadOutboundTaskCallListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReadOutboundTaskCallListResponse
        /// </returns>
        public async Task<ReadOutboundTaskCallListResponse> ReadOutboundTaskCallListWithOptionsAsync(ReadOutboundTaskCallListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ReadOutboundTaskCallListShrinkRequest request = new ReadOutboundTaskCallListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.DisplayStatusList))
            {
                request.DisplayStatusListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.DisplayStatusList, "DisplayStatusList", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.DurationRangeList))
            {
                request.DurationRangeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.DurationRangeList, "DurationRangeList", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.LabelTags))
            {
                request.LabelTagsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.LabelTags, "LabelTags", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StructuredLabelTags))
            {
                request.StructuredLabelTagsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StructuredLabelTags, "StructuredLabelTags", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.UnconnectedReasonList))
            {
                request.UnconnectedReasonListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.UnconnectedReasonList, "UnconnectedReasonList", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallEndTimeBegin))
            {
                body["CallEndTimeBegin"] = request.CallEndTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallEndTimeEnd))
            {
                body["CallEndTimeEnd"] = request.CallEndTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallId))
            {
                body["CallId"] = request.CallId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStartTimeBegin))
            {
                body["CallStartTimeBegin"] = request.CallStartTimeBegin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStartTimeEnd))
            {
                body["CallStartTimeEnd"] = request.CallStartTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerUacAccountId))
            {
                body["CallerUacAccountId"] = request.CallerUacAccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Current))
            {
                body["Current"] = request.Current;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceCode))
            {
                body["CurrentWorkspaceCode"] = request.CurrentWorkspaceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentWorkspaceId))
            {
                body["CurrentWorkspaceId"] = request.CurrentWorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerNameOrPhone))
            {
                body["CustomerNameOrPhone"] = request.CustomerNameOrPhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayStatusListShrink))
            {
                body["DisplayStatusList"] = request.DisplayStatusListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationRangeListShrink))
            {
                body["DurationRangeList"] = request.DurationRangeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelTagsShrink))
            {
                body["LabelTags"] = request.LabelTagsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                body["Size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StructuredLabelTagsShrink))
            {
                body["StructuredLabelTags"] = request.StructuredLabelTagsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnconnectedReasonListShrink))
            {
                body["UnconnectedReasonList"] = request.UnconnectedReasonListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserId))
            {
                body["UserId"] = request.UserId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReadOutboundTaskCallList",
                Version = "2025-11-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReadOutboundTaskCallListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>外呼任务通话列表查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReadOutboundTaskCallListRequest
        /// </param>
        /// 
        /// <returns>
        /// ReadOutboundTaskCallListResponse
        /// </returns>
        public ReadOutboundTaskCallListResponse ReadOutboundTaskCallList(ReadOutboundTaskCallListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReadOutboundTaskCallListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>外呼任务通话列表查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReadOutboundTaskCallListRequest
        /// </param>
        /// 
        /// <returns>
        /// ReadOutboundTaskCallListResponse
        /// </returns>
        public async Task<ReadOutboundTaskCallListResponse> ReadOutboundTaskCallListAsync(ReadOutboundTaskCallListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReadOutboundTaskCallListWithOptionsAsync(request, runtime);
        }

    }
}
