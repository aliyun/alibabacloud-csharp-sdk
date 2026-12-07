// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Ons20190214.Models;

namespace AlibabaCloud.SDK.Ons20190214
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Ons";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-northeast-2-pop", "ons.ap-northeast-1.aliyuncs.com"},
                {"cn-beijing-finance-1", "ons.aliyuncs.com"},
                {"cn-beijing-finance-pop", "ons.aliyuncs.com"},
                {"cn-beijing-gov-1", "ons.aliyuncs.com"},
                {"cn-beijing-nu16-b01", "ons.aliyuncs.com"},
                {"cn-edge-1", "ons.aliyuncs.com"},
                {"cn-fujian", "ons.aliyuncs.com"},
                {"cn-haidian-cm12-c01", "ons.aliyuncs.com"},
                {"cn-hangzhou-bj-b01", "ons.aliyuncs.com"},
                {"cn-hangzhou-internal-prod-1", "ons.aliyuncs.com"},
                {"cn-hangzhou-internal-test-1", "ons.aliyuncs.com"},
                {"cn-hangzhou-internal-test-2", "ons.aliyuncs.com"},
                {"cn-hangzhou-internal-test-3", "ons.aliyuncs.com"},
                {"cn-hangzhou-test-306", "ons.aliyuncs.com"},
                {"cn-hongkong-finance-pop", "ons.aliyuncs.com"},
                {"cn-qingdao-nebula", "ons.aliyuncs.com"},
                {"cn-shanghai-et15-b01", "ons.aliyuncs.com"},
                {"cn-shanghai-et2-b01", "ons.aliyuncs.com"},
                {"cn-shanghai-inner", "ons.aliyuncs.com"},
                {"cn-shanghai-internal-test-1", "ons.aliyuncs.com"},
                {"cn-shenzhen-inner", "ons.aliyuncs.com"},
                {"cn-shenzhen-st4-d01", "ons.aliyuncs.com"},
                {"cn-shenzhen-su18-b01", "ons.aliyuncs.com"},
                {"cn-wuhan", "ons.aliyuncs.com"},
                {"cn-yushanfang", "ons.aliyuncs.com"},
                {"cn-zhangbei-na61-b01", "ons.aliyuncs.com"},
                {"cn-zhangjiakou-na62-a01", "ons.aliyuncs.com"},
                {"cn-zhengzhou-nebula-1", "ons.aliyuncs.com"},
                {"eu-west-1-oxs", "ons.ap-northeast-1.aliyuncs.com"},
                {"rus-west-1-pop", "ons.ap-northeast-1.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("ons", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Queries the tags bound to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice>
        /// When you call the <b>ListTagResources</b> operation, you must specify at least one of the tag key <b>Tag.N.Key</b> and the resource ID <b>ResourceId.N</b>. You can query all tags of a resource, or query tag values and the resources bound to the tags based on a specified tag key.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the tag key <b>Tag.N.Key</b>, you can query the tag value <b>Tag.N.Value</b> and the resource ID <b>ResourceId.N</b> bound to the tag.</description></item>
        /// <item><description>If you specify the resource ID <b>ResourceId.N</b>, you can query all tag information of the specified resource, including the tag key <b>Tag.N.Key</b> and the tag value <b>Tag.N.Value</b>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public ListTagResourcesResponse ListTagResourcesWithOptions(ListTagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the tags bound to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice>
        /// When you call the <b>ListTagResources</b> operation, you must specify at least one of the tag key <b>Tag.N.Key</b> and the resource ID <b>ResourceId.N</b>. You can query all tags of a resource, or query tag values and the resources bound to the tags based on a specified tag key.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the tag key <b>Tag.N.Key</b>, you can query the tag value <b>Tag.N.Value</b> and the resource ID <b>ResourceId.N</b> bound to the tag.</description></item>
        /// <item><description>If you specify the resource ID <b>ResourceId.N</b>, you can query all tag information of the specified resource, including the tag key <b>Tag.N.Key</b> and the tag value <b>Tag.N.Value</b>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagResourcesResponse
        /// </returns>
        public async Task<ListTagResourcesResponse> ListTagResourcesWithOptionsAsync(ListTagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the tags bound to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice>
        /// When you call the <b>ListTagResources</b> operation, you must specify at least one of the tag key <b>Tag.N.Key</b> and the resource ID <b>ResourceId.N</b>. You can query all tags of a resource, or query tag values and the resources bound to the tags based on a specified tag key.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the tag key <b>Tag.N.Key</b>, you can query the tag value <b>Tag.N.Value</b> and the resource ID <b>ResourceId.N</b> bound to the tag.</description></item>
        /// <item><description>If you specify the resource ID <b>ResourceId.N</b>, you can query all tag information of the specified resource, including the tag key <b>Tag.N.Key</b> and the tag value <b>Tag.N.Value</b>.</description></item>
        /// </list>
        /// </description>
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
            return ListTagResourcesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the tags bound to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice>
        /// When you call the <b>ListTagResources</b> operation, you must specify at least one of the tag key <b>Tag.N.Key</b> and the resource ID <b>ResourceId.N</b>. You can query all tags of a resource, or query tag values and the resources bound to the tags based on a specified tag key.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the tag key <b>Tag.N.Key</b>, you can query the tag value <b>Tag.N.Value</b> and the resource ID <b>ResourceId.N</b> bound to the tag.</description></item>
        /// <item><description>If you specify the resource ID <b>ResourceId.N</b>, you can query all tag information of the specified resource, including the tag key <b>Tag.N.Key</b> and the tag value <b>Tag.N.Value</b>.</description></item>
        /// </list>
        /// </description>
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
            return await ListTagResourcesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption backlog of a specified group ID, including the current number of backlogged messages and the consumption delay time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in the core data links for message sending and receiving. Otherwise, risks may occur in the links. You can query the message consumption backlog when you need to monitor the consumption progress of a group ID in a production environment. This helps you roughly estimate the message consumption and delay. You can query the message consumption backlog of all topics to which the group ID subscribes, as well as the message consumption backlog of each topic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerAccumulateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerAccumulateResponse
        /// </returns>
        public OnsConsumerAccumulateResponse OnsConsumerAccumulateWithOptions(OnsConsumerAccumulateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Detail))
            {
                query["Detail"] = request.Detail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerAccumulate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerAccumulateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption backlog of a specified group ID, including the current number of backlogged messages and the consumption delay time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in the core data links for message sending and receiving. Otherwise, risks may occur in the links. You can query the message consumption backlog when you need to monitor the consumption progress of a group ID in a production environment. This helps you roughly estimate the message consumption and delay. You can query the message consumption backlog of all topics to which the group ID subscribes, as well as the message consumption backlog of each topic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerAccumulateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerAccumulateResponse
        /// </returns>
        public async Task<OnsConsumerAccumulateResponse> OnsConsumerAccumulateWithOptionsAsync(OnsConsumerAccumulateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Detail))
            {
                query["Detail"] = request.Detail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerAccumulate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerAccumulateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption backlog of a specified group ID, including the current number of backlogged messages and the consumption delay time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in the core data links for message sending and receiving. Otherwise, risks may occur in the links. You can query the message consumption backlog when you need to monitor the consumption progress of a group ID in a production environment. This helps you roughly estimate the message consumption and delay. You can query the message consumption backlog of all topics to which the group ID subscribes, as well as the message consumption backlog of each topic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerAccumulateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerAccumulateResponse
        /// </returns>
        public OnsConsumerAccumulateResponse OnsConsumerAccumulate(OnsConsumerAccumulateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsConsumerAccumulateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption backlog of a specified group ID, including the current number of backlogged messages and the consumption delay time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in the core data links for message sending and receiving. Otherwise, risks may occur in the links. You can query the message consumption backlog when you need to monitor the consumption progress of a group ID in a production environment. This helps you roughly estimate the message consumption and delay. You can query the message consumption backlog of all topics to which the group ID subscribes, as well as the message consumption backlog of each topic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerAccumulateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerAccumulateResponse
        /// </returns>
        public async Task<OnsConsumerAccumulateResponse> OnsConsumerAccumulateAsync(OnsConsumerAccumulateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsConsumerAccumulateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the connection status of current clients under a specified group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management links. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.
        /// This operation is typically used to obtain the connection information of clients under a specified group ID when consumption exceptions occur. You can view the consumer status to preliminarily diagnose the cause.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerGetConnectionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerGetConnectionResponse
        /// </returns>
        public OnsConsumerGetConnectionResponse OnsConsumerGetConnectionWithOptions(OnsConsumerGetConnectionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerGetConnection",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerGetConnectionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the connection status of current clients under a specified group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management links. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.
        /// This operation is typically used to obtain the connection information of clients under a specified group ID when consumption exceptions occur. You can view the consumer status to preliminarily diagnose the cause.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerGetConnectionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerGetConnectionResponse
        /// </returns>
        public async Task<OnsConsumerGetConnectionResponse> OnsConsumerGetConnectionWithOptionsAsync(OnsConsumerGetConnectionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerGetConnection",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerGetConnectionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the connection status of current clients under a specified group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management links. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.
        /// This operation is typically used to obtain the connection information of clients under a specified group ID when consumption exceptions occur. You can view the consumer status to preliminarily diagnose the cause.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerGetConnectionRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerGetConnectionResponse
        /// </returns>
        public OnsConsumerGetConnectionResponse OnsConsumerGetConnection(OnsConsumerGetConnectionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsConsumerGetConnectionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the connection status of current clients under a specified group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management links. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.
        /// This operation is typically used to obtain the connection information of clients under a specified group ID when consumption exceptions occur. You can view the consumer status to preliminarily diagnose the cause.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerGetConnectionRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerGetConnectionResponse
        /// </returns>
        public async Task<OnsConsumerGetConnectionResponse> OnsConsumerGetConnectionAsync(OnsConsumerGetConnectionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsConsumerGetConnectionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the consumption offset of a specified group ID to a specified timestamp.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. We recommend that you integrate them only into management workflows. Do not rely on OpenAPI operations in core data workflows for message sending and receiving. Otherwise, risks may occur in the workflows.</notice>
        /// This operation is typically used to clear accumulated messages or trace back consumption. The following two clearing methods are available:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Clear all messages.</description></item>
        /// <item><description>Reset the consumption offset to a specified time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerResetOffsetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerResetOffsetResponse
        /// </returns>
        public OnsConsumerResetOffsetResponse OnsConsumerResetOffsetWithOptions(OnsConsumerResetOffsetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResetTimestamp))
            {
                query["ResetTimestamp"] = request.ResetTimestamp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerResetOffset",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerResetOffsetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the consumption offset of a specified group ID to a specified timestamp.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. We recommend that you integrate them only into management workflows. Do not rely on OpenAPI operations in core data workflows for message sending and receiving. Otherwise, risks may occur in the workflows.</notice>
        /// This operation is typically used to clear accumulated messages or trace back consumption. The following two clearing methods are available:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Clear all messages.</description></item>
        /// <item><description>Reset the consumption offset to a specified time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerResetOffsetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerResetOffsetResponse
        /// </returns>
        public async Task<OnsConsumerResetOffsetResponse> OnsConsumerResetOffsetWithOptionsAsync(OnsConsumerResetOffsetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResetTimestamp))
            {
                query["ResetTimestamp"] = request.ResetTimestamp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerResetOffset",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerResetOffsetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the consumption offset of a specified group ID to a specified timestamp.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. We recommend that you integrate them only into management workflows. Do not rely on OpenAPI operations in core data workflows for message sending and receiving. Otherwise, risks may occur in the workflows.</notice>
        /// This operation is typically used to clear accumulated messages or trace back consumption. The following two clearing methods are available:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Clear all messages.</description></item>
        /// <item><description>Reset the consumption offset to a specified time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerResetOffsetRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerResetOffsetResponse
        /// </returns>
        public OnsConsumerResetOffsetResponse OnsConsumerResetOffset(OnsConsumerResetOffsetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsConsumerResetOffsetWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the consumption offset of a specified group ID to a specified timestamp.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. We recommend that you integrate them only into management workflows. Do not rely on OpenAPI operations in core data workflows for message sending and receiving. Otherwise, risks may occur in the workflows.</notice>
        /// This operation is typically used to clear accumulated messages or trace back consumption. The following two clearing methods are available:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Clear all messages.</description></item>
        /// <item><description>Reset the consumption offset to a specified time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerResetOffsetRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerResetOffsetResponse
        /// </returns>
        public async Task<OnsConsumerResetOffsetResponse> OnsConsumerResetOffsetAsync(OnsConsumerResetOffsetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsConsumerResetOffsetWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed status data of a specified group ID, including subscription consistency check, consumption TPS statistics, load balancing status, and consumer connections.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice></para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to troubleshoot consumption exceptions after a rough check of message accumulation and client online status. You can use the returned results to check whether the subscription relationships of the specified group ID are consistent, whether load balancing is normal, and obtain the Jstack information of online clients.</description></item>
        /// <item><description>This operation calls a large number of backend API operations to aggregate data. Therefore, the query speed is slow. Do not call this operation frequently.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerStatusResponse
        /// </returns>
        public OnsConsumerStatusResponse OnsConsumerStatusWithOptions(OnsConsumerStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Detail))
            {
                query["Detail"] = request.Detail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NeedJstack))
            {
                query["NeedJstack"] = request.NeedJstack;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerStatus",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed status data of a specified group ID, including subscription consistency check, consumption TPS statistics, load balancing status, and consumer connections.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice></para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to troubleshoot consumption exceptions after a rough check of message accumulation and client online status. You can use the returned results to check whether the subscription relationships of the specified group ID are consistent, whether load balancing is normal, and obtain the Jstack information of online clients.</description></item>
        /// <item><description>This operation calls a large number of backend API operations to aggregate data. Therefore, the query speed is slow. Do not call this operation frequently.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerStatusResponse
        /// </returns>
        public async Task<OnsConsumerStatusResponse> OnsConsumerStatusWithOptionsAsync(OnsConsumerStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Detail))
            {
                query["Detail"] = request.Detail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NeedJstack))
            {
                query["NeedJstack"] = request.NeedJstack;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerStatus",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed status data of a specified group ID, including subscription consistency check, consumption TPS statistics, load balancing status, and consumer connections.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice></para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to troubleshoot consumption exceptions after a rough check of message accumulation and client online status. You can use the returned results to check whether the subscription relationships of the specified group ID are consistent, whether load balancing is normal, and obtain the Jstack information of online clients.</description></item>
        /// <item><description>This operation calls a large number of backend API operations to aggregate data. Therefore, the query speed is slow. Do not call this operation frequently.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerStatusResponse
        /// </returns>
        public OnsConsumerStatusResponse OnsConsumerStatus(OnsConsumerStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsConsumerStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed status data of a specified group ID, including subscription consistency check, consumption TPS statistics, load balancing status, and consumer connections.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management and control links. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the links.</notice></para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to troubleshoot consumption exceptions after a rough check of message accumulation and client online status. You can use the returned results to check whether the subscription relationships of the specified group ID are consistent, whether load balancing is normal, and obtain the Jstack information of online clients.</description></item>
        /// <item><description>This operation calls a large number of backend API operations to aggregate data. Therefore, the query speed is slow. Do not call this operation frequently.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerStatusResponse
        /// </returns>
        public async Task<OnsConsumerStatusResponse> OnsConsumerStatusAsync(OnsConsumerStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsConsumerStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the resettable time range of a topic, which is the production time of the earliest and latest messages stored in the topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.
        /// You can call this operation to query the time when the earliest and latest messages of a topic are stored on the current server, and the time when the consumer last consumed messages. This operation is generally used to display an overview of the consumption progress and is used together with the <b>OnsConsumerAccumulate</b> operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerTimeSpanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerTimeSpanResponse
        /// </returns>
        public OnsConsumerTimeSpanResponse OnsConsumerTimeSpanWithOptions(OnsConsumerTimeSpanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerTimeSpan",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerTimeSpanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the resettable time range of a topic, which is the production time of the earliest and latest messages stored in the topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.
        /// You can call this operation to query the time when the earliest and latest messages of a topic are stored on the current server, and the time when the consumer last consumed messages. This operation is generally used to display an overview of the consumption progress and is used together with the <b>OnsConsumerAccumulate</b> operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerTimeSpanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerTimeSpanResponse
        /// </returns>
        public async Task<OnsConsumerTimeSpanResponse> OnsConsumerTimeSpanWithOptionsAsync(OnsConsumerTimeSpanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsConsumerTimeSpan",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsConsumerTimeSpanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the resettable time range of a topic, which is the production time of the earliest and latest messages stored in the topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.
        /// You can call this operation to query the time when the earliest and latest messages of a topic are stored on the current server, and the time when the consumer last consumed messages. This operation is generally used to display an overview of the consumption progress and is used together with the <b>OnsConsumerAccumulate</b> operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerTimeSpanRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerTimeSpanResponse
        /// </returns>
        public OnsConsumerTimeSpanResponse OnsConsumerTimeSpan(OnsConsumerTimeSpanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsConsumerTimeSpanWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the resettable time range of a topic, which is the production time of the earliest and latest messages stored in the topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI operations are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.
        /// You can call this operation to query the time when the earliest and latest messages of a topic are stored on the current server, and the time when the consumer last consumed messages. This operation is generally used to display an overview of the consumption progress and is used together with the <b>OnsConsumerAccumulate</b> operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsConsumerTimeSpanRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsConsumerTimeSpanResponse
        /// </returns>
        public async Task<OnsConsumerTimeSpanResponse> OnsConsumerTimeSpanAsync(OnsConsumerTimeSpanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsConsumerTimeSpanWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a specified dead-letter message by message ID, including the storage time, message body, key, and tag.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into the management link. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.
        /// Querying a dead-letter message by message ID is an exact query. You can obtain the message ID required for the query from the SendResult returned after a message is successfully sent, or from a batch query operation. The queried information includes property fields of the dead-letter message, such as the storage time, message body, key, and tag.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageGetByIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageGetByIdResponse
        /// </returns>
        public OnsDLQMessageGetByIdResponse OnsDLQMessageGetByIdWithOptions(OnsDLQMessageGetByIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessageGetById",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessageGetByIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a specified dead-letter message by message ID, including the storage time, message body, key, and tag.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into the management link. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.
        /// Querying a dead-letter message by message ID is an exact query. You can obtain the message ID required for the query from the SendResult returned after a message is successfully sent, or from a batch query operation. The queried information includes property fields of the dead-letter message, such as the storage time, message body, key, and tag.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageGetByIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageGetByIdResponse
        /// </returns>
        public async Task<OnsDLQMessageGetByIdResponse> OnsDLQMessageGetByIdWithOptionsAsync(OnsDLQMessageGetByIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessageGetById",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessageGetByIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a specified dead-letter message by message ID, including the storage time, message body, key, and tag.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into the management link. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.
        /// Querying a dead-letter message by message ID is an exact query. You can obtain the message ID required for the query from the SendResult returned after a message is successfully sent, or from a batch query operation. The queried information includes property fields of the dead-letter message, such as the storage time, message body, key, and tag.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageGetByIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageGetByIdResponse
        /// </returns>
        public OnsDLQMessageGetByIdResponse OnsDLQMessageGetById(OnsDLQMessageGetByIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsDLQMessageGetByIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a specified dead-letter message by message ID, including the storage time, message body, key, and tag.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into the management link. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.
        /// Querying a dead-letter message by message ID is an exact query. You can obtain the message ID required for the query from the SendResult returned after a message is successfully sent, or from a batch query operation. The queried information includes property fields of the dead-letter message, such as the storage time, message body, key, and tag.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageGetByIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageGetByIdResponse
        /// </returns>
        public async Task<OnsDLQMessageGetByIdResponse> OnsDLQMessageGetByIdAsync(OnsDLQMessageGetByIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsDLQMessageGetByIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all dead-letter messages that exist in memory within a specified consumer group during a specified time period by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Querying dead-letter messages by consumer group ID is a range query. Paged query results are displayed to the caller in a paginated manner. This method is applicable only to scenarios where no message ID is specified as a search condition.</description></item>
        /// <item><description>When you query dead-letter messages by consumer group ID, minimize paged query time range. Otherwise, too many messages may be matched, which makes troubleshooting difficult. The call procedure is as follows:<ol>
        /// <item><description>Specify the consumer group ID, start time, end time, and number of messages per page to perform a paginated query. If messages exist, the messages on the first page, total number of pages, and query task ID are returned by default.</description></item>
        /// <item><description>Use paged query task ID returned in the result to retrieve subsequent messages. When you retrieve subsequent messages, specify paged query task ID and the current page number. The start time, end time, and number of messages per page that you specify do not take effect. The parameter values specified in the first query are used by default.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessagePageQueryByGroupIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessagePageQueryByGroupIdResponse
        /// </returns>
        public OnsDLQMessagePageQueryByGroupIdResponse OnsDLQMessagePageQueryByGroupIdWithOptions(OnsDLQMessagePageQueryByGroupIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessagePageQueryByGroupId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessagePageQueryByGroupIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all dead-letter messages that exist in memory within a specified consumer group during a specified time period by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Querying dead-letter messages by consumer group ID is a range query. Paged query results are displayed to the caller in a paginated manner. This method is applicable only to scenarios where no message ID is specified as a search condition.</description></item>
        /// <item><description>When you query dead-letter messages by consumer group ID, minimize paged query time range. Otherwise, too many messages may be matched, which makes troubleshooting difficult. The call procedure is as follows:<ol>
        /// <item><description>Specify the consumer group ID, start time, end time, and number of messages per page to perform a paginated query. If messages exist, the messages on the first page, total number of pages, and query task ID are returned by default.</description></item>
        /// <item><description>Use paged query task ID returned in the result to retrieve subsequent messages. When you retrieve subsequent messages, specify paged query task ID and the current page number. The start time, end time, and number of messages per page that you specify do not take effect. The parameter values specified in the first query are used by default.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessagePageQueryByGroupIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessagePageQueryByGroupIdResponse
        /// </returns>
        public async Task<OnsDLQMessagePageQueryByGroupIdResponse> OnsDLQMessagePageQueryByGroupIdWithOptionsAsync(OnsDLQMessagePageQueryByGroupIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessagePageQueryByGroupId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessagePageQueryByGroupIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all dead-letter messages that exist in memory within a specified consumer group during a specified time period by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Querying dead-letter messages by consumer group ID is a range query. Paged query results are displayed to the caller in a paginated manner. This method is applicable only to scenarios where no message ID is specified as a search condition.</description></item>
        /// <item><description>When you query dead-letter messages by consumer group ID, minimize paged query time range. Otherwise, too many messages may be matched, which makes troubleshooting difficult. The call procedure is as follows:<ol>
        /// <item><description>Specify the consumer group ID, start time, end time, and number of messages per page to perform a paginated query. If messages exist, the messages on the first page, total number of pages, and query task ID are returned by default.</description></item>
        /// <item><description>Use paged query task ID returned in the result to retrieve subsequent messages. When you retrieve subsequent messages, specify paged query task ID and the current page number. The start time, end time, and number of messages per page that you specify do not take effect. The parameter values specified in the first query are used by default.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessagePageQueryByGroupIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessagePageQueryByGroupIdResponse
        /// </returns>
        public OnsDLQMessagePageQueryByGroupIdResponse OnsDLQMessagePageQueryByGroupId(OnsDLQMessagePageQueryByGroupIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsDLQMessagePageQueryByGroupIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all dead-letter messages that exist in memory within a specified consumer group during a specified time period by using paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Querying dead-letter messages by consumer group ID is a range query. Paged query results are displayed to the caller in a paginated manner. This method is applicable only to scenarios where no message ID is specified as a search condition.</description></item>
        /// <item><description>When you query dead-letter messages by consumer group ID, minimize paged query time range. Otherwise, too many messages may be matched, which makes troubleshooting difficult. The call procedure is as follows:<ol>
        /// <item><description>Specify the consumer group ID, start time, end time, and number of messages per page to perform a paginated query. If messages exist, the messages on the first page, total number of pages, and query task ID are returned by default.</description></item>
        /// <item><description>Use paged query task ID returned in the result to retrieve subsequent messages. When you retrieve subsequent messages, specify paged query task ID and the current page number. The start time, end time, and number of messages per page that you specify do not take effect. The parameter values specified in the first query are used by default.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessagePageQueryByGroupIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessagePageQueryByGroupIdResponse
        /// </returns>
        public async Task<OnsDLQMessagePageQueryByGroupIdResponse> OnsDLQMessagePageQueryByGroupIdAsync(OnsDLQMessagePageQueryByGroupIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsDLQMessagePageQueryByGroupIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resends a dead-letter message with a specified message ID so that the message can be consumed again by a consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in core data flows for message sending and receiving. Otherwise, risks may occur in the flows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A dead-letter message has reached the maximum retry limit. If the message fails to be consumed again after it is resent, the number of messages with the same message ID in the dead-letter queue will increase by one. You can view the result on the query page of the dead-letter queue in the console or through a management API operation. You can determine the number of consecutive consumption failures after resending based on the number of occurrences of messages with the same message ID.</description></item>
        /// <item><description>A dead-letter message is a message that still fails to be consumed even after retries. This usually indicates that an issue may exist in the consumption logic. Therefore, identify the cause of multiple consumption failures before you invoke this operation to resend the message.</description></item>
        /// <item><description>Currently, ApsaraMQ for RocketMQ does not manage the status of dead-letter message resending. Messages that are successfully consumed after being resent are not removed from the dead-letter queue. You must manage and determine whether a message needs to be resent. Avoid unnecessary resending to prevent duplicate consumption.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageResendByIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageResendByIdResponse
        /// </returns>
        public OnsDLQMessageResendByIdResponse OnsDLQMessageResendByIdWithOptions(OnsDLQMessageResendByIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessageResendById",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessageResendByIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resends a dead-letter message with a specified message ID so that the message can be consumed again by a consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in core data flows for message sending and receiving. Otherwise, risks may occur in the flows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A dead-letter message has reached the maximum retry limit. If the message fails to be consumed again after it is resent, the number of messages with the same message ID in the dead-letter queue will increase by one. You can view the result on the query page of the dead-letter queue in the console or through a management API operation. You can determine the number of consecutive consumption failures after resending based on the number of occurrences of messages with the same message ID.</description></item>
        /// <item><description>A dead-letter message is a message that still fails to be consumed even after retries. This usually indicates that an issue may exist in the consumption logic. Therefore, identify the cause of multiple consumption failures before you invoke this operation to resend the message.</description></item>
        /// <item><description>Currently, ApsaraMQ for RocketMQ does not manage the status of dead-letter message resending. Messages that are successfully consumed after being resent are not removed from the dead-letter queue. You must manage and determine whether a message needs to be resent. Avoid unnecessary resending to prevent duplicate consumption.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageResendByIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageResendByIdResponse
        /// </returns>
        public async Task<OnsDLQMessageResendByIdResponse> OnsDLQMessageResendByIdWithOptionsAsync(OnsDLQMessageResendByIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsDLQMessageResendById",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsDLQMessageResendByIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resends a dead-letter message with a specified message ID so that the message can be consumed again by a consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in core data flows for message sending and receiving. Otherwise, risks may occur in the flows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A dead-letter message has reached the maximum retry limit. If the message fails to be consumed again after it is resent, the number of messages with the same message ID in the dead-letter queue will increase by one. You can view the result on the query page of the dead-letter queue in the console or through a management API operation. You can determine the number of consecutive consumption failures after resending based on the number of occurrences of messages with the same message ID.</description></item>
        /// <item><description>A dead-letter message is a message that still fails to be consumed even after retries. This usually indicates that an issue may exist in the consumption logic. Therefore, identify the cause of multiple consumption failures before you invoke this operation to resend the message.</description></item>
        /// <item><description>Currently, ApsaraMQ for RocketMQ does not manage the status of dead-letter message resending. Messages that are successfully consumed after being resent are not removed from the dead-letter queue. You must manage and determine whether a message needs to be resent. Avoid unnecessary resending to prevent duplicate consumption.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageResendByIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageResendByIdResponse
        /// </returns>
        public OnsDLQMessageResendByIdResponse OnsDLQMessageResendById(OnsDLQMessageResendByIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsDLQMessageResendByIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resends a dead-letter message with a specified message ID so that the message can be consumed again by a consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in core data flows for message sending and receiving. Otherwise, risks may occur in the flows.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A dead-letter message has reached the maximum retry limit. If the message fails to be consumed again after it is resent, the number of messages with the same message ID in the dead-letter queue will increase by one. You can view the result on the query page of the dead-letter queue in the console or through a management API operation. You can determine the number of consecutive consumption failures after resending based on the number of occurrences of messages with the same message ID.</description></item>
        /// <item><description>A dead-letter message is a message that still fails to be consumed even after retries. This usually indicates that an issue may exist in the consumption logic. Therefore, identify the cause of multiple consumption failures before you invoke this operation to resend the message.</description></item>
        /// <item><description>Currently, ApsaraMQ for RocketMQ does not manage the status of dead-letter message resending. Messages that are successfully consumed after being resent are not removed from the dead-letter queue. You must manage and determine whether a message needs to be resent. Avoid unnecessary resending to prevent duplicate consumption.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsDLQMessageResendByIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsDLQMessageResendByIdResponse
        /// </returns>
        public async Task<OnsDLQMessageResendByIdResponse> OnsDLQMessageResendByIdAsync(OnsDLQMessageResendByIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsDLQMessageResendByIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the message read permissions for the consumer cluster associated with a specified group ID. This operation is typically used to prohibit a specific group ID from reading messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control links. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupConsumerUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupConsumerUpdateResponse
        /// </returns>
        public OnsGroupConsumerUpdateResponse OnsGroupConsumerUpdateWithOptions(OnsGroupConsumerUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadEnable))
            {
                query["ReadEnable"] = request.ReadEnable;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupConsumerUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupConsumerUpdateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the message read permissions for the consumer cluster associated with a specified group ID. This operation is typically used to prohibit a specific group ID from reading messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control links. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupConsumerUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupConsumerUpdateResponse
        /// </returns>
        public async Task<OnsGroupConsumerUpdateResponse> OnsGroupConsumerUpdateWithOptionsAsync(OnsGroupConsumerUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadEnable))
            {
                query["ReadEnable"] = request.ReadEnable;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupConsumerUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupConsumerUpdateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the message read permissions for the consumer cluster associated with a specified group ID. This operation is typically used to prohibit a specific group ID from reading messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control links. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupConsumerUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupConsumerUpdateResponse
        /// </returns>
        public OnsGroupConsumerUpdateResponse OnsGroupConsumerUpdate(OnsGroupConsumerUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsGroupConsumerUpdateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the message read permissions for the consumer cluster associated with a specified group ID. This operation is typically used to prohibit a specific group ID from reading messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control links. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the link.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupConsumerUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupConsumerUpdateResponse
        /// </returns>
        public async Task<OnsGroupConsumerUpdateResponse> OnsGroupConsumerUpdateAsync(OnsGroupConsumerUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsGroupConsumerUpdateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a client group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate this API for management purposes only. Do not use this API for core data links to send and receive messages because this can introduce security threats.This operation is typically used to create a new group for deploying new applications or implementing business logic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupCreateResponse
        /// </returns>
        public OnsGroupCreateResponse OnsGroupCreateWithOptions(OnsGroupCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupType))
            {
                query["GroupType"] = request.GroupType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupCreateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a client group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate this API for management purposes only. Do not use this API for core data links to send and receive messages because this can introduce security threats.This operation is typically used to create a new group for deploying new applications or implementing business logic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupCreateResponse
        /// </returns>
        public async Task<OnsGroupCreateResponse> OnsGroupCreateWithOptionsAsync(OnsGroupCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupType))
            {
                query["GroupType"] = request.GroupType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupCreateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a client group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate this API for management purposes only. Do not use this API for core data links to send and receive messages because this can introduce security threats.This operation is typically used to create a new group for deploying new applications or implementing business logic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupCreateResponse
        /// </returns>
        public OnsGroupCreateResponse OnsGroupCreate(OnsGroupCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsGroupCreateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a client group ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate this API for management purposes only. Do not use this API for core data links to send and receive messages because this can introduce security threats.This operation is typically used to create a new group for deploying new applications or implementing business logic.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupCreateResponse
        /// </returns>
        public async Task<OnsGroupCreateResponse> OnsGroupCreateAsync(OnsGroupCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsGroupCreateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not use OpenAPI operations in the core data link for message sending and receiving. Otherwise, the data link may be exposed to risks.</description></item>
        /// <item><description>After a group is deleted, consumer instances identified by the group ID immediately stop accepting messages. Invoke this operation with caution.
        /// This operation is typically used in resource revocation scenarios such as taking applications offline. When a group is deleted, the system performs resource revocation in the background, which is a slow process. Therefore, do not recreate the group immediately after deletion. If the deletion fails, handle the fault based on the error code.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupDeleteResponse
        /// </returns>
        public OnsGroupDeleteResponse OnsGroupDeleteWithOptions(OnsGroupDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupDeleteResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not use OpenAPI operations in the core data link for message sending and receiving. Otherwise, the data link may be exposed to risks.</description></item>
        /// <item><description>After a group is deleted, consumer instances identified by the group ID immediately stop accepting messages. Invoke this operation with caution.
        /// This operation is typically used in resource revocation scenarios such as taking applications offline. When a group is deleted, the system performs resource revocation in the background, which is a slow process. Therefore, do not recreate the group immediately after deletion. If the deletion fails, handle the fault based on the error code.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupDeleteResponse
        /// </returns>
        public async Task<OnsGroupDeleteResponse> OnsGroupDeleteWithOptionsAsync(OnsGroupDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupDeleteResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not use OpenAPI operations in the core data link for message sending and receiving. Otherwise, the data link may be exposed to risks.</description></item>
        /// <item><description>After a group is deleted, consumer instances identified by the group ID immediately stop accepting messages. Invoke this operation with caution.
        /// This operation is typically used in resource revocation scenarios such as taking applications offline. When a group is deleted, the system performs resource revocation in the background, which is a slow process. Therefore, do not recreate the group immediately after deletion. If the deletion fails, handle the fault based on the error code.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupDeleteResponse
        /// </returns>
        public OnsGroupDeleteResponse OnsGroupDelete(OnsGroupDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsGroupDeleteWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud OpenAPI operations are management APIs used to manage and query resources of Alibaba Cloud services. Integrate them only into management and control workflows. Do not use OpenAPI operations in the core data link for message sending and receiving. Otherwise, the data link may be exposed to risks.</description></item>
        /// <item><description>After a group is deleted, consumer instances identified by the group ID immediately stop accepting messages. Invoke this operation with caution.
        /// This operation is typically used in resource revocation scenarios such as taking applications offline. When a group is deleted, the system performs resource revocation in the background, which is a slow process. Therefore, do not recreate the group immediately after deletion. If the deletion fails, handle the fault based on the error code.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupDeleteResponse
        /// </returns>
        public async Task<OnsGroupDeleteResponse> OnsGroupDeleteAsync(OnsGroupDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsGroupDeleteWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of all group IDs in a specified instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupListResponse
        /// </returns>
        public OnsGroupListResponse OnsGroupListWithOptions(OnsGroupListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupType))
            {
                query["GroupType"] = request.GroupType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of all group IDs in a specified instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupListResponse
        /// </returns>
        public async Task<OnsGroupListResponse> OnsGroupListWithOptionsAsync(OnsGroupListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupType))
            {
                query["GroupType"] = request.GroupType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of all group IDs in a specified instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupListResponse
        /// </returns>
        public OnsGroupListResponse OnsGroupList(OnsGroupListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsGroupListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of all group IDs in a specified instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur in the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupListResponse
        /// </returns>
        public async Task<OnsGroupListResponse> OnsGroupListAsync(OnsGroupListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsGroupListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the topics subscribed to by a group. If the consumer instances corresponding to the group ID are offline, no data is returned.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may be introduced to the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupSubDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupSubDetailResponse
        /// </returns>
        public OnsGroupSubDetailResponse OnsGroupSubDetailWithOptions(OnsGroupSubDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupSubDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupSubDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the topics subscribed to by a group. If the consumer instances corresponding to the group ID are offline, no data is returned.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may be introduced to the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupSubDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupSubDetailResponse
        /// </returns>
        public async Task<OnsGroupSubDetailResponse> OnsGroupSubDetailWithOptionsAsync(OnsGroupSubDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsGroupSubDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsGroupSubDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the topics subscribed to by a group. If the consumer instances corresponding to the group ID are offline, no data is returned.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may be introduced to the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupSubDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupSubDetailResponse
        /// </returns>
        public OnsGroupSubDetailResponse OnsGroupSubDetail(OnsGroupSubDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsGroupSubDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the topics subscribed to by a group. If the consumer instances corresponding to the group ID are offline, no data is returned.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management and control APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management and control workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may be introduced to the workflows.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsGroupSubDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsGroupSubDetailResponse
        /// </returns>
        public async Task<OnsGroupSubDetailResponse> OnsGroupSubDetailAsync(OnsGroupSubDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsGroupSubDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information and endpoints for sending and receiving messages of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the workflows.</notice>
        /// Clients must connect to ApsaraMQ for RocketMQ through endpoints to send and receive messages. You can invoke this operation to query the endpoints of an instance.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceBaseInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceBaseInfoResponse
        /// </returns>
        public OnsInstanceBaseInfoResponse OnsInstanceBaseInfoWithOptions(OnsInstanceBaseInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceBaseInfo",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceBaseInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information and endpoints for sending and receiving messages of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the workflows.</notice>
        /// Clients must connect to ApsaraMQ for RocketMQ through endpoints to send and receive messages. You can invoke this operation to query the endpoints of an instance.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceBaseInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceBaseInfoResponse
        /// </returns>
        public async Task<OnsInstanceBaseInfoResponse> OnsInstanceBaseInfoWithOptionsAsync(OnsInstanceBaseInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceBaseInfo",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceBaseInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information and endpoints for sending and receiving messages of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the workflows.</notice>
        /// Clients must connect to ApsaraMQ for RocketMQ through endpoints to send and receive messages. You can invoke this operation to query the endpoints of an instance.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceBaseInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceBaseInfoResponse
        /// </returns>
        public OnsInstanceBaseInfoResponse OnsInstanceBaseInfo(OnsInstanceBaseInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsInstanceBaseInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information and endpoints for sending and receiving messages of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for sending and receiving messages. Otherwise, risks may occur in the workflows.</notice>
        /// Clients must connect to ApsaraMQ for RocketMQ through endpoints to send and receive messages. You can invoke this operation to query the endpoints of an instance.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceBaseInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceBaseInfoResponse
        /// </returns>
        public async Task<OnsInstanceBaseInfoResponse> OnsInstanceBaseInfoAsync(OnsInstanceBaseInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsInstanceBaseInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceCreate operation to create an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send and receive messages because this can introduce security threats to your data links. An instance is a virtual machine resource for ApsaraMQ for RocketMQ that stores topic and group information. This operation is typically used to create a service resource when you publish a new service.
        /// This operation supports only the creation of standard instances. It does not support Platinum instances. The ApsaraMQ for RocketMQ console supports the creation of both standard and Platinum instances. For more information, see <a href="https://help.aliyun.com/document_detail/200153.html">Instance management</a>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceCreateResponse
        /// </returns>
        public OnsInstanceCreateResponse OnsInstanceCreateWithOptions(OnsInstanceCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                query["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceCreateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceCreate operation to create an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send and receive messages because this can introduce security threats to your data links. An instance is a virtual machine resource for ApsaraMQ for RocketMQ that stores topic and group information. This operation is typically used to create a service resource when you publish a new service.
        /// This operation supports only the creation of standard instances. It does not support Platinum instances. The ApsaraMQ for RocketMQ console supports the creation of both standard and Platinum instances. For more information, see <a href="https://help.aliyun.com/document_detail/200153.html">Instance management</a>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceCreateResponse
        /// </returns>
        public async Task<OnsInstanceCreateResponse> OnsInstanceCreateWithOptionsAsync(OnsInstanceCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                query["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceCreateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceCreate operation to create an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send and receive messages because this can introduce security threats to your data links. An instance is a virtual machine resource for ApsaraMQ for RocketMQ that stores topic and group information. This operation is typically used to create a service resource when you publish a new service.
        /// This operation supports only the creation of standard instances. It does not support Platinum instances. The ApsaraMQ for RocketMQ console supports the creation of both standard and Platinum instances. For more information, see <a href="https://help.aliyun.com/document_detail/200153.html">Instance management</a>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceCreateResponse
        /// </returns>
        public OnsInstanceCreateResponse OnsInstanceCreate(OnsInstanceCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsInstanceCreateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceCreate operation to create an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send and receive messages because this can introduce security threats to your data links. An instance is a virtual machine resource for ApsaraMQ for RocketMQ that stores topic and group information. This operation is typically used to create a service resource when you publish a new service.
        /// This operation supports only the creation of standard instances. It does not support Platinum instances. The ApsaraMQ for RocketMQ console supports the creation of both standard and Platinum instances. For more information, see <a href="https://help.aliyun.com/document_detail/200153.html">Instance management</a>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceCreateResponse
        /// </returns>
        public async Task<OnsInstanceCreateResponse> OnsInstanceCreateAsync(OnsInstanceCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsInstanceCreateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceDelete operation to delete an ApsaraMQ for RocketMQ instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. Use this API only to manage and query resources of Alibaba Cloud services. Do not use OpenAPI for core data links that send and receive messages because this can pose a threat to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to revoke resources when you unpublish an application. You can delete an instance only if it does not contain any topics or groups.</description></item>
        /// <item><description>After an instance is deleted, it cannot be recovered. Call this operation with caution.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceDeleteResponse
        /// </returns>
        public OnsInstanceDeleteResponse OnsInstanceDeleteWithOptions(OnsInstanceDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceDeleteResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceDelete operation to delete an ApsaraMQ for RocketMQ instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. Use this API only to manage and query resources of Alibaba Cloud services. Do not use OpenAPI for core data links that send and receive messages because this can pose a threat to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to revoke resources when you unpublish an application. You can delete an instance only if it does not contain any topics or groups.</description></item>
        /// <item><description>After an instance is deleted, it cannot be recovered. Call this operation with caution.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceDeleteResponse
        /// </returns>
        public async Task<OnsInstanceDeleteResponse> OnsInstanceDeleteWithOptionsAsync(OnsInstanceDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceDeleteResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceDelete operation to delete an ApsaraMQ for RocketMQ instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. Use this API only to manage and query resources of Alibaba Cloud services. Do not use OpenAPI for core data links that send and receive messages because this can pose a threat to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to revoke resources when you unpublish an application. You can delete an instance only if it does not contain any topics or groups.</description></item>
        /// <item><description>After an instance is deleted, it cannot be recovered. Call this operation with caution.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceDeleteResponse
        /// </returns>
        public OnsInstanceDeleteResponse OnsInstanceDelete(OnsInstanceDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsInstanceDeleteWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsInstanceDelete operation to delete an ApsaraMQ for RocketMQ instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. Use this API only to manage and query resources of Alibaba Cloud services. Do not use OpenAPI for core data links that send and receive messages because this can pose a threat to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation is typically used to revoke resources when you unpublish an application. You can delete an instance only if it does not contain any topics or groups.</description></item>
        /// <item><description>After an instance is deleted, it cannot be recovered. Call this operation with caution.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceDeleteResponse
        /// </returns>
        public async Task<OnsInstanceDeleteResponse> OnsInstanceDeleteAsync(OnsInstanceDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsInstanceDeleteWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about all ApsaraMQ for RocketMQ 4.x instances in a specified region for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceInServiceListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceInServiceListResponse
        /// </returns>
        public OnsInstanceInServiceListResponse OnsInstanceInServiceListWithOptions(OnsInstanceInServiceListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NeedResourceInfo))
            {
                query["NeedResourceInfo"] = request.NeedResourceInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceInServiceList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceInServiceListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about all ApsaraMQ for RocketMQ 4.x instances in a specified region for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceInServiceListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceInServiceListResponse
        /// </returns>
        public async Task<OnsInstanceInServiceListResponse> OnsInstanceInServiceListWithOptionsAsync(OnsInstanceInServiceListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NeedResourceInfo))
            {
                query["NeedResourceInfo"] = request.NeedResourceInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceInServiceList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceInServiceListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about all ApsaraMQ for RocketMQ 4.x instances in a specified region for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceInServiceListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceInServiceListResponse
        /// </returns>
        public OnsInstanceInServiceListResponse OnsInstanceInServiceList(OnsInstanceInServiceListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsInstanceInServiceListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about all ApsaraMQ for RocketMQ 4.x instances in a specified region for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query resources of Alibaba Cloud services. Integrate these APIs only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceInServiceListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceInServiceListResponse
        /// </returns>
        public async Task<OnsInstanceInServiceListResponse> OnsInstanceInServiceListAsync(OnsInstanceInServiceListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsInstanceInServiceListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsInstanceUpdate operation to update the name and description of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use this API to manage and query resources for Alibaba Cloud services. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send or receive messages. This helps prevent potential threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceUpdateResponse
        /// </returns>
        public OnsInstanceUpdateResponse OnsInstanceUpdateWithOptions(OnsInstanceUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                query["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceUpdateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsInstanceUpdate operation to update the name and description of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use this API to manage and query resources for Alibaba Cloud services. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send or receive messages. This helps prevent potential threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceUpdateResponse
        /// </returns>
        public async Task<OnsInstanceUpdateResponse> OnsInstanceUpdateWithOptionsAsync(OnsInstanceUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                query["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsInstanceUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsInstanceUpdateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsInstanceUpdate operation to update the name and description of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use this API to manage and query resources for Alibaba Cloud services. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send or receive messages. This helps prevent potential threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceUpdateResponse
        /// </returns>
        public OnsInstanceUpdateResponse OnsInstanceUpdate(OnsInstanceUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsInstanceUpdateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsInstanceUpdate operation to update the name and description of an instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use this API to manage and query resources for Alibaba Cloud services. Integrate OpenAPI for management purposes only. Do not use OpenAPI for core data links that send or receive messages. This helps prevent potential threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsInstanceUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsInstanceUpdateResponse
        /// </returns>
        public async Task<OnsInstanceUpdateResponse> OnsInstanceUpdateAsync(OnsInstanceUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsInstanceUpdateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call OnsMessageDetail to query the details of a specific message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Do not use OpenAPI for core data links that send and receive messages because this can create threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageDetailResponse
        /// </returns>
        public OnsMessageDetailResponse OnsMessageDetailWithOptions(OnsMessageDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> query = AlibabaCloud.OpenApiUtil.Client.Query(AlibabaCloud.TeaUtil.Common.ToMap(request));
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "GET",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call OnsMessageDetail to query the details of a specific message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Do not use OpenAPI for core data links that send and receive messages because this can create threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageDetailResponse
        /// </returns>
        public async Task<OnsMessageDetailResponse> OnsMessageDetailWithOptionsAsync(OnsMessageDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> query = AlibabaCloud.OpenApiUtil.Client.Query(AlibabaCloud.TeaUtil.Common.ToMap(request));
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "GET",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call OnsMessageDetail to query the details of a specific message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Do not use OpenAPI for core data links that send and receive messages because this can create threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageDetailResponse
        /// </returns>
        public OnsMessageDetailResponse OnsMessageDetail(OnsMessageDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessageDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call OnsMessageDetail to query the details of a specific message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Do not use OpenAPI for core data links that send and receive messages because this can create threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageDetailResponse
        /// </returns>
        public async Task<OnsMessageDetailResponse> OnsMessageDetailAsync(OnsMessageDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessageDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a fuzzy query for a list of messages based on a topic and a message key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use it to manage and query resources of Alibaba Cloud services. We recommend that you integrate this API only into management data links. Do not use this API for core data links that send and receive messages. This can introduce security threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation performs a fuzzy query for messages based on a message key. Because a message key is not always unique, the query may return multiple messages.</description></item>
        /// <item><description>You can use this operation when you cannot obtain a message ID. In this scenario, follow these steps:<ol>
        /// <item><description>Call this operation to perform a fuzzy query and obtain a list of message IDs.</description></item>
        /// <item><description>Call the <b>OnsMessageGetByMsgId</b> operation to perform a term query. For more information about the <b>OnsMessageGetByMsgId</b> operation, see <a href="https://help.aliyun.com/document_detail/29607.html">OnsMessageGetByMsgId</a>.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByKeyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByKeyResponse
        /// </returns>
        public OnsMessageGetByKeyResponse OnsMessageGetByKeyWithOptions(OnsMessageGetByKeyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Key))
            {
                query["Key"] = request.Key;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageGetByKey",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageGetByKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a fuzzy query for a list of messages based on a topic and a message key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use it to manage and query resources of Alibaba Cloud services. We recommend that you integrate this API only into management data links. Do not use this API for core data links that send and receive messages. This can introduce security threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation performs a fuzzy query for messages based on a message key. Because a message key is not always unique, the query may return multiple messages.</description></item>
        /// <item><description>You can use this operation when you cannot obtain a message ID. In this scenario, follow these steps:<ol>
        /// <item><description>Call this operation to perform a fuzzy query and obtain a list of message IDs.</description></item>
        /// <item><description>Call the <b>OnsMessageGetByMsgId</b> operation to perform a term query. For more information about the <b>OnsMessageGetByMsgId</b> operation, see <a href="https://help.aliyun.com/document_detail/29607.html">OnsMessageGetByMsgId</a>.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByKeyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByKeyResponse
        /// </returns>
        public async Task<OnsMessageGetByKeyResponse> OnsMessageGetByKeyWithOptionsAsync(OnsMessageGetByKeyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Key))
            {
                query["Key"] = request.Key;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageGetByKey",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageGetByKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a fuzzy query for a list of messages based on a topic and a message key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use it to manage and query resources of Alibaba Cloud services. We recommend that you integrate this API only into management data links. Do not use this API for core data links that send and receive messages. This can introduce security threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation performs a fuzzy query for messages based on a message key. Because a message key is not always unique, the query may return multiple messages.</description></item>
        /// <item><description>You can use this operation when you cannot obtain a message ID. In this scenario, follow these steps:<ol>
        /// <item><description>Call this operation to perform a fuzzy query and obtain a list of message IDs.</description></item>
        /// <item><description>Call the <b>OnsMessageGetByMsgId</b> operation to perform a term query. For more information about the <b>OnsMessageGetByMsgId</b> operation, see <a href="https://help.aliyun.com/document_detail/29607.html">OnsMessageGetByMsgId</a>.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByKeyResponse
        /// </returns>
        public OnsMessageGetByKeyResponse OnsMessageGetByKey(OnsMessageGetByKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessageGetByKeyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a fuzzy query for a list of messages based on a topic and a message key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a management API. You can use it to manage and query resources of Alibaba Cloud services. We recommend that you integrate this API only into management data links. Do not use this API for core data links that send and receive messages. This can introduce security threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This operation performs a fuzzy query for messages based on a message key. Because a message key is not always unique, the query may return multiple messages.</description></item>
        /// <item><description>You can use this operation when you cannot obtain a message ID. In this scenario, follow these steps:<ol>
        /// <item><description>Call this operation to perform a fuzzy query and obtain a list of message IDs.</description></item>
        /// <item><description>Call the <b>OnsMessageGetByMsgId</b> operation to perform a term query. For more information about the <b>OnsMessageGetByMsgId</b> operation, see <a href="https://help.aliyun.com/document_detail/29607.html">OnsMessageGetByMsgId</a>.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByKeyResponse
        /// </returns>
        public async Task<OnsMessageGetByKeyResponse> OnsMessageGetByKeyAsync(OnsMessageGetByKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessageGetByKeyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a message by specifying the message ID and determines whether the message has been consumed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If a message is not consumed as expected, you can call this operation to query the information about the message for troubleshooting.</description></item>
        /// <item><description>This operation uses the exact match method to query a message based on the message ID. You can obtain the message ID from the SendResult parameter that is returned after the message is sent. You must store the returned information after each message is sent. The queried information about a message includes the point in time when the message was sent, the broker on which the message is stored, and the attributes of the message such as the message key and tag.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByMsgIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByMsgIdResponse
        /// </returns>
        public OnsMessageGetByMsgIdResponse OnsMessageGetByMsgIdWithOptions(OnsMessageGetByMsgIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageGetByMsgId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageGetByMsgIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a message by specifying the message ID and determines whether the message has been consumed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If a message is not consumed as expected, you can call this operation to query the information about the message for troubleshooting.</description></item>
        /// <item><description>This operation uses the exact match method to query a message based on the message ID. You can obtain the message ID from the SendResult parameter that is returned after the message is sent. You must store the returned information after each message is sent. The queried information about a message includes the point in time when the message was sent, the broker on which the message is stored, and the attributes of the message such as the message key and tag.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByMsgIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByMsgIdResponse
        /// </returns>
        public async Task<OnsMessageGetByMsgIdResponse> OnsMessageGetByMsgIdWithOptionsAsync(OnsMessageGetByMsgIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageGetByMsgId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageGetByMsgIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a message by specifying the message ID and determines whether the message has been consumed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If a message is not consumed as expected, you can call this operation to query the information about the message for troubleshooting.</description></item>
        /// <item><description>This operation uses the exact match method to query a message based on the message ID. You can obtain the message ID from the SendResult parameter that is returned after the message is sent. You must store the returned information after each message is sent. The queried information about a message includes the point in time when the message was sent, the broker on which the message is stored, and the attributes of the message such as the message key and tag.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByMsgIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByMsgIdResponse
        /// </returns>
        public OnsMessageGetByMsgIdResponse OnsMessageGetByMsgId(OnsMessageGetByMsgIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessageGetByMsgIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a message by specifying the message ID and determines whether the message has been consumed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If a message is not consumed as expected, you can call this operation to query the information about the message for troubleshooting.</description></item>
        /// <item><description>This operation uses the exact match method to query a message based on the message ID. You can obtain the message ID from the SendResult parameter that is returned after the message is sent. You must store the returned information after each message is sent. The queried information about a message includes the point in time when the message was sent, the broker on which the message is stored, and the attributes of the message such as the message key and tag.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageGetByMsgIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageGetByMsgIdResponse
        /// </returns>
        public async Task<OnsMessageGetByMsgIdResponse> OnsMessageGetByMsgIdAsync(OnsMessageGetByMsgIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessageGetByMsgIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all messages that are stored in a specified topic within a specified time range by page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you do not know the ID or key of a message that you want to query, you can call this operation to query all messages that are stored in the topic within a specified time range. The results are displayed by page.</description></item>
        /// <item><description>We recommend that you specify a short time range to query messages. If you specify a long time range, a large number of messages are returned. In this case, you cannot find the message that you want to query in an efficient manner. You can perform the following steps to query messages:<ol>
        /// <item><description>Perform a paged query by specifying the topic, start time, end time, and number of entries to return on each page. If the topic contains messages, the information about the messages on the first page, total number of pages, and task ID are returned by default.</description></item>
        /// <item><description>Specify the task ID and a page number to call this operation again to query the messages on the specified page. The BeginTime, EndTime, and PageSize parameters do not take effect. By default, the system uses the values of these parameters that you specified in the request when you created the specified query task.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePageQueryByTopicRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePageQueryByTopicResponse
        /// </returns>
        public OnsMessagePageQueryByTopicResponse OnsMessagePageQueryByTopicWithOptions(OnsMessagePageQueryByTopicRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessagePageQueryByTopic",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessagePageQueryByTopicResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all messages that are stored in a specified topic within a specified time range by page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you do not know the ID or key of a message that you want to query, you can call this operation to query all messages that are stored in the topic within a specified time range. The results are displayed by page.</description></item>
        /// <item><description>We recommend that you specify a short time range to query messages. If you specify a long time range, a large number of messages are returned. In this case, you cannot find the message that you want to query in an efficient manner. You can perform the following steps to query messages:<ol>
        /// <item><description>Perform a paged query by specifying the topic, start time, end time, and number of entries to return on each page. If the topic contains messages, the information about the messages on the first page, total number of pages, and task ID are returned by default.</description></item>
        /// <item><description>Specify the task ID and a page number to call this operation again to query the messages on the specified page. The BeginTime, EndTime, and PageSize parameters do not take effect. By default, the system uses the values of these parameters that you specified in the request when you created the specified query task.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePageQueryByTopicRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePageQueryByTopicResponse
        /// </returns>
        public async Task<OnsMessagePageQueryByTopicResponse> OnsMessagePageQueryByTopicWithOptionsAsync(OnsMessagePageQueryByTopicRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessagePageQueryByTopic",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessagePageQueryByTopicResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all messages that are stored in a specified topic within a specified time range by page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you do not know the ID or key of a message that you want to query, you can call this operation to query all messages that are stored in the topic within a specified time range. The results are displayed by page.</description></item>
        /// <item><description>We recommend that you specify a short time range to query messages. If you specify a long time range, a large number of messages are returned. In this case, you cannot find the message that you want to query in an efficient manner. You can perform the following steps to query messages:<ol>
        /// <item><description>Perform a paged query by specifying the topic, start time, end time, and number of entries to return on each page. If the topic contains messages, the information about the messages on the first page, total number of pages, and task ID are returned by default.</description></item>
        /// <item><description>Specify the task ID and a page number to call this operation again to query the messages on the specified page. The BeginTime, EndTime, and PageSize parameters do not take effect. By default, the system uses the values of these parameters that you specified in the request when you created the specified query task.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePageQueryByTopicRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePageQueryByTopicResponse
        /// </returns>
        public OnsMessagePageQueryByTopicResponse OnsMessagePageQueryByTopic(OnsMessagePageQueryByTopicRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessagePageQueryByTopicWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all messages that are stored in a specified topic within a specified time range by page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you do not know the ID or key of a message that you want to query, you can call this operation to query all messages that are stored in the topic within a specified time range. The results are displayed by page.</description></item>
        /// <item><description>We recommend that you specify a short time range to query messages. If you specify a long time range, a large number of messages are returned. In this case, you cannot find the message that you want to query in an efficient manner. You can perform the following steps to query messages:<ol>
        /// <item><description>Perform a paged query by specifying the topic, start time, end time, and number of entries to return on each page. If the topic contains messages, the information about the messages on the first page, total number of pages, and task ID are returned by default.</description></item>
        /// <item><description>Specify the task ID and a page number to call this operation again to query the messages on the specified page. The BeginTime, EndTime, and PageSize parameters do not take effect. By default, the system uses the values of these parameters that you specified in the request when you created the specified query task.</description></item>
        /// </ol>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePageQueryByTopicRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePageQueryByTopicResponse
        /// </returns>
        public async Task<OnsMessagePageQueryByTopicResponse> OnsMessagePageQueryByTopicAsync(OnsMessagePageQueryByTopicRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessagePageQueryByTopicWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The OnsMessagePush operation pushes a message to a specified consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that you can use to manage and query resources of Alibaba Cloud services. Integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link for sending and receiving messages. This practice introduces security threats to your data link.
        /// This operation is primarily used for testing message consumption. The operation retrieves the body of a specified message based on its message ID, re-encapsulates the message body, and then pushes the message to a consumer. The resent message has the same content as the original message, but it is a new message with a different message ID.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePushRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePushResponse
        /// </returns>
        public OnsMessagePushResponse OnsMessagePushWithOptions(OnsMessagePushRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["ClientId"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessagePush",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessagePushResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The OnsMessagePush operation pushes a message to a specified consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that you can use to manage and query resources of Alibaba Cloud services. Integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link for sending and receiving messages. This practice introduces security threats to your data link.
        /// This operation is primarily used for testing message consumption. The operation retrieves the body of a specified message based on its message ID, re-encapsulates the message body, and then pushes the message to a consumer. The resent message has the same content as the original message, but it is a new message with a different message ID.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePushRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePushResponse
        /// </returns>
        public async Task<OnsMessagePushResponse> OnsMessagePushWithOptionsAsync(OnsMessagePushRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["ClientId"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessagePush",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessagePushResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The OnsMessagePush operation pushes a message to a specified consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that you can use to manage and query resources of Alibaba Cloud services. Integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link for sending and receiving messages. This practice introduces security threats to your data link.
        /// This operation is primarily used for testing message consumption. The operation retrieves the body of a specified message based on its message ID, re-encapsulates the message body, and then pushes the message to a consumer. The resent message has the same content as the original message, but it is a new message with a different message ID.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePushRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePushResponse
        /// </returns>
        public OnsMessagePushResponse OnsMessagePush(OnsMessagePushRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessagePushWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The OnsMessagePush operation pushes a message to a specified consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that you can use to manage and query resources of Alibaba Cloud services. Integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link for sending and receiving messages. This practice introduces security threats to your data link.
        /// This operation is primarily used for testing message consumption. The operation retrieves the body of a specified message based on its message ID, re-encapsulates the message body, and then pushes the message to a consumer. The resent message has the same content as the original message, but it is a new message with a different message ID.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessagePushRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessagePushResponse
        /// </returns>
        public async Task<OnsMessagePushResponse> OnsMessagePushAsync(OnsMessagePushRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessagePushWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsMessageTrace operation to determine whether a message has been consumed based on its message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API used to manage and query the resources of Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API for core data links that send and receive messages. This can introduce threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can use this operation to check the consumption status of a message for preliminary troubleshooting when a consumption exception occurs.</description></item>
        /// <item><description>This operation is based on the internal offset mechanism of ApsaraMQ for RocketMQ. The results are reliable in most scenarios. However, if you reset offsets or purge messages, the results may be inaccurate.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageTraceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageTraceResponse
        /// </returns>
        public OnsMessageTraceResponse OnsMessageTraceWithOptions(OnsMessageTraceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageTrace",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageTraceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsMessageTrace operation to determine whether a message has been consumed based on its message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API used to manage and query the resources of Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API for core data links that send and receive messages. This can introduce threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can use this operation to check the consumption status of a message for preliminary troubleshooting when a consumption exception occurs.</description></item>
        /// <item><description>This operation is based on the internal offset mechanism of ApsaraMQ for RocketMQ. The results are reliable in most scenarios. However, if you reset offsets or purge messages, the results may be inaccurate.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageTraceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageTraceResponse
        /// </returns>
        public async Task<OnsMessageTraceResponse> OnsMessageTraceWithOptionsAsync(OnsMessageTraceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsMessageTrace",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsMessageTraceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsMessageTrace operation to determine whether a message has been consumed based on its message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API used to manage and query the resources of Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API for core data links that send and receive messages. This can introduce threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can use this operation to check the consumption status of a message for preliminary troubleshooting when a consumption exception occurs.</description></item>
        /// <item><description>This operation is based on the internal offset mechanism of ApsaraMQ for RocketMQ. The results are reliable in most scenarios. However, if you reset offsets or purge messages, the results may be inaccurate.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageTraceRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageTraceResponse
        /// </returns>
        public OnsMessageTraceResponse OnsMessageTrace(OnsMessageTraceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsMessageTraceWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsMessageTrace operation to determine whether a message has been consumed based on its message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API used to manage and query the resources of Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API for core data links that send and receive messages. This can introduce threats to your data links.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can use this operation to check the consumption status of a message for preliminary troubleshooting when a consumption exception occurs.</description></item>
        /// <item><description>This operation is based on the internal offset mechanism of ApsaraMQ for RocketMQ. The results are reliable in most scenarios. However, if you reset offsets or purge messages, the results may be inaccurate.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsMessageTraceRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsMessageTraceResponse
        /// </returns>
        public async Task<OnsMessageTraceResponse> OnsMessageTraceAsync(OnsMessageTraceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsMessageTraceWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsRegionList operation to obtain a list of regions where ApsaraMQ for RocketMQ is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that is used to manage and query resources for Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI for core data links that send and receive messages. This can introduce security threats to your data links.
        /// When you use a software development kit (SDK) to connect to ApsaraMQ for RocketMQ and perform control operations, you must specify information for two regions. The information for the second region is obtained by calling the OnsRegionList operation. The scenarios are as follows:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Connect your application to the ApsaraMQ for RocketMQ service: Select the nearest API Gateway endpoint based on the deployment region of your application and enter the corresponding <b>regionId</b>. This <b>regionId</b> is used only to connect to the Alibaba Cloud OpenAPI gateway. ApsaraMQ for RocketMQ provides API services through the Alibaba Cloud OpenAPI platform (POP).</description></item>
        /// <item><description>Connect to the region for control operations: Specify the region where you want to manage ApsaraMQ for RocketMQ resources and enter the ID for that region. You can obtain this region ID by calling the <b>OnsRegionList</b> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsRegionListResponse
        /// </returns>
        public OnsRegionListResponse OnsRegionListWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsRegionList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsRegionListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsRegionList operation to obtain a list of regions where ApsaraMQ for RocketMQ is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that is used to manage and query resources for Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI for core data links that send and receive messages. This can introduce security threats to your data links.
        /// When you use a software development kit (SDK) to connect to ApsaraMQ for RocketMQ and perform control operations, you must specify information for two regions. The information for the second region is obtained by calling the OnsRegionList operation. The scenarios are as follows:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Connect your application to the ApsaraMQ for RocketMQ service: Select the nearest API Gateway endpoint based on the deployment region of your application and enter the corresponding <b>regionId</b>. This <b>regionId</b> is used only to connect to the Alibaba Cloud OpenAPI gateway. ApsaraMQ for RocketMQ provides API services through the Alibaba Cloud OpenAPI platform (POP).</description></item>
        /// <item><description>Connect to the region for control operations: Specify the region where you want to manage ApsaraMQ for RocketMQ resources and enter the ID for that region. You can obtain this region ID by calling the <b>OnsRegionList</b> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsRegionListResponse
        /// </returns>
        public async Task<OnsRegionListResponse> OnsRegionListWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsRegionList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsRegionListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsRegionList operation to obtain a list of regions where ApsaraMQ for RocketMQ is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that is used to manage and query resources for Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI for core data links that send and receive messages. This can introduce security threats to your data links.
        /// When you use a software development kit (SDK) to connect to ApsaraMQ for RocketMQ and perform control operations, you must specify information for two regions. The information for the second region is obtained by calling the OnsRegionList operation. The scenarios are as follows:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Connect your application to the ApsaraMQ for RocketMQ service: Select the nearest API Gateway endpoint based on the deployment region of your application and enter the corresponding <b>regionId</b>. This <b>regionId</b> is used only to connect to the Alibaba Cloud OpenAPI gateway. ApsaraMQ for RocketMQ provides API services through the Alibaba Cloud OpenAPI platform (POP).</description></item>
        /// <item><description>Connect to the region for control operations: Specify the region where you want to manage ApsaraMQ for RocketMQ resources and enter the ID for that region. You can obtain this region ID by calling the <b>OnsRegionList</b> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <returns>
        /// OnsRegionListResponse
        /// </returns>
        public OnsRegionListResponse OnsRegionList()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsRegionListWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Call the OnsRegionList operation to obtain a list of regions where ApsaraMQ for RocketMQ is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API that is used to manage and query resources for Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI for core data links that send and receive messages. This can introduce security threats to your data links.
        /// When you use a software development kit (SDK) to connect to ApsaraMQ for RocketMQ and perform control operations, you must specify information for two regions. The information for the second region is obtained by calling the OnsRegionList operation. The scenarios are as follows:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Connect your application to the ApsaraMQ for RocketMQ service: Select the nearest API Gateway endpoint based on the deployment region of your application and enter the corresponding <b>regionId</b>. This <b>regionId</b> is used only to connect to the Alibaba Cloud OpenAPI gateway. ApsaraMQ for RocketMQ provides API services through the Alibaba Cloud OpenAPI platform (POP).</description></item>
        /// <item><description>Connect to the region for control operations: Specify the region where you want to manage ApsaraMQ for RocketMQ resources and enter the ID for that region. You can obtain this region ID by calling the <b>OnsRegionList</b> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <returns>
        /// OnsRegionListResponse
        /// </returns>
        public async Task<OnsRegionListResponse> OnsRegionListAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsRegionListWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsTopicCreate operation to create a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud resources. Integrate OpenAPI for management purposes only. Do not use it for core data links that send and receive messages because this can threaten the security of your data links.
        /// You can call this operation to create a topic for a new application or business extension.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicCreateResponse
        /// </returns>
        public OnsTopicCreateResponse OnsTopicCreateWithOptions(OnsTopicCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageType))
            {
                query["MessageType"] = request.MessageType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicCreateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsTopicCreate operation to create a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud resources. Integrate OpenAPI for management purposes only. Do not use it for core data links that send and receive messages because this can threaten the security of your data links.
        /// You can call this operation to create a topic for a new application or business extension.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicCreateResponse
        /// </returns>
        public async Task<OnsTopicCreateResponse> OnsTopicCreateWithOptionsAsync(OnsTopicCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageType))
            {
                query["MessageType"] = request.MessageType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicCreate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicCreateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsTopicCreate operation to create a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud resources. Integrate OpenAPI for management purposes only. Do not use it for core data links that send and receive messages because this can threaten the security of your data links.
        /// You can call this operation to create a topic for a new application or business extension.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicCreateResponse
        /// </returns>
        public OnsTopicCreateResponse OnsTopicCreate(OnsTopicCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicCreateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the OnsTopicCreate operation to create a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a management API. You can use it to manage and query Alibaba Cloud resources. Integrate OpenAPI for management purposes only. Do not use it for core data links that send and receive messages because this can threaten the security of your data links.
        /// You can call this operation to create a topic for a new application or business extension.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicCreateResponse
        /// </returns>
        public async Task<OnsTopicCreateResponse> OnsTopicCreateAsync(OnsTopicCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicCreateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// \- Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages. This can create threats to your data link.
        /// \- Deleting a topic also deletes all of its subscription relationships. Call this operation with caution.
        /// This operation is typically used for resource revocation, such as when an application is unpublished.
        /// When a topic is deleted, its resources are revoked in the background. This process is slow. Do not immediately recreate a topic after deleting it. If the deletion fails, handle the error based on the error code.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicDeleteResponse
        /// </returns>
        public OnsTopicDeleteResponse OnsTopicDeleteWithOptions(OnsTopicDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicDeleteResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// \- Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages. This can create threats to your data link.
        /// \- Deleting a topic also deletes all of its subscription relationships. Call this operation with caution.
        /// This operation is typically used for resource revocation, such as when an application is unpublished.
        /// When a topic is deleted, its resources are revoked in the background. This process is slow. Do not immediately recreate a topic after deleting it. If the deletion fails, handle the error based on the error code.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicDeleteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicDeleteResponse
        /// </returns>
        public async Task<OnsTopicDeleteResponse> OnsTopicDeleteWithOptionsAsync(OnsTopicDeleteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicDelete",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicDeleteResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// \- Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages. This can create threats to your data link.
        /// \- Deleting a topic also deletes all of its subscription relationships. Call this operation with caution.
        /// This operation is typically used for resource revocation, such as when an application is unpublished.
        /// When a topic is deleted, its resources are revoked in the background. This process is slow. Do not immediately recreate a topic after deleting it. If the deletion fails, handle the error based on the error code.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicDeleteResponse
        /// </returns>
        public OnsTopicDeleteResponse OnsTopicDelete(OnsTopicDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicDeleteWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// \- Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. Integrate this API only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages. This can create threats to your data link.
        /// \- Deleting a topic also deletes all of its subscription relationships. Call this operation with caution.
        /// This operation is typically used for resource revocation, such as when an application is unpublished.
        /// When a topic is deleted, its resources are revoked in the background. This process is slow. Do not immediately recreate a topic after deleting it. If the deletion fails, handle the error based on the error code.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicDeleteRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicDeleteResponse
        /// </returns>
        public async Task<OnsTopicDeleteResponse> OnsTopicDeleteAsync(OnsTopicDeleteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicDeleteWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of all topics within the account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to generate a resource list and does not query specific information.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicListResponse
        /// </returns>
        public OnsTopicListResponse OnsTopicListWithOptions(OnsTopicListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of all topics within the account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to generate a resource list and does not query specific information.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicListResponse
        /// </returns>
        public async Task<OnsTopicListResponse> OnsTopicListWithOptionsAsync(OnsTopicListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicList",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of all topics within the account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to generate a resource list and does not query specific information.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicListResponse
        /// </returns>
        public OnsTopicListResponse OnsTopicList(OnsTopicListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of all topics within the account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to generate a resource list and does not query specific information.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicListRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicListResponse
        /// </returns>
        public async Task<OnsTopicListResponse> OnsTopicListAsync(OnsTopicListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the total number of messages and the status of the current topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to determine the usage of topic resources. The response returned after you invoke this operation includes the total number of messages for the topic on the current server and the time when the last message was written.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicStatusResponse
        /// </returns>
        public OnsTopicStatusResponse OnsTopicStatusWithOptions(OnsTopicStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicStatus",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the total number of messages and the status of the current topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to determine the usage of topic resources. The response returned after you invoke this operation includes the total number of messages for the topic on the current server and the time when the last message was written.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicStatusResponse
        /// </returns>
        public async Task<OnsTopicStatusResponse> OnsTopicStatusWithOptionsAsync(OnsTopicStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicStatus",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the total number of messages and the status of the current topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to determine the usage of topic resources. The response returned after you invoke this operation includes the total number of messages for the topic on the current server and the time when the last message was written.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicStatusResponse
        /// </returns>
        public OnsTopicStatusResponse OnsTopicStatus(OnsTopicStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the total number of messages and the status of the current topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the link.This operation is generally used to determine the usage of topic resources. The response returned after you invoke this operation includes the total number of messages for the topic on the current server and the time when the last message was written.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicStatusResponse
        /// </returns>
        public async Task<OnsTopicStatusResponse> OnsTopicStatusAsync(OnsTopicStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the online consumer groups that subscribe to a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</notice> This operation queries the subscription relationship between a group and a topic. If the consumer instance corresponding to the group ID is offline, no data is returned.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicSubDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicSubDetailResponse
        /// </returns>
        public OnsTopicSubDetailResponse OnsTopicSubDetailWithOptions(OnsTopicSubDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicSubDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicSubDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the online consumer groups that subscribe to a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</notice> This operation queries the subscription relationship between a group and a topic. If the consumer instance corresponding to the group ID is offline, no data is returned.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicSubDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicSubDetailResponse
        /// </returns>
        public async Task<OnsTopicSubDetailResponse> OnsTopicSubDetailWithOptionsAsync(OnsTopicSubDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicSubDetail",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicSubDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the online consumer groups that subscribe to a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</notice> This operation queries the subscription relationship between a group and a topic. If the consumer instance corresponding to the group ID is offline, no data is returned.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicSubDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicSubDetailResponse
        /// </returns>
        public OnsTopicSubDetailResponse OnsTopicSubDetail(OnsTopicSubDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicSubDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the online consumer groups that subscribe to a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management API operations used to manage and query resources of Alibaba Cloud services. Integrate these API operations only into management workflows. Do not rely on OpenAPI operations in the core data link for message sending and receiving. Otherwise, risks may occur in the workflows.</notice> This operation queries the subscription relationship between a group and a topic. If the consumer instance corresponding to the group ID is offline, no data is returned.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicSubDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicSubDetailResponse
        /// </returns>
        public async Task<OnsTopicSubDetailResponse> OnsTopicSubDetailAsync(OnsTopicSubDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicSubDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI OnsTopicUpdate is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Calls the OnsTopicUpdate operation to configure the read and write mode of a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI provided by Alibaba Cloud is a management API used to manage and query resources of Alibaba Cloud services. It is only recommended for integration in management scenarios. Do not rely on OpenAPI in the core data path of message sending and receiving. Otherwise, risks may be introduced to the link.This operation is generally used in scenarios where read or write operations are prohibited.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicUpdateResponse
        /// </returns>
        [Obsolete("OpenAPI OnsTopicUpdate is deprecated")]
        // Deprecated
        public OnsTopicUpdateResponse OnsTopicUpdateWithOptions(OnsTopicUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Perm))
            {
                query["Perm"] = request.Perm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicUpdateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI OnsTopicUpdate is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Calls the OnsTopicUpdate operation to configure the read and write mode of a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI provided by Alibaba Cloud is a management API used to manage and query resources of Alibaba Cloud services. It is only recommended for integration in management scenarios. Do not rely on OpenAPI in the core data path of message sending and receiving. Otherwise, risks may be introduced to the link.This operation is generally used in scenarios where read or write operations are prohibited.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicUpdateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicUpdateResponse
        /// </returns>
        [Obsolete("OpenAPI OnsTopicUpdate is deprecated")]
        // Deprecated
        public async Task<OnsTopicUpdateResponse> OnsTopicUpdateWithOptionsAsync(OnsTopicUpdateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Perm))
            {
                query["Perm"] = request.Perm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTopicUpdate",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTopicUpdateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI OnsTopicUpdate is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Calls the OnsTopicUpdate operation to configure the read and write mode of a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI provided by Alibaba Cloud is a management API used to manage and query resources of Alibaba Cloud services. It is only recommended for integration in management scenarios. Do not rely on OpenAPI in the core data path of message sending and receiving. Otherwise, risks may be introduced to the link.This operation is generally used in scenarios where read or write operations are prohibited.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicUpdateResponse
        /// </returns>
        [Obsolete("OpenAPI OnsTopicUpdate is deprecated")]
        // Deprecated
        public OnsTopicUpdateResponse OnsTopicUpdate(OnsTopicUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTopicUpdateWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI OnsTopicUpdate is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Calls the OnsTopicUpdate operation to configure the read and write mode of a topic.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: The OpenAPI provided by Alibaba Cloud is a management API used to manage and query resources of Alibaba Cloud services. It is only recommended for integration in management scenarios. Do not rely on OpenAPI in the core data path of message sending and receiving. Otherwise, risks may be introduced to the link.This operation is generally used in scenarios where read or write operations are prohibited.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTopicUpdateRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTopicUpdateResponse
        /// </returns>
        [Obsolete("OpenAPI OnsTopicUpdate is deprecated")]
        // Deprecated
        public async Task<OnsTopicUpdateResponse> OnsTopicUpdateAsync(OnsTopicUpdateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTopicUpdateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Fetches the results of a message trace query task using its task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API. Use it to manage and query resources for Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API on the core data link for sending and receiving messages because this can create threats to your data link.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>After you create a message trace query task by calling the <a href="https://help.aliyun.com/document_detail/445322.html">OnsTraceQueryByMsgId</a> or <a href="https://help.aliyun.com/document_detail/445324.html">OnsTraceQueryByMsgKey</a> operation, you receive a task ID. You can then call this operation to retrieve the details of the message trace. The task ID is the <b>QueryId</b> that is returned by the creation operation.</description></item>
        /// <item><description>Message trace query tasks are time-consuming. If you call this operation immediately after creating a task, the query may return an empty result. If this occurs, wait for a short period and then retry the call.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceGetResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceGetResultResponse
        /// </returns>
        public OnsTraceGetResultResponse OnsTraceGetResultWithOptions(OnsTraceGetResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["QueryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceGetResult",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceGetResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Fetches the results of a message trace query task using its task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API. Use it to manage and query resources for Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API on the core data link for sending and receiving messages because this can create threats to your data link.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>After you create a message trace query task by calling the <a href="https://help.aliyun.com/document_detail/445322.html">OnsTraceQueryByMsgId</a> or <a href="https://help.aliyun.com/document_detail/445324.html">OnsTraceQueryByMsgKey</a> operation, you receive a task ID. You can then call this operation to retrieve the details of the message trace. The task ID is the <b>QueryId</b> that is returned by the creation operation.</description></item>
        /// <item><description>Message trace query tasks are time-consuming. If you call this operation immediately after creating a task, the query may return an empty result. If this occurs, wait for a short period and then retry the call.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceGetResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceGetResultResponse
        /// </returns>
        public async Task<OnsTraceGetResultResponse> OnsTraceGetResultWithOptionsAsync(OnsTraceGetResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["QueryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceGetResult",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceGetResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Fetches the results of a message trace query task using its task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API. Use it to manage and query resources for Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API on the core data link for sending and receiving messages because this can create threats to your data link.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>After you create a message trace query task by calling the <a href="https://help.aliyun.com/document_detail/445322.html">OnsTraceQueryByMsgId</a> or <a href="https://help.aliyun.com/document_detail/445324.html">OnsTraceQueryByMsgKey</a> operation, you receive a task ID. You can then call this operation to retrieve the details of the message trace. The task ID is the <b>QueryId</b> that is returned by the creation operation.</description></item>
        /// <item><description>Message trace query tasks are time-consuming. If you call this operation immediately after creating a task, the query may return an empty result. If this occurs, wait for a short period and then retry the call.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceGetResultRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceGetResultResponse
        /// </returns>
        public OnsTraceGetResultResponse OnsTraceGetResult(OnsTraceGetResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTraceGetResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Fetches the results of a message trace query task using its task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a management API. Use it to manage and query resources for Alibaba Cloud services. Integrate this API for management purposes only. Do not use this API on the core data link for sending and receiving messages because this can create threats to your data link.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>After you create a message trace query task by calling the <a href="https://help.aliyun.com/document_detail/445322.html">OnsTraceQueryByMsgId</a> or <a href="https://help.aliyun.com/document_detail/445324.html">OnsTraceQueryByMsgKey</a> operation, you receive a task ID. You can then call this operation to retrieve the details of the message trace. The task ID is the <b>QueryId</b> that is returned by the creation operation.</description></item>
        /// <item><description>Message trace query tasks are time-consuming. If you call this operation immediately after creating a task, the query may return an empty result. If this occurs, wait for a short period and then retry the call.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceGetResultRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceGetResultResponse
        /// </returns>
        public async Task<OnsTraceGetResultResponse> OnsTraceGetResultAsync(OnsTraceGetResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTraceGetResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic and a message ID, and returns the task ID. You can then call the OnsTraceGetResult operation with the returned task ID to retrieve the detailed message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI are control-plane APIs for managing and querying Alibaba Cloud service resources. Integrate these APIs only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages because this can introduce threats to your data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgIdResponse
        /// </returns>
        public OnsTraceQueryByMsgIdResponse OnsTraceQueryByMsgIdWithOptions(OnsTraceQueryByMsgIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceQueryByMsgId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceQueryByMsgIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic and a message ID, and returns the task ID. You can then call the OnsTraceGetResult operation with the returned task ID to retrieve the detailed message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI are control-plane APIs for managing and querying Alibaba Cloud service resources. Integrate these APIs only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages because this can introduce threats to your data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgIdResponse
        /// </returns>
        public async Task<OnsTraceQueryByMsgIdResponse> OnsTraceQueryByMsgIdWithOptionsAsync(OnsTraceQueryByMsgIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgId))
            {
                query["MsgId"] = request.MsgId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceQueryByMsgId",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceQueryByMsgIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic and a message ID, and returns the task ID. You can then call the OnsTraceGetResult operation with the returned task ID to retrieve the detailed message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI are control-plane APIs for managing and querying Alibaba Cloud service resources. Integrate these APIs only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages because this can introduce threats to your data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgIdResponse
        /// </returns>
        public OnsTraceQueryByMsgIdResponse OnsTraceQueryByMsgId(OnsTraceQueryByMsgIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTraceQueryByMsgIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic and a message ID, and returns the task ID. You can then call the OnsTraceGetResult operation with the returned task ID to retrieve the detailed message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI are control-plane APIs for managing and querying Alibaba Cloud service resources. Integrate these APIs only on the control plane. Do not use OpenAPI in the core data link for sending and receiving messages because this can introduce threats to your data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgIdRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgIdResponse
        /// </returns>
        public async Task<OnsTraceQueryByMsgIdResponse> OnsTraceQueryByMsgIdAsync(OnsTraceQueryByMsgIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTraceQueryByMsgIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic name and a message key and returns the ID of the query task. You must then call the OnsTraceGetResult operation and pass the returned query task ID to retrieve the detailed results of the message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a control plane API used to manage and query resources for Alibaba Cloud services. Use this API for control plane integration only. Do not use OpenAPI in the core data link to send or receive messages. Otherwise, this may introduce threats to the data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgKeyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgKeyResponse
        /// </returns>
        public OnsTraceQueryByMsgKeyResponse OnsTraceQueryByMsgKeyWithOptions(OnsTraceQueryByMsgKeyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgKey))
            {
                query["MsgKey"] = request.MsgKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceQueryByMsgKey",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceQueryByMsgKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic name and a message key and returns the ID of the query task. You must then call the OnsTraceGetResult operation and pass the returned query task ID to retrieve the detailed results of the message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a control plane API used to manage and query resources for Alibaba Cloud services. Use this API for control plane integration only. Do not use OpenAPI in the core data link to send or receive messages. Otherwise, this may introduce threats to the data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgKeyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgKeyResponse
        /// </returns>
        public async Task<OnsTraceQueryByMsgKeyResponse> OnsTraceQueryByMsgKeyWithOptionsAsync(OnsTraceQueryByMsgKeyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MsgKey))
            {
                query["MsgKey"] = request.MsgKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTraceQueryByMsgKey",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTraceQueryByMsgKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic name and a message key and returns the ID of the query task. You must then call the OnsTraceGetResult operation and pass the returned query task ID to retrieve the detailed results of the message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a control plane API used to manage and query resources for Alibaba Cloud services. Use this API for control plane integration only. Do not use OpenAPI in the core data link to send or receive messages. Otherwise, this may introduce threats to the data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgKeyResponse
        /// </returns>
        public OnsTraceQueryByMsgKeyResponse OnsTraceQueryByMsgKey(OnsTraceQueryByMsgKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTraceQueryByMsgKeyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trace query task based on a topic name and a message key and returns the ID of the query task. You must then call the OnsTraceGetResult operation and pass the returned query task ID to retrieve the detailed results of the message trace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// The OpenAPI provided by Alibaba Cloud is a control plane API used to manage and query resources for Alibaba Cloud services. Use this API for control plane integration only. Do not use OpenAPI in the core data link to send or receive messages. Otherwise, this may introduce threats to the data link.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTraceQueryByMsgKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTraceQueryByMsgKeyResponse
        /// </returns>
        public async Task<OnsTraceQueryByMsgKeyResponse> OnsTraceQueryByMsgKeyAsync(OnsTraceQueryByMsgKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTraceQueryByMsgKeyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption statistics for a specified group ID over a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. You can integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link of message sending and receiving because this can pose a threat to the link.When you generate consumption data reports in a production environment, you can use this operation to query the following statistics for a specified group ID over a period of time:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A statistical curve of the total number of consumed messages</description></item>
        /// <item><description>A statistical curve of the Transaction Per Second (TPS) for message consumption
        /// If your application has a small and uneven volume of messages, querying by TPS may not return meaningful data. In this case, you can query the total number of consumed messages.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendGroupOutputTpsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendGroupOutputTpsResponse
        /// </returns>
        public OnsTrendGroupOutputTpsResponse OnsTrendGroupOutputTpsWithOptions(OnsTrendGroupOutputTpsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTrendGroupOutputTps",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTrendGroupOutputTpsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption statistics for a specified group ID over a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. You can integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link of message sending and receiving because this can pose a threat to the link.When you generate consumption data reports in a production environment, you can use this operation to query the following statistics for a specified group ID over a period of time:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A statistical curve of the total number of consumed messages</description></item>
        /// <item><description>A statistical curve of the Transaction Per Second (TPS) for message consumption
        /// If your application has a small and uneven volume of messages, querying by TPS may not return meaningful data. In this case, you can query the total number of consumed messages.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendGroupOutputTpsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendGroupOutputTpsResponse
        /// </returns>
        public async Task<OnsTrendGroupOutputTpsResponse> OnsTrendGroupOutputTpsWithOptionsAsync(OnsTrendGroupOutputTpsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTrendGroupOutputTps",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTrendGroupOutputTpsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption statistics for a specified group ID over a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. You can integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link of message sending and receiving because this can pose a threat to the link.When you generate consumption data reports in a production environment, you can use this operation to query the following statistics for a specified group ID over a period of time:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A statistical curve of the total number of consumed messages</description></item>
        /// <item><description>A statistical curve of the Transaction Per Second (TPS) for message consumption
        /// If your application has a small and uneven volume of messages, querying by TPS may not return meaningful data. In this case, you can query the total number of consumed messages.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendGroupOutputTpsRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendGroupOutputTpsResponse
        /// </returns>
        public OnsTrendGroupOutputTpsResponse OnsTrendGroupOutputTps(OnsTrendGroupOutputTpsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTrendGroupOutputTpsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the message consumption statistics for a specified group ID over a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Alibaba Cloud OpenAPI is a control plane API used to manage and query resources of Alibaba Cloud services. You can integrate OpenAPI only on the control plane. Do not use OpenAPI for the core data link of message sending and receiving because this can pose a threat to the link.When you generate consumption data reports in a production environment, you can use this operation to query the following statistics for a specified group ID over a period of time:</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A statistical curve of the total number of consumed messages</description></item>
        /// <item><description>A statistical curve of the Transaction Per Second (TPS) for message consumption
        /// If your application has a small and uneven volume of messages, querying by TPS may not return meaningful data. In this case, you can query the total number of consumed messages.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendGroupOutputTpsRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendGroupOutputTpsResponse
        /// </returns>
        public async Task<OnsTrendGroupOutputTpsResponse> OnsTrendGroupOutputTpsAsync(OnsTrendGroupOutputTpsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTrendGroupOutputTpsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics about messages that are published to a topic within a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para> API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to query the statistics of messages that are published to a specific topic in a production environment. You can query the number of messages that are published to the topic or the transactions per second (TPS) for message publishing within a specified time range based on your business requirements.
        /// If your application publishes a small number of messages and does not publish messages at specific intervals, we recommend that you query the number of messages that are published to the topic during each sampling period because the statistics of TPS may not show a clear change trend.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendTopicInputTpsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendTopicInputTpsResponse
        /// </returns>
        public OnsTrendTopicInputTpsResponse OnsTrendTopicInputTpsWithOptions(OnsTrendTopicInputTpsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTrendTopicInputTps",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTrendTopicInputTpsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics about messages that are published to a topic within a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para> API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to query the statistics of messages that are published to a specific topic in a production environment. You can query the number of messages that are published to the topic or the transactions per second (TPS) for message publishing within a specified time range based on your business requirements.
        /// If your application publishes a small number of messages and does not publish messages at specific intervals, we recommend that you query the number of messages that are published to the topic during each sampling period because the statistics of TPS may not show a clear change trend.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendTopicInputTpsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendTopicInputTpsResponse
        /// </returns>
        public async Task<OnsTrendTopicInputTpsResponse> OnsTrendTopicInputTpsWithOptionsAsync(OnsTrendTopicInputTpsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginTime))
            {
                query["BeginTime"] = request.BeginTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Topic))
            {
                query["Topic"] = request.Topic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OnsTrendTopicInputTps",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OnsTrendTopicInputTpsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics about messages that are published to a topic within a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para> API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to query the statistics of messages that are published to a specific topic in a production environment. You can query the number of messages that are published to the topic or the transactions per second (TPS) for message publishing within a specified time range based on your business requirements.
        /// If your application publishes a small number of messages and does not publish messages at specific intervals, we recommend that you query the number of messages that are published to the topic during each sampling period because the statistics of TPS may not show a clear change trend.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendTopicInputTpsRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendTopicInputTpsResponse
        /// </returns>
        public OnsTrendTopicInputTpsResponse OnsTrendTopicInputTps(OnsTrendTopicInputTpsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OnsTrendTopicInputTpsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics about messages that are published to a topic within a period of time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para> API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to query the statistics of messages that are published to a specific topic in a production environment. You can query the number of messages that are published to the topic or the transactions per second (TPS) for message publishing within a specified time range based on your business requirements.
        /// If your application publishes a small number of messages and does not publish messages at specific intervals, we recommend that you query the number of messages that are published to the topic during each sampling period because the statistics of TPS may not show a clear change trend.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// OnsTrendTopicInputTpsRequest
        /// </param>
        /// 
        /// <returns>
        /// OnsTrendTopicInputTpsResponse
        /// </returns>
        public async Task<OnsTrendTopicInputTpsResponse> OnsTrendTopicInputTpsAsync(OnsTrendTopicInputTpsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OnsTrendTopicInputTpsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes the OpenOnsService operation to activate the ApsaraMQ for RocketMQ service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query Alibaba Cloud service resources. Integrate them only in management systems. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur.
        /// This operation is used when you use ApsaraMQ for RocketMQ for the first time. You can use ApsaraMQ for RocketMQ only after you activate the service.
        /// Currently, you can activate the ApsaraMQ for RocketMQ service only in the China (Hangzhou) region. No billing fees are incurred for activating the service.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenOnsServiceResponse
        /// </returns>
        public OpenOnsServiceResponse OpenOnsServiceWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenOnsService",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenOnsServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes the OpenOnsService operation to activate the ApsaraMQ for RocketMQ service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query Alibaba Cloud service resources. Integrate them only in management systems. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur.
        /// This operation is used when you use ApsaraMQ for RocketMQ for the first time. You can use ApsaraMQ for RocketMQ only after you activate the service.
        /// Currently, you can activate the ApsaraMQ for RocketMQ service only in the China (Hangzhou) region. No billing fees are incurred for activating the service.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenOnsServiceResponse
        /// </returns>
        public async Task<OpenOnsServiceResponse> OpenOnsServiceWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenOnsService",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenOnsServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes the OpenOnsService operation to activate the ApsaraMQ for RocketMQ service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query Alibaba Cloud service resources. Integrate them only in management systems. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur.
        /// This operation is used when you use ApsaraMQ for RocketMQ for the first time. You can use ApsaraMQ for RocketMQ only after you activate the service.
        /// Currently, you can activate the ApsaraMQ for RocketMQ service only in the China (Hangzhou) region. No billing fees are incurred for activating the service.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// OpenOnsServiceResponse
        /// </returns>
        public OpenOnsServiceResponse OpenOnsService()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OpenOnsServiceWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes the OpenOnsService operation to activate the ApsaraMQ for RocketMQ service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: OpenAPI operations provided by Alibaba Cloud are management APIs used to manage and query Alibaba Cloud service resources. Integrate them only in management systems. Do not rely on OpenAPI operations in core data links for message sending and receiving. Otherwise, risks may occur.
        /// This operation is used when you use ApsaraMQ for RocketMQ for the first time. You can use ApsaraMQ for RocketMQ only after you activate the service.
        /// Currently, you can activate the ApsaraMQ for RocketMQ service only in the China (Hangzhou) region. No billing fees are incurred for activating the service.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// OpenOnsServiceResponse
        /// </returns>
        public async Task<OpenOnsServiceResponse> OpenOnsServiceAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OpenOnsServiceWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds tags to a resource.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to attach tags to a source. You can use tags to classify resources in ApsaraMQ for RocketMQ. This can help you aggregate and search resources in an efficient manner.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public TagResourcesResponse TagResourcesWithOptions(TagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds tags to a resource.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to attach tags to a source. You can use tags to classify resources in ApsaraMQ for RocketMQ. This can help you aggregate and search resources in an efficient manner.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TagResourcesResponse
        /// </returns>
        public async Task<TagResourcesResponse> TagResourcesWithOptionsAsync(TagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds tags to a resource.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to attach tags to a source. You can use tags to classify resources in ApsaraMQ for RocketMQ. This can help you aggregate and search resources in an efficient manner.</para>
        /// </remarks>
        /// </description>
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
            return TagResourcesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds tags to a resource.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>API operations provided by Alibaba Cloud are used to manage and query resources of Alibaba Cloud services. We recommend that you integrate these API operations only in management systems. Do not use these API operations in the core system of messaging services. Otherwise, system risks may occur.
        /// You can call this operation to attach tags to a source. You can use tags to classify resources in ApsaraMQ for RocketMQ. This can help you aggregate and search resources in an efficient manner.</para>
        /// </remarks>
        /// </description>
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
            return await TagResourcesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call UntagResources to detach and delete tags from resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI on the control plane only. Do not use OpenAPI for core data links that send and receive messages because this can introduce threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UntagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public UntagResourcesResponse UntagResourcesWithOptions(UntagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.All))
            {
                query["All"] = request.All;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKey))
            {
                query["TagKey"] = request.TagKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UntagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UntagResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call UntagResources to detach and delete tags from resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI on the control plane only. Do not use OpenAPI for core data links that send and receive messages because this can introduce threats to your data links.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UntagResourcesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UntagResourcesResponse
        /// </returns>
        public async Task<UntagResourcesResponse> UntagResourcesWithOptionsAsync(UntagResourcesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.All))
            {
                query["All"] = request.All;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                query["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKey))
            {
                query["TagKey"] = request.TagKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UntagResources",
                Version = "2019-02-14",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UntagResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call UntagResources to detach and delete tags from resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI on the control plane only. Do not use OpenAPI for core data links that send and receive messages because this can introduce threats to your data links.</para>
        /// </remarks>
        /// </description>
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
            return UntagResourcesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call UntagResources to detach and delete tags from resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: 
        /// Alibaba Cloud OpenAPI is a control-plane API. You can use it to manage and query Alibaba Cloud service resources. Integrate OpenAPI on the control plane only. Do not use OpenAPI for core data links that send and receive messages because this can introduce threats to your data links.</para>
        /// </remarks>
        /// </description>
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
            return await UntagResourcesWithOptionsAsync(request, runtime);
        }

    }
}
