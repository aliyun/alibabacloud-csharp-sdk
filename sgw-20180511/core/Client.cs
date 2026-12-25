// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Sgw20180511.Models;

namespace AlibabaCloud.SDK.Sgw20180511
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "sgw";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"cn-qingdao", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-beijing", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-chengdu", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-zhangjiakou", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-huhehaote", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-hangzhou", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-shenzhen", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-hongkong", "sgw.cn-shanghai.aliyuncs.com"},
                {"us-east-1", "sgw.us-west-1.aliyuncs.com"},
                {"cn-guangzhou", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-heyuan", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-wulanchabu", "sgw.cn-shanghai.aliyuncs.com"},
                {"cn-shenzhen-finance-1", "sgw.cn-shanghai-finance-1.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("sgw", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds one or more shares to an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you have created an express synchronization group. If not, you can call CreateExpressSync to create an express synchronization group. The bucket of the synchronization group must be the same as the bucket of the share.</description></item>
        /// <item><description>If the share name you specify is empty, the request is ignored.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSharesToExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSharesToExpressSyncResponse
        /// </returns>
        public AddSharesToExpressSyncResponse AddSharesToExpressSyncWithOptions(AddSharesToExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayShares))
            {
                query["GatewayShares"] = request.GatewayShares;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSharesToExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSharesToExpressSyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds one or more shares to an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you have created an express synchronization group. If not, you can call CreateExpressSync to create an express synchronization group. The bucket of the synchronization group must be the same as the bucket of the share.</description></item>
        /// <item><description>If the share name you specify is empty, the request is ignored.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSharesToExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSharesToExpressSyncResponse
        /// </returns>
        public async Task<AddSharesToExpressSyncResponse> AddSharesToExpressSyncWithOptionsAsync(AddSharesToExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayShares))
            {
                query["GatewayShares"] = request.GatewayShares;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSharesToExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSharesToExpressSyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds one or more shares to an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you have created an express synchronization group. If not, you can call CreateExpressSync to create an express synchronization group. The bucket of the synchronization group must be the same as the bucket of the share.</description></item>
        /// <item><description>If the share name you specify is empty, the request is ignored.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSharesToExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSharesToExpressSyncResponse
        /// </returns>
        public AddSharesToExpressSyncResponse AddSharesToExpressSync(AddSharesToExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddSharesToExpressSyncWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds one or more shares to an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you have created an express synchronization group. If not, you can call CreateExpressSync to create an express synchronization group. The bucket of the synchronization group must be the same as the bucket of the share.</description></item>
        /// <item><description>If the share name you specify is empty, the request is ignored.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSharesToExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSharesToExpressSyncResponse
        /// </returns>
        public async Task<AddSharesToExpressSyncResponse> AddSharesToExpressSyncAsync(AddSharesToExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddSharesToExpressSyncWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.alibabacloud.com/help/en/mns/product-overview/pricing-1">pricing</a> of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.</para>
        /// <list type="bullet">
        /// <item><description>The express synchronization feature relies on Simple Message Queue (formerly MNS). Therefore, using express synchronization incurs fees for the corresponding service.</description></item>
        /// <item><description>By using the express synchronization feature, you can add one or more shares connected to the same OSS bucket to a synchronization group. Any changes made to the data in the bucket are synchronized to the local clients of all shares in the synchronization group. This eliminates the need to perform reverse synchronization for each share individually, improving the efficiency and accuracy of data synchronization.</description></item>
        /// <item><description>Currently, only standard, enhanced, and compute-optimized instance cloud storage gateways support the express synchronization feature.</description></item>
        /// <item><description>Confirm that you have created a file gateway and added a cache. If not, create a file gateway and add a cache.</description></item>
        /// <item><description>Confirm that you have created an OSS bucket and configured an NFS or SMB share between the file gateway and the OSS bucket.</description></item>
        /// <item><description>You can invoke the DescribeSharesBucketInfoForExpressSync operation to query the information about buckets that can be added to an express synchronization group.</description></item>
        /// <item><description>Confirm that you have activated Simple Message Queue (formerly MNS) and completed the authorization.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExpressSyncResponse
        /// </returns>
        public CreateExpressSyncResponse CreateExpressSyncWithOptions(CreateExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketPrefix))
            {
                query["BucketPrefix"] = request.BucketPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegion))
            {
                query["BucketRegion"] = request.BucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExpressSyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.alibabacloud.com/help/en/mns/product-overview/pricing-1">pricing</a> of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.</para>
        /// <list type="bullet">
        /// <item><description>The express synchronization feature relies on Simple Message Queue (formerly MNS). Therefore, using express synchronization incurs fees for the corresponding service.</description></item>
        /// <item><description>By using the express synchronization feature, you can add one or more shares connected to the same OSS bucket to a synchronization group. Any changes made to the data in the bucket are synchronized to the local clients of all shares in the synchronization group. This eliminates the need to perform reverse synchronization for each share individually, improving the efficiency and accuracy of data synchronization.</description></item>
        /// <item><description>Currently, only standard, enhanced, and compute-optimized instance cloud storage gateways support the express synchronization feature.</description></item>
        /// <item><description>Confirm that you have created a file gateway and added a cache. If not, create a file gateway and add a cache.</description></item>
        /// <item><description>Confirm that you have created an OSS bucket and configured an NFS or SMB share between the file gateway and the OSS bucket.</description></item>
        /// <item><description>You can invoke the DescribeSharesBucketInfoForExpressSync operation to query the information about buckets that can be added to an express synchronization group.</description></item>
        /// <item><description>Confirm that you have activated Simple Message Queue (formerly MNS) and completed the authorization.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateExpressSyncResponse
        /// </returns>
        public async Task<CreateExpressSyncResponse> CreateExpressSyncWithOptionsAsync(CreateExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketPrefix))
            {
                query["BucketPrefix"] = request.BucketPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegion))
            {
                query["BucketRegion"] = request.BucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateExpressSyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.alibabacloud.com/help/en/mns/product-overview/pricing-1">pricing</a> of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.</para>
        /// <list type="bullet">
        /// <item><description>The express synchronization feature relies on Simple Message Queue (formerly MNS). Therefore, using express synchronization incurs fees for the corresponding service.</description></item>
        /// <item><description>By using the express synchronization feature, you can add one or more shares connected to the same OSS bucket to a synchronization group. Any changes made to the data in the bucket are synchronized to the local clients of all shares in the synchronization group. This eliminates the need to perform reverse synchronization for each share individually, improving the efficiency and accuracy of data synchronization.</description></item>
        /// <item><description>Currently, only standard, enhanced, and compute-optimized instance cloud storage gateways support the express synchronization feature.</description></item>
        /// <item><description>Confirm that you have created a file gateway and added a cache. If not, create a file gateway and add a cache.</description></item>
        /// <item><description>Confirm that you have created an OSS bucket and configured an NFS or SMB share between the file gateway and the OSS bucket.</description></item>
        /// <item><description>You can invoke the DescribeSharesBucketInfoForExpressSync operation to query the information about buckets that can be added to an express synchronization group.</description></item>
        /// <item><description>Confirm that you have activated Simple Message Queue (formerly MNS) and completed the authorization.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExpressSyncResponse
        /// </returns>
        public CreateExpressSyncResponse CreateExpressSync(CreateExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateExpressSyncWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an express synchronization group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.alibabacloud.com/help/en/mns/product-overview/pricing-1">pricing</a> of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Simple Message Queue (formerly MNS) before you invoke this operation. The fees for Simple Message Queue (formerly MNS) consist of topic and queue fees, and are billed on a daily basis. Each express synchronization group is billed as one topic, and each share added to the synchronization group is billed as one queue.</para>
        /// <list type="bullet">
        /// <item><description>The express synchronization feature relies on Simple Message Queue (formerly MNS). Therefore, using express synchronization incurs fees for the corresponding service.</description></item>
        /// <item><description>By using the express synchronization feature, you can add one or more shares connected to the same OSS bucket to a synchronization group. Any changes made to the data in the bucket are synchronized to the local clients of all shares in the synchronization group. This eliminates the need to perform reverse synchronization for each share individually, improving the efficiency and accuracy of data synchronization.</description></item>
        /// <item><description>Currently, only standard, enhanced, and compute-optimized instance cloud storage gateways support the express synchronization feature.</description></item>
        /// <item><description>Confirm that you have created a file gateway and added a cache. If not, create a file gateway and add a cache.</description></item>
        /// <item><description>Confirm that you have created an OSS bucket and configured an NFS or SMB share between the file gateway and the OSS bucket.</description></item>
        /// <item><description>You can invoke the DescribeSharesBucketInfoForExpressSync operation to query the information about buckets that can be added to an express synchronization group.</description></item>
        /// <item><description>Confirm that you have activated Simple Message Queue (formerly MNS) and completed the authorization.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateExpressSyncResponse
        /// </returns>
        public async Task<CreateExpressSyncResponse> CreateExpressSyncAsync(CreateExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateExpressSyncWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a subscription or pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you invoke this operation.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before you invoke this operation.</para>
        /// <list type="bullet">
        /// <item><description>You have registered an Alibaba Cloud account and completed real-name verification.</description></item>
        /// <item><description>You have activated Cloud Storage Gateway.</description></item>
        /// <item><description>You have an active VPC and vSwitch in the region where you want to create a cloud gateway.</description></item>
        /// <item><description>You have an active Elastic Computing Service in the region where you want to create a cloud gateway, and the server belongs to the VPC that you created.</description></item>
        /// <item><description>Before you create a gateway, make sure that you have created a gateway cluster. If you have not created a gateway cluster, you can invoke the <a href="https://help.aliyun.com/document_detail/170260.html">CreateStorageBundle</a> operation to create one.</description></item>
        /// <item><description>If the billing method of your gateway is subscription, you must use the purchase URL returned in the response to purchase the gateway after you invoke this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayResponse
        /// </returns>
        public CreateGatewayResponse CreateGatewayWithOptions(CreateGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Category))
            {
                query["Category"] = request.Category;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Location))
            {
                query["Location"] = request.Location;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PostPaid))
            {
                query["PostPaid"] = request.PostPaid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PublicNetworkBandwidth))
            {
                query["PublicNetworkBandwidth"] = request.PublicNetworkBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReleaseAfterExpiration))
            {
                query["ReleaseAfterExpiration"] = request.ReleaseAfterExpiration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryVSwitchId))
            {
                query["SecondaryVSwitchId"] = request.SecondaryVSwitchId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UntrustedEnvId))
            {
                query["UntrustedEnvId"] = request.UntrustedEnvId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UntrustedEnvInstanceType))
            {
                query["UntrustedEnvInstanceType"] = request.UntrustedEnvInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VSwitchId))
            {
                query["VSwitchId"] = request.VSwitchId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a subscription or pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you invoke this operation.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before you invoke this operation.</para>
        /// <list type="bullet">
        /// <item><description>You have registered an Alibaba Cloud account and completed real-name verification.</description></item>
        /// <item><description>You have activated Cloud Storage Gateway.</description></item>
        /// <item><description>You have an active VPC and vSwitch in the region where you want to create a cloud gateway.</description></item>
        /// <item><description>You have an active Elastic Computing Service in the region where you want to create a cloud gateway, and the server belongs to the VPC that you created.</description></item>
        /// <item><description>Before you create a gateway, make sure that you have created a gateway cluster. If you have not created a gateway cluster, you can invoke the <a href="https://help.aliyun.com/document_detail/170260.html">CreateStorageBundle</a> operation to create one.</description></item>
        /// <item><description>If the billing method of your gateway is subscription, you must use the purchase URL returned in the response to purchase the gateway after you invoke this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayResponse
        /// </returns>
        public async Task<CreateGatewayResponse> CreateGatewayWithOptionsAsync(CreateGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Category))
            {
                query["Category"] = request.Category;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Location))
            {
                query["Location"] = request.Location;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PostPaid))
            {
                query["PostPaid"] = request.PostPaid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PublicNetworkBandwidth))
            {
                query["PublicNetworkBandwidth"] = request.PublicNetworkBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReleaseAfterExpiration))
            {
                query["ReleaseAfterExpiration"] = request.ReleaseAfterExpiration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryVSwitchId))
            {
                query["SecondaryVSwitchId"] = request.SecondaryVSwitchId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UntrustedEnvId))
            {
                query["UntrustedEnvId"] = request.UntrustedEnvId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UntrustedEnvInstanceType))
            {
                query["UntrustedEnvInstanceType"] = request.UntrustedEnvInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VSwitchId))
            {
                query["VSwitchId"] = request.VSwitchId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a subscription or pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you invoke this operation.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before you invoke this operation.</para>
        /// <list type="bullet">
        /// <item><description>You have registered an Alibaba Cloud account and completed real-name verification.</description></item>
        /// <item><description>You have activated Cloud Storage Gateway.</description></item>
        /// <item><description>You have an active VPC and vSwitch in the region where you want to create a cloud gateway.</description></item>
        /// <item><description>You have an active Elastic Computing Service in the region where you want to create a cloud gateway, and the server belongs to the VPC that you created.</description></item>
        /// <item><description>Before you create a gateway, make sure that you have created a gateway cluster. If you have not created a gateway cluster, you can invoke the <a href="https://help.aliyun.com/document_detail/170260.html">CreateStorageBundle</a> operation to create one.</description></item>
        /// <item><description>If the billing method of your gateway is subscription, you must use the purchase URL returned in the response to purchase the gateway after you invoke this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayResponse
        /// </returns>
        public CreateGatewayResponse CreateGateway(CreateGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a subscription or pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you invoke this operation, take note of the following items:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you invoke this operation.&lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before you invoke this operation.</para>
        /// <list type="bullet">
        /// <item><description>You have registered an Alibaba Cloud account and completed real-name verification.</description></item>
        /// <item><description>You have activated Cloud Storage Gateway.</description></item>
        /// <item><description>You have an active VPC and vSwitch in the region where you want to create a cloud gateway.</description></item>
        /// <item><description>You have an active Elastic Computing Service in the region where you want to create a cloud gateway, and the server belongs to the VPC that you created.</description></item>
        /// <item><description>Before you create a gateway, make sure that you have created a gateway cluster. If you have not created a gateway cluster, you can invoke the <a href="https://help.aliyun.com/document_detail/170260.html">CreateStorageBundle</a> operation to create one.</description></item>
        /// <item><description>If the billing method of your gateway is subscription, you must use the purchase URL returned in the response to purchase the gateway after you invoke this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayResponse
        /// </returns>
        public async Task<CreateGatewayResponse> CreateGatewayAsync(CreateGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a block volume (iSCSI) under a block gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>A block gateway is created and deployed. If you use the cache mode, the gateway must have an unused cache disk. If you use the write-through mode, a cache disk is not required.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayBlockVolumeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayBlockVolumeResponse
        /// </returns>
        public CreateGatewayBlockVolumeResponse CreateGatewayBlockVolumeWithOptions(CreateGatewayBlockVolumeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapEnabled))
            {
                query["ChapEnabled"] = request.ChapEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInPassword))
            {
                query["ChapInPassword"] = request.ChapInPassword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInUser))
            {
                query["ChapInUser"] = request.ChapInUser;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChunkSize))
            {
                query["ChunkSize"] = request.ChunkSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketRegionId))
            {
                query["OssBucketRegionId"] = request.OssBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketSsl))
            {
                query["OssBucketSsl"] = request.OssBucketSsl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Recovery))
            {
                query["Recovery"] = request.Recovery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["Size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VolumeProtocol))
            {
                query["VolumeProtocol"] = request.VolumeProtocol;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayBlockVolume",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayBlockVolumeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a block volume (iSCSI) under a block gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>A block gateway is created and deployed. If you use the cache mode, the gateway must have an unused cache disk. If you use the write-through mode, a cache disk is not required.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayBlockVolumeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayBlockVolumeResponse
        /// </returns>
        public async Task<CreateGatewayBlockVolumeResponse> CreateGatewayBlockVolumeWithOptionsAsync(CreateGatewayBlockVolumeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapEnabled))
            {
                query["ChapEnabled"] = request.ChapEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInPassword))
            {
                query["ChapInPassword"] = request.ChapInPassword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInUser))
            {
                query["ChapInUser"] = request.ChapInUser;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChunkSize))
            {
                query["ChunkSize"] = request.ChunkSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketRegionId))
            {
                query["OssBucketRegionId"] = request.OssBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketSsl))
            {
                query["OssBucketSsl"] = request.OssBucketSsl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Recovery))
            {
                query["Recovery"] = request.Recovery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["Size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VolumeProtocol))
            {
                query["VolumeProtocol"] = request.VolumeProtocol;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayBlockVolume",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayBlockVolumeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a block volume (iSCSI) under a block gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>A block gateway is created and deployed. If you use the cache mode, the gateway must have an unused cache disk. If you use the write-through mode, a cache disk is not required.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayBlockVolumeRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayBlockVolumeResponse
        /// </returns>
        public CreateGatewayBlockVolumeResponse CreateGatewayBlockVolume(CreateGatewayBlockVolumeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewayBlockVolumeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a block volume (iSCSI) under a block gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>A block gateway is created and deployed. If you use the cache mode, the gateway must have an unused cache disk. If you use the write-through mode, a cache disk is not required.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayBlockVolumeRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayBlockVolumeResponse
        /// </returns>
        public async Task<CreateGatewayBlockVolumeResponse> CreateGatewayBlockVolumeAsync(CreateGatewayBlockVolumeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewayBlockVolumeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a cache disk for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>If the gateway uses the subscription billing method, this operation returns a buyURL. The cache disk is automatically created after you complete the payment.</description></item>
        /// <item><description>If the gateway uses the pay-as-you-go billing method, this operation returns the ID of the task that creates the cache disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayCacheDiskResponse
        /// </returns>
        public CreateGatewayCacheDiskResponse CreateGatewayCacheDiskWithOptions(CreateGatewayCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheDiskCategory))
            {
                query["CacheDiskCategory"] = request.CacheDiskCategory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheDiskSizeInGB))
            {
                query["CacheDiskSizeInGB"] = request.CacheDiskSizeInGB;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PerformanceLevel))
            {
                query["PerformanceLevel"] = request.PerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayCacheDiskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a cache disk for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>If the gateway uses the subscription billing method, this operation returns a buyURL. The cache disk is automatically created after you complete the payment.</description></item>
        /// <item><description>If the gateway uses the pay-as-you-go billing method, this operation returns the ID of the task that creates the cache disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayCacheDiskResponse
        /// </returns>
        public async Task<CreateGatewayCacheDiskResponse> CreateGatewayCacheDiskWithOptionsAsync(CreateGatewayCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheDiskCategory))
            {
                query["CacheDiskCategory"] = request.CacheDiskCategory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheDiskSizeInGB))
            {
                query["CacheDiskSizeInGB"] = request.CacheDiskSizeInGB;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PerformanceLevel))
            {
                query["PerformanceLevel"] = request.PerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayCacheDiskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a cache disk for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>If the gateway uses the subscription billing method, this operation returns a buyURL. The cache disk is automatically created after you complete the payment.</description></item>
        /// <item><description>If the gateway uses the pay-as-you-go billing method, this operation returns the ID of the task that creates the cache disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayCacheDiskResponse
        /// </returns>
        public CreateGatewayCacheDiskResponse CreateGatewayCacheDisk(CreateGatewayCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewayCacheDiskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a cache disk for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>If the gateway uses the subscription billing method, this operation returns a buyURL. The cache disk is automatically created after you complete the payment.</description></item>
        /// <item><description>If the gateway uses the pay-as-you-go billing method, this operation returns the ID of the task that creates the cache disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayCacheDiskResponse
        /// </returns>
        public async Task<CreateGatewayCacheDiskResponse> CreateGatewayCacheDiskAsync(CreateGatewayCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewayCacheDiskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a file share on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>A file gateway is deployed and has an unused cache disk.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayFileShareResponse
        /// </returns>
        public CreateGatewayFileShareResponse CreateGatewayFileShareWithOptions(CreateGatewayFileShareRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateGatewayFileShareShrinkRequest request = new CreateGatewayFileShareShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BucketInfos))
            {
                request.BucketInfosShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BucketInfos, "BucketInfos", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessBasedEnumeration))
            {
                query["AccessBasedEnumeration"] = request.AccessBasedEnumeration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendLimit))
            {
                query["BackendLimit"] = request.BackendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BindIPAddr))
            {
                query["BindIPAddr"] = request.BindIPAddr;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Browsable))
            {
                query["Browsable"] = request.Browsable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketInfosShrink))
            {
                query["BucketInfos"] = request.BucketInfosShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketStub))
            {
                query["BucketStub"] = request.BucketStub;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BypassCacheRead))
            {
                query["BypassCacheRead"] = request.BypassCacheRead;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideCmk))
            {
                query["ClientSideCmk"] = request.ClientSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideEncryption))
            {
                query["ClientSideEncryption"] = request.ClientSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectIO))
            {
                query["DirectIO"] = request.DirectIO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DownloadLimit))
            {
                query["DownloadLimit"] = request.DownloadLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FastReclaim))
            {
                query["FastReclaim"] = request.FastReclaim;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrontendLimit))
            {
                query["FrontendLimit"] = request.FrontendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreDelete))
            {
                query["IgnoreDelete"] = request.IgnoreDelete;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InPlace))
            {
                query["InPlace"] = request.InPlace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KmsRotatePeriod))
            {
                query["KmsRotatePeriod"] = request.KmsRotatePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LagPeriod))
            {
                query["LagPeriod"] = request.LagPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NfsV4Optimization))
            {
                query["NfsV4Optimization"] = request.NfsV4Optimization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketRegionId))
            {
                query["OssBucketRegionId"] = request.OssBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketSsl))
            {
                query["OssBucketSsl"] = request.OssBucketSsl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartialSyncPaths))
            {
                query["PartialSyncPaths"] = request.PartialSyncPaths;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PathPrefix))
            {
                query["PathPrefix"] = request.PathPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PollingInterval))
            {
                query["PollingInterval"] = request.PollingInterval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyClientList))
            {
                query["ReadOnlyClientList"] = request.ReadOnlyClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyUserList))
            {
                query["ReadOnlyUserList"] = request.ReadOnlyUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteClientList))
            {
                query["ReadWriteClientList"] = request.ReadWriteClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteUserList))
            {
                query["ReadWriteUserList"] = request.ReadWriteUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSync))
            {
                query["RemoteSync"] = request.RemoteSync;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSyncDownload))
            {
                query["RemoteSyncDownload"] = request.RemoteSyncDownload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideAlgorithm))
            {
                query["ServerSideAlgorithm"] = request.ServerSideAlgorithm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideCmk))
            {
                query["ServerSideCmk"] = request.ServerSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideEncryption))
            {
                query["ServerSideEncryption"] = request.ServerSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareProtocol))
            {
                query["ShareProtocol"] = request.ShareProtocol;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Squash))
            {
                query["Squash"] = request.Squash;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SupportArchive))
            {
                query["SupportArchive"] = request.SupportArchive;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransferAcceleration))
            {
                query["TransferAcceleration"] = request.TransferAcceleration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowsAcl))
            {
                query["WindowsAcl"] = request.WindowsAcl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayFileShareResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a file share on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>A file gateway is deployed and has an unused cache disk.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayFileShareResponse
        /// </returns>
        public async Task<CreateGatewayFileShareResponse> CreateGatewayFileShareWithOptionsAsync(CreateGatewayFileShareRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateGatewayFileShareShrinkRequest request = new CreateGatewayFileShareShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BucketInfos))
            {
                request.BucketInfosShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BucketInfos, "BucketInfos", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessBasedEnumeration))
            {
                query["AccessBasedEnumeration"] = request.AccessBasedEnumeration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendLimit))
            {
                query["BackendLimit"] = request.BackendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BindIPAddr))
            {
                query["BindIPAddr"] = request.BindIPAddr;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Browsable))
            {
                query["Browsable"] = request.Browsable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketInfosShrink))
            {
                query["BucketInfos"] = request.BucketInfosShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketStub))
            {
                query["BucketStub"] = request.BucketStub;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BypassCacheRead))
            {
                query["BypassCacheRead"] = request.BypassCacheRead;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideCmk))
            {
                query["ClientSideCmk"] = request.ClientSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideEncryption))
            {
                query["ClientSideEncryption"] = request.ClientSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectIO))
            {
                query["DirectIO"] = request.DirectIO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DownloadLimit))
            {
                query["DownloadLimit"] = request.DownloadLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FastReclaim))
            {
                query["FastReclaim"] = request.FastReclaim;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrontendLimit))
            {
                query["FrontendLimit"] = request.FrontendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreDelete))
            {
                query["IgnoreDelete"] = request.IgnoreDelete;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InPlace))
            {
                query["InPlace"] = request.InPlace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KmsRotatePeriod))
            {
                query["KmsRotatePeriod"] = request.KmsRotatePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LagPeriod))
            {
                query["LagPeriod"] = request.LagPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NfsV4Optimization))
            {
                query["NfsV4Optimization"] = request.NfsV4Optimization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketRegionId))
            {
                query["OssBucketRegionId"] = request.OssBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketSsl))
            {
                query["OssBucketSsl"] = request.OssBucketSsl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartialSyncPaths))
            {
                query["PartialSyncPaths"] = request.PartialSyncPaths;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PathPrefix))
            {
                query["PathPrefix"] = request.PathPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PollingInterval))
            {
                query["PollingInterval"] = request.PollingInterval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyClientList))
            {
                query["ReadOnlyClientList"] = request.ReadOnlyClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyUserList))
            {
                query["ReadOnlyUserList"] = request.ReadOnlyUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteClientList))
            {
                query["ReadWriteClientList"] = request.ReadWriteClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteUserList))
            {
                query["ReadWriteUserList"] = request.ReadWriteUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSync))
            {
                query["RemoteSync"] = request.RemoteSync;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSyncDownload))
            {
                query["RemoteSyncDownload"] = request.RemoteSyncDownload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideAlgorithm))
            {
                query["ServerSideAlgorithm"] = request.ServerSideAlgorithm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideCmk))
            {
                query["ServerSideCmk"] = request.ServerSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideEncryption))
            {
                query["ServerSideEncryption"] = request.ServerSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareProtocol))
            {
                query["ShareProtocol"] = request.ShareProtocol;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Squash))
            {
                query["Squash"] = request.Squash;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SupportArchive))
            {
                query["SupportArchive"] = request.SupportArchive;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransferAcceleration))
            {
                query["TransferAcceleration"] = request.TransferAcceleration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowsAcl))
            {
                query["WindowsAcl"] = request.WindowsAcl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayFileShareResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a file share on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>A file gateway is deployed and has an unused cache disk.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayFileShareResponse
        /// </returns>
        public CreateGatewayFileShareResponse CreateGatewayFileShare(CreateGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewayFileShareWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a file share on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>A file gateway is deployed and has an unused cache disk.</description></item>
        /// <item><description>You have an Object Storage Service (OSS) bucket.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayFileShareResponse
        /// </returns>
        public async Task<CreateGatewayFileShareResponse> CreateGatewayFileShareAsync(CreateGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewayFileShareWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayLoggingResponse
        /// </returns>
        public CreateGatewayLoggingResponse CreateGatewayLoggingWithOptions(CreateGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SlsLogstore))
            {
                query["SlsLogstore"] = request.SlsLogstore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SlsProject))
            {
                query["SlsProject"] = request.SlsProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayLoggingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayLoggingResponse
        /// </returns>
        public async Task<CreateGatewayLoggingResponse> CreateGatewayLoggingWithOptionsAsync(CreateGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SlsLogstore))
            {
                query["SlsLogstore"] = request.SlsLogstore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SlsProject))
            {
                query["SlsProject"] = request.SlsProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewayLoggingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayLoggingResponse
        /// </returns>
        public CreateGatewayLoggingResponse CreateGatewayLogging(CreateGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewayLoggingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewayLoggingResponse
        /// </returns>
        public async Task<CreateGatewayLoggingResponse> CreateGatewayLoggingAsync(CreateGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewayLoggingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an SMB user to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>If your Cloud Storage Gateway is connected to an AD server, this operation fails. In this case, you can create an SMB user on the AD server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewaySMBUserRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewaySMBUserResponse
        /// </returns>
        public CreateGatewaySMBUserResponse CreateGatewaySMBUserWithOptions(CreateGatewaySMBUserRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["Password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewaySMBUser",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewaySMBUserResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an SMB user to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>If your Cloud Storage Gateway is connected to an AD server, this operation fails. In this case, you can create an SMB user on the AD server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewaySMBUserRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewaySMBUserResponse
        /// </returns>
        public async Task<CreateGatewaySMBUserResponse> CreateGatewaySMBUserWithOptionsAsync(CreateGatewaySMBUserRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["Password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGatewaySMBUser",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGatewaySMBUserResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an SMB user to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>If your Cloud Storage Gateway is connected to an AD server, this operation fails. In this case, you can create an SMB user on the AD server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewaySMBUserRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewaySMBUserResponse
        /// </returns>
        public CreateGatewaySMBUserResponse CreateGatewaySMBUser(CreateGatewaySMBUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateGatewaySMBUserWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an SMB user to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>If your Cloud Storage Gateway is connected to an AD server, this operation fails. In this case, you can create an SMB user on the AD server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateGatewaySMBUserRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGatewaySMBUserResponse
        /// </returns>
        public async Task<CreateGatewaySMBUserResponse> CreateGatewaySMBUserAsync(CreateGatewaySMBUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateGatewaySMBUserWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateStorageBundleResponse
        /// </returns>
        public CreateStorageBundleResponse CreateStorageBundleWithOptions(CreateStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendBucketRegionId))
            {
                query["BackendBucketRegionId"] = request.BackendBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateStorageBundleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateStorageBundleResponse
        /// </returns>
        public async Task<CreateStorageBundleResponse> CreateStorageBundleWithOptionsAsync(CreateStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendBucketRegionId))
            {
                query["BackendBucketRegionId"] = request.BackendBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateStorageBundleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateStorageBundleResponse
        /// </returns>
        public CreateStorageBundleResponse CreateStorageBundle(CreateStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateStorageBundleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateStorageBundleResponse
        /// </returns>
        public async Task<CreateStorageBundleResponse> CreateStorageBundleAsync(CreateStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateStorageBundleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExpressSyncResponse
        /// </returns>
        public DeleteExpressSyncResponse DeleteExpressSyncWithOptions(DeleteExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExpressSyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExpressSyncResponse
        /// </returns>
        public async Task<DeleteExpressSyncResponse> DeleteExpressSyncWithOptionsAsync(DeleteExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExpressSyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExpressSyncResponse
        /// </returns>
        public DeleteExpressSyncResponse DeleteExpressSync(DeleteExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteExpressSyncWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExpressSyncResponse
        /// </returns>
        public async Task<DeleteExpressSyncResponse> DeleteExpressSyncAsync(DeleteExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteExpressSyncWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pay-as-you-go gateway from its associated cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following when you invoke this operation:</para>
        /// <list type="bullet">
        /// <item><description>You can delete only pay-as-you-go gateways.</description></item>
        /// <item><description>You can delete only gateways that are in the initialization (Initialized), Activated, Running, Unknown, Failed, or Stopped state.</description></item>
        /// <item><description>If you have deleted the instance in the Cloud Storage Gateway console but the instance is still displayed in the Resource Management console, this may be caused by cached information or synchronization delays. Wait a moment for the system to automatically update the status. If the status is not updated after a long time, try refreshing the page or wait for automatic synchronization.<remarks>
        /// <para>Warning: Deleting a gateway causes a break in your business and data synchronization. Proceed with caution.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayResponse
        /// </returns>
        public DeleteGatewayResponse DeleteGatewayWithOptions(DeleteGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasonDetail))
            {
                query["ReasonDetail"] = request.ReasonDetail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasonType))
            {
                query["ReasonType"] = request.ReasonType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pay-as-you-go gateway from its associated cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following when you invoke this operation:</para>
        /// <list type="bullet">
        /// <item><description>You can delete only pay-as-you-go gateways.</description></item>
        /// <item><description>You can delete only gateways that are in the initialization (Initialized), Activated, Running, Unknown, Failed, or Stopped state.</description></item>
        /// <item><description>If you have deleted the instance in the Cloud Storage Gateway console but the instance is still displayed in the Resource Management console, this may be caused by cached information or synchronization delays. Wait a moment for the system to automatically update the status. If the status is not updated after a long time, try refreshing the page or wait for automatic synchronization.<remarks>
        /// <para>Warning: Deleting a gateway causes a break in your business and data synchronization. Proceed with caution.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayResponse
        /// </returns>
        public async Task<DeleteGatewayResponse> DeleteGatewayWithOptionsAsync(DeleteGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasonDetail))
            {
                query["ReasonDetail"] = request.ReasonDetail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasonType))
            {
                query["ReasonType"] = request.ReasonType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pay-as-you-go gateway from its associated cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following when you invoke this operation:</para>
        /// <list type="bullet">
        /// <item><description>You can delete only pay-as-you-go gateways.</description></item>
        /// <item><description>You can delete only gateways that are in the initialization (Initialized), Activated, Running, Unknown, Failed, or Stopped state.</description></item>
        /// <item><description>If you have deleted the instance in the Cloud Storage Gateway console but the instance is still displayed in the Resource Management console, this may be caused by cached information or synchronization delays. Wait a moment for the system to automatically update the status. If the status is not updated after a long time, try refreshing the page or wait for automatic synchronization.<remarks>
        /// <para>Warning: Deleting a gateway causes a break in your business and data synchronization. Proceed with caution.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayResponse
        /// </returns>
        public DeleteGatewayResponse DeleteGateway(DeleteGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a pay-as-you-go gateway from its associated cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following when you invoke this operation:</para>
        /// <list type="bullet">
        /// <item><description>You can delete only pay-as-you-go gateways.</description></item>
        /// <item><description>You can delete only gateways that are in the initialization (Initialized), Activated, Running, Unknown, Failed, or Stopped state.</description></item>
        /// <item><description>If you have deleted the instance in the Cloud Storage Gateway console but the instance is still displayed in the Resource Management console, this may be caused by cached information or synchronization delays. Wait a moment for the system to automatically update the status. If the status is not updated after a long time, try refreshing the page or wait for automatic synchronization.<remarks>
        /// <para>Warning: Deleting a gateway causes a break in your business and data synchronization. Proceed with caution.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayResponse
        /// </returns>
        public async Task<DeleteGatewayResponse> DeleteGatewayAsync(DeleteGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified block volume of a block gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGatewayBlockVolumesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayBlockVolumesResponse
        /// </returns>
        public DeleteGatewayBlockVolumesResponse DeleteGatewayBlockVolumesWithOptions(DeleteGatewayBlockVolumesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsSourceDeletion))
            {
                query["IsSourceDeletion"] = request.IsSourceDeletion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayBlockVolumes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayBlockVolumesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified block volume of a block gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGatewayBlockVolumesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayBlockVolumesResponse
        /// </returns>
        public async Task<DeleteGatewayBlockVolumesResponse> DeleteGatewayBlockVolumesWithOptionsAsync(DeleteGatewayBlockVolumesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsSourceDeletion))
            {
                query["IsSourceDeletion"] = request.IsSourceDeletion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayBlockVolumes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayBlockVolumesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified block volume of a block gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGatewayBlockVolumesRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayBlockVolumesResponse
        /// </returns>
        public DeleteGatewayBlockVolumesResponse DeleteGatewayBlockVolumes(DeleteGatewayBlockVolumesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewayBlockVolumesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified block volume of a block gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGatewayBlockVolumesRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayBlockVolumesResponse
        /// </returns>
        public async Task<DeleteGatewayBlockVolumesResponse> DeleteGatewayBlockVolumesAsync(DeleteGatewayBlockVolumesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewayBlockVolumesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a cache disk from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>You can delete only pay-as-you-go cache disks.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayCacheDiskResponse
        /// </returns>
        public DeleteGatewayCacheDiskResponse DeleteGatewayCacheDiskWithOptions(DeleteGatewayCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheId))
            {
                query["CacheId"] = request.CacheId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayCacheDiskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a cache disk from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>You can delete only pay-as-you-go cache disks.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayCacheDiskResponse
        /// </returns>
        public async Task<DeleteGatewayCacheDiskResponse> DeleteGatewayCacheDiskWithOptionsAsync(DeleteGatewayCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheId))
            {
                query["CacheId"] = request.CacheId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayCacheDiskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a cache disk from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>You can delete only pay-as-you-go cache disks.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayCacheDiskResponse
        /// </returns>
        public DeleteGatewayCacheDiskResponse DeleteGatewayCacheDisk(DeleteGatewayCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewayCacheDiskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a cache disk from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>This operation is valid only for online gateways.</description></item>
        /// <item><description>You can delete only pay-as-you-go cache disks.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayCacheDiskResponse
        /// </returns>
        public async Task<DeleteGatewayCacheDiskResponse> DeleteGatewayCacheDiskAsync(DeleteGatewayCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewayCacheDiskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes one or more file shares from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <remarks>
        /// <para>Warning: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Deleting a file share interrupts services and data synchronization. Use this operation with caution.</description></item>
        /// <item><description>Before you delete a Network File System (NFS) share, unmount it from the client. If you delete the share or the gateway before you unmount it, the mount target cannot be unmounted. Subsequent operations on the mount directory will freeze or become unresponsive.</description></item>
        /// <item><description>Deleting a file share does not stop billing for the gateway. If you no longer need the gateway, call the <a href="https://help.aliyun.com/zh/csg/developer-reference/api-sgw-2018-05-11-deletegateway?spm=a2c4g.11186623.help-menu-53923.d_5_1_3_1_3.15947491Vl7Ja9%5C&scm=20140722.H_2874297._.OR_help-T_cn~zh-V_1">DeleteGateway</a> operation to delete the gateway and avoid further charges.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayFileSharesResponse
        /// </returns>
        public DeleteGatewayFileSharesResponse DeleteGatewayFileSharesWithOptions(DeleteGatewayFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Force))
            {
                query["Force"] = request.Force;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayFileSharesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes one or more file shares from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <remarks>
        /// <para>Warning: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Deleting a file share interrupts services and data synchronization. Use this operation with caution.</description></item>
        /// <item><description>Before you delete a Network File System (NFS) share, unmount it from the client. If you delete the share or the gateway before you unmount it, the mount target cannot be unmounted. Subsequent operations on the mount directory will freeze or become unresponsive.</description></item>
        /// <item><description>Deleting a file share does not stop billing for the gateway. If you no longer need the gateway, call the <a href="https://help.aliyun.com/zh/csg/developer-reference/api-sgw-2018-05-11-deletegateway?spm=a2c4g.11186623.help-menu-53923.d_5_1_3_1_3.15947491Vl7Ja9%5C&scm=20140722.H_2874297._.OR_help-T_cn~zh-V_1">DeleteGateway</a> operation to delete the gateway and avoid further charges.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayFileSharesResponse
        /// </returns>
        public async Task<DeleteGatewayFileSharesResponse> DeleteGatewayFileSharesWithOptionsAsync(DeleteGatewayFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Force))
            {
                query["Force"] = request.Force;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayFileSharesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes one or more file shares from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <remarks>
        /// <para>Warning: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Deleting a file share interrupts services and data synchronization. Use this operation with caution.</description></item>
        /// <item><description>Before you delete a Network File System (NFS) share, unmount it from the client. If you delete the share or the gateway before you unmount it, the mount target cannot be unmounted. Subsequent operations on the mount directory will freeze or become unresponsive.</description></item>
        /// <item><description>Deleting a file share does not stop billing for the gateway. If you no longer need the gateway, call the <a href="https://help.aliyun.com/zh/csg/developer-reference/api-sgw-2018-05-11-deletegateway?spm=a2c4g.11186623.help-menu-53923.d_5_1_3_1_3.15947491Vl7Ja9%5C&scm=20140722.H_2874297._.OR_help-T_cn~zh-V_1">DeleteGateway</a> operation to delete the gateway and avoid further charges.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayFileSharesResponse
        /// </returns>
        public DeleteGatewayFileSharesResponse DeleteGatewayFileShares(DeleteGatewayFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewayFileSharesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes one or more file shares from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <remarks>
        /// <para>Warning: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Deleting a file share interrupts services and data synchronization. Use this operation with caution.</description></item>
        /// <item><description>Before you delete a Network File System (NFS) share, unmount it from the client. If you delete the share or the gateway before you unmount it, the mount target cannot be unmounted. Subsequent operations on the mount directory will freeze or become unresponsive.</description></item>
        /// <item><description>Deleting a file share does not stop billing for the gateway. If you no longer need the gateway, call the <a href="https://help.aliyun.com/zh/csg/developer-reference/api-sgw-2018-05-11-deletegateway?spm=a2c4g.11186623.help-menu-53923.d_5_1_3_1_3.15947491Vl7Ja9%5C&scm=20140722.H_2874297._.OR_help-T_cn~zh-V_1">DeleteGateway</a> operation to delete the gateway and avoid further charges.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayFileSharesResponse
        /// </returns>
        public async Task<DeleteGatewayFileSharesResponse> DeleteGatewayFileSharesAsync(DeleteGatewayFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewayFileSharesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:</para>
        /// <list type="bullet">
        /// <item><description>If you no longer need the log monitoring feature, you can call this operation to delete the specified log monitoring.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and created gateway log monitoring.</description></item>
        /// <item><description>You can delete gateway log monitoring only when its status is Enabled or Disabled.
        ///  &lt;props=&quot;china&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/en/csg/developer-reference/api-describegatewaylogging">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.&lt;props=&quot;intl&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/zh/csg/developer-reference/api-describegatewaylogging?spm=a2c63.p38356.0.0.19107582L1BU5t">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayLoggingResponse
        /// </returns>
        public DeleteGatewayLoggingResponse DeleteGatewayLoggingWithOptions(DeleteGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayLoggingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:</para>
        /// <list type="bullet">
        /// <item><description>If you no longer need the log monitoring feature, you can call this operation to delete the specified log monitoring.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and created gateway log monitoring.</description></item>
        /// <item><description>You can delete gateway log monitoring only when its status is Enabled or Disabled.
        ///  &lt;props=&quot;china&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/en/csg/developer-reference/api-describegatewaylogging">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.&lt;props=&quot;intl&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/zh/csg/developer-reference/api-describegatewaylogging?spm=a2c63.p38356.0.0.19107582L1BU5t">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayLoggingResponse
        /// </returns>
        public async Task<DeleteGatewayLoggingResponse> DeleteGatewayLoggingWithOptionsAsync(DeleteGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewayLoggingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:</para>
        /// <list type="bullet">
        /// <item><description>If you no longer need the log monitoring feature, you can call this operation to delete the specified log monitoring.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and created gateway log monitoring.</description></item>
        /// <item><description>You can delete gateway log monitoring only when its status is Enabled or Disabled.
        ///  &lt;props=&quot;china&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/en/csg/developer-reference/api-describegatewaylogging">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.&lt;props=&quot;intl&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/zh/csg/developer-reference/api-describegatewaylogging?spm=a2c63.p38356.0.0.19107582L1BU5t">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayLoggingResponse
        /// </returns>
        public DeleteGatewayLoggingResponse DeleteGatewayLogging(DeleteGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewayLoggingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes gateway log monitoring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:</para>
        /// <list type="bullet">
        /// <item><description>If you no longer need the log monitoring feature, you can call this operation to delete the specified log monitoring.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and created gateway log monitoring.</description></item>
        /// <item><description>You can delete gateway log monitoring only when its status is Enabled or Disabled.
        ///  &lt;props=&quot;china&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/en/csg/developer-reference/api-describegatewaylogging">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.&lt;props=&quot;intl&quot;&gt;- You can call the <a href="https://www.alibabacloud.com/help/zh/csg/developer-reference/api-describegatewaylogging?spm=a2c63.p38356.0.0.19107582L1BU5t">DescribeGatewayLogging</a> operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewayLoggingResponse
        /// </returns>
        public async Task<DeleteGatewayLoggingResponse> DeleteGatewayLoggingAsync(DeleteGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewayLoggingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified SMB user from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description><para>Make sure that you have created a Cloud Storage Gateway. If you have not created one, you can call the CreateGateway operation to create a Cloud Storage Gateway.</para>
        /// </description></item>
        /// <item><description><para>If your Cloud Storage Gateway is connected to an AD server, this operation will fail. In this case, you can delete the SMB user on the AD server.</para>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewaySMBUserRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewaySMBUserResponse
        /// </returns>
        public DeleteGatewaySMBUserResponse DeleteGatewaySMBUserWithOptions(DeleteGatewaySMBUserRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewaySMBUser",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewaySMBUserResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified SMB user from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description><para>Make sure that you have created a Cloud Storage Gateway. If you have not created one, you can call the CreateGateway operation to create a Cloud Storage Gateway.</para>
        /// </description></item>
        /// <item><description><para>If your Cloud Storage Gateway is connected to an AD server, this operation will fail. In this case, you can delete the SMB user on the AD server.</para>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewaySMBUserRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewaySMBUserResponse
        /// </returns>
        public async Task<DeleteGatewaySMBUserResponse> DeleteGatewaySMBUserWithOptionsAsync(DeleteGatewaySMBUserRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGatewaySMBUser",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteGatewaySMBUserResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified SMB user from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description><para>Make sure that you have created a Cloud Storage Gateway. If you have not created one, you can call the CreateGateway operation to create a Cloud Storage Gateway.</para>
        /// </description></item>
        /// <item><description><para>If your Cloud Storage Gateway is connected to an AD server, this operation will fail. In this case, you can delete the SMB user on the AD server.</para>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewaySMBUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewaySMBUserResponse
        /// </returns>
        public DeleteGatewaySMBUserResponse DeleteGatewaySMBUser(DeleteGatewaySMBUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteGatewaySMBUserWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified SMB user from a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description><para>Make sure that you have created a Cloud Storage Gateway. If you have not created one, you can call the CreateGateway operation to create a Cloud Storage Gateway.</para>
        /// </description></item>
        /// <item><description><para>If your Cloud Storage Gateway is connected to an AD server, this operation will fail. In this case, you can delete the SMB user on the AD server.</para>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteGatewaySMBUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGatewaySMBUserResponse
        /// </returns>
        public async Task<DeleteGatewaySMBUserResponse> DeleteGatewaySMBUserAsync(DeleteGatewaySMBUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteGatewaySMBUserWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified gateway cluster. If the gateway cluster contains online or offline cloud storage gateways, delete all gateways before deleting the gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteStorageBundleResponse
        /// </returns>
        public DeleteStorageBundleResponse DeleteStorageBundleWithOptions(DeleteStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteStorageBundleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified gateway cluster. If the gateway cluster contains online or offline cloud storage gateways, delete all gateways before deleting the gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteStorageBundleResponse
        /// </returns>
        public async Task<DeleteStorageBundleResponse> DeleteStorageBundleWithOptionsAsync(DeleteStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteStorageBundleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified gateway cluster. If the gateway cluster contains online or offline cloud storage gateways, delete all gateways before deleting the gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteStorageBundleResponse
        /// </returns>
        public DeleteStorageBundleResponse DeleteStorageBundle(DeleteStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteStorageBundleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified gateway cluster. If the gateway cluster contains online or offline cloud storage gateways, delete all gateways before deleting the gateway cluster.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteStorageBundleResponse
        /// </returns>
        public async Task<DeleteStorageBundleResponse> DeleteStorageBundleAsync(DeleteStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteStorageBundleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DeployGateway operation to deploy a pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>This operation supports only pay-as-you-go cloud-based file gateways.</description></item>
        /// <item><description>You can deploy only cloud-based file gateways that are in the Initialized status.</description></item>
        /// <item><description>After the gateway is deployed, you can call the DescribeGateway operation to query the status of the gateway. The gateway is successfully deployed if its status is Running.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeployGatewayResponse
        /// </returns>
        public DeployGatewayResponse DeployGatewayWithOptions(DeployGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeployGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeployGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DeployGateway operation to deploy a pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>This operation supports only pay-as-you-go cloud-based file gateways.</description></item>
        /// <item><description>You can deploy only cloud-based file gateways that are in the Initialized status.</description></item>
        /// <item><description>After the gateway is deployed, you can call the DescribeGateway operation to query the status of the gateway. The gateway is successfully deployed if its status is Running.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeployGatewayResponse
        /// </returns>
        public async Task<DeployGatewayResponse> DeployGatewayWithOptionsAsync(DeployGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeployGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeployGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DeployGateway operation to deploy a pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>This operation supports only pay-as-you-go cloud-based file gateways.</description></item>
        /// <item><description>You can deploy only cloud-based file gateways that are in the Initialized status.</description></item>
        /// <item><description>After the gateway is deployed, you can call the DescribeGateway operation to query the status of the gateway. The gateway is successfully deployed if its status is Running.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DeployGatewayResponse
        /// </returns>
        public DeployGatewayResponse DeployGateway(DeployGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeployGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DeployGateway operation to deploy a pay-as-you-go gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>This operation supports only pay-as-you-go cloud-based file gateways.</description></item>
        /// <item><description>You can deploy only cloud-based file gateways that are in the Initialized status.</description></item>
        /// <item><description>After the gateway is deployed, you can call the DescribeGateway operation to query the status of the gateway. The gateway is successfully deployed if its status is Running.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DeployGatewayResponse
        /// </returns>
        public async Task<DeployGatewayResponse> DeployGatewayAsync(DeployGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeployGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the account configuration information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAccountConfigRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAccountConfigResponse
        /// </returns>
        public DescribeAccountConfigResponse DescribeAccountConfigWithOptions(DescribeAccountConfigRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeAccountConfig",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAccountConfigResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the account configuration information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAccountConfigRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAccountConfigResponse
        /// </returns>
        public async Task<DescribeAccountConfigResponse> DescribeAccountConfigWithOptionsAsync(DescribeAccountConfigRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeAccountConfig",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAccountConfigResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the account configuration information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAccountConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAccountConfigResponse
        /// </returns>
        public DescribeAccountConfigResponse DescribeAccountConfig(DescribeAccountConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeAccountConfigWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the account configuration information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAccountConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAccountConfigResponse
        /// </returns>
        public async Task<DescribeAccountConfigResponse> DescribeAccountConfigAsync(DescribeAccountConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeAccountConfigWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries for shares that are associated with an express synchronization group or can be added to the group. The returned information includes details such as the gateway name, cluster ID, and share name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncSharesResponse
        /// </returns>
        public DescribeExpressSyncSharesResponse DescribeExpressSyncSharesWithOptions(DescribeExpressSyncSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncIds))
            {
                query["ExpressSyncIds"] = request.ExpressSyncIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsExternal))
            {
                query["IsExternal"] = request.IsExternal;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeExpressSyncShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeExpressSyncSharesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries for shares that are associated with an express synchronization group or can be added to the group. The returned information includes details such as the gateway name, cluster ID, and share name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncSharesResponse
        /// </returns>
        public async Task<DescribeExpressSyncSharesResponse> DescribeExpressSyncSharesWithOptionsAsync(DescribeExpressSyncSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncIds))
            {
                query["ExpressSyncIds"] = request.ExpressSyncIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsExternal))
            {
                query["IsExternal"] = request.IsExternal;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeExpressSyncShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeExpressSyncSharesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries for shares that are associated with an express synchronization group or can be added to the group. The returned information includes details such as the gateway name, cluster ID, and share name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncSharesResponse
        /// </returns>
        public DescribeExpressSyncSharesResponse DescribeExpressSyncShares(DescribeExpressSyncSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeExpressSyncSharesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries for shares that are associated with an express synchronization group or can be added to the group. The returned information includes details such as the gateway name, cluster ID, and share name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncSharesResponse
        /// </returns>
        public async Task<DescribeExpressSyncSharesResponse> DescribeExpressSyncSharesAsync(DescribeExpressSyncSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeExpressSyncSharesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of express synchronization groups, including the express synchronization group name, express synchronization group ID, and bucket name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncsResponse
        /// </returns>
        public DescribeExpressSyncsResponse DescribeExpressSyncsWithOptions(DescribeExpressSyncsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketPrefix))
            {
                query["BucketPrefix"] = request.BucketPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeExpressSyncs",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeExpressSyncsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of express synchronization groups, including the express synchronization group name, express synchronization group ID, and bucket name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncsResponse
        /// </returns>
        public async Task<DescribeExpressSyncsResponse> DescribeExpressSyncsWithOptionsAsync(DescribeExpressSyncsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketPrefix))
            {
                query["BucketPrefix"] = request.BucketPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeExpressSyncs",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeExpressSyncsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of express synchronization groups, including the express synchronization group name, express synchronization group ID, and bucket name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncsResponse
        /// </returns>
        public DescribeExpressSyncsResponse DescribeExpressSyncs(DescribeExpressSyncsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeExpressSyncsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of express synchronization groups, including the express synchronization group name, express synchronization group ID, and bucket name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeExpressSyncsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeExpressSyncsResponse
        /// </returns>
        public async Task<DescribeExpressSyncsResponse> DescribeExpressSyncsAsync(DescribeExpressSyncsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeExpressSyncsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a specified gateway, including details such as the gateway status and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before calling this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before calling this operation.</para>
        /// <list type="bullet">
        /// <item><description>If you need to purchase a gateway, you can use the purchase URL or renewal URL returned by this operation to purchase or renew the gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayResponse
        /// </returns>
        public DescribeGatewayResponse DescribeGatewayWithOptions(DescribeGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a specified gateway, including details such as the gateway status and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before calling this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before calling this operation.</para>
        /// <list type="bullet">
        /// <item><description>If you need to purchase a gateway, you can use the purchase URL or renewal URL returned by this operation to purchase or renew the gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayResponse
        /// </returns>
        public async Task<DescribeGatewayResponse> DescribeGatewayWithOptionsAsync(DescribeGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a specified gateway, including details such as the gateway status and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before calling this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before calling this operation.</para>
        /// <list type="bullet">
        /// <item><description>If you need to purchase a gateway, you can use the purchase URL or renewal URL returned by this operation to purchase or renew the gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayResponse
        /// </returns>
        public DescribeGatewayResponse DescribeGateway(DescribeGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a specified gateway, including details such as the gateway status and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>Take note of the following items when you call this operation:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before calling this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods and pricing of Cloud Storage Gateway before calling this operation.</para>
        /// <list type="bullet">
        /// <item><description>If you need to purchase a gateway, you can use the purchase URL or renewal URL returned by this operation to purchase or renew the gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayResponse
        /// </returns>
        public async Task<DescribeGatewayResponse> DescribeGatewayAsync(DescribeGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the AD server information configured on the gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayADInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayADInfoResponse
        /// </returns>
        public DescribeGatewayADInfoResponse DescribeGatewayADInfoWithOptions(DescribeGatewayADInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayADInfo",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayADInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the AD server information configured on the gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayADInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayADInfoResponse
        /// </returns>
        public async Task<DescribeGatewayADInfoResponse> DescribeGatewayADInfoWithOptionsAsync(DescribeGatewayADInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayADInfo",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayADInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the AD server information configured on the gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayADInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayADInfoResponse
        /// </returns>
        public DescribeGatewayADInfoResponse DescribeGatewayADInfo(DescribeGatewayADInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayADInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the AD server information configured on the gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayADInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayADInfoResponse
        /// </returns>
        public async Task<DescribeGatewayADInfoResponse> DescribeGatewayADInfoAsync(DescribeGatewayADInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayADInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries details about iSCSI gateway volumes, such as operation status, data transfer, address, capacity, port, CHAP, OSS Bucket SSL, LUN ID, and volume status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>**</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayBlockVolumesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayBlockVolumesResponse
        /// </returns>
        public DescribeGatewayBlockVolumesResponse DescribeGatewayBlockVolumesWithOptions(DescribeGatewayBlockVolumesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refresh))
            {
                query["Refresh"] = request.Refresh;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayBlockVolumes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayBlockVolumesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries details about iSCSI gateway volumes, such as operation status, data transfer, address, capacity, port, CHAP, OSS Bucket SSL, LUN ID, and volume status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>**</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayBlockVolumesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayBlockVolumesResponse
        /// </returns>
        public async Task<DescribeGatewayBlockVolumesResponse> DescribeGatewayBlockVolumesWithOptionsAsync(DescribeGatewayBlockVolumesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refresh))
            {
                query["Refresh"] = request.Refresh;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayBlockVolumes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayBlockVolumesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries details about iSCSI gateway volumes, such as operation status, data transfer, address, capacity, port, CHAP, OSS Bucket SSL, LUN ID, and volume status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>**</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayBlockVolumesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayBlockVolumesResponse
        /// </returns>
        public DescribeGatewayBlockVolumesResponse DescribeGatewayBlockVolumes(DescribeGatewayBlockVolumesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayBlockVolumesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries details about iSCSI gateway volumes, such as operation status, data transfer, address, capacity, port, CHAP, OSS Bucket SSL, LUN ID, and volume status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>**</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayBlockVolumesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayBlockVolumesResponse
        /// </returns>
        public async Task<DescribeGatewayBlockVolumesResponse> DescribeGatewayBlockVolumesAsync(DescribeGatewayBlockVolumesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayBlockVolumesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about cache disks, such as size and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">prices</a> of Cloud Storage Gateway.
        /// &lt;props=&quot;intl&quot;&gt;</description></item>
        /// <item><description>Make sure that you understand the billing methods and prices of Cloud Storage Gateway.</description></item>
        /// <item><description>You can use the renewal link that is returned by this operation to renew your gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayCachesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCachesResponse
        /// </returns>
        public DescribeGatewayCachesResponse DescribeGatewayCachesWithOptions(DescribeGatewayCachesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayCaches",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayCachesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about cache disks, such as size and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">prices</a> of Cloud Storage Gateway.
        /// &lt;props=&quot;intl&quot;&gt;</description></item>
        /// <item><description>Make sure that you understand the billing methods and prices of Cloud Storage Gateway.</description></item>
        /// <item><description>You can use the renewal link that is returned by this operation to renew your gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayCachesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCachesResponse
        /// </returns>
        public async Task<DescribeGatewayCachesResponse> DescribeGatewayCachesWithOptionsAsync(DescribeGatewayCachesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayCaches",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayCachesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about cache disks, such as size and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">prices</a> of Cloud Storage Gateway.
        /// &lt;props=&quot;intl&quot;&gt;</description></item>
        /// <item><description>Make sure that you understand the billing methods and prices of Cloud Storage Gateway.</description></item>
        /// <item><description>You can use the renewal link that is returned by this operation to renew your gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayCachesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCachesResponse
        /// </returns>
        public DescribeGatewayCachesResponse DescribeGatewayCaches(DescribeGatewayCachesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayCachesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about cache disks, such as size and type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>Make sure that you understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">prices</a> of Cloud Storage Gateway.
        /// &lt;props=&quot;intl&quot;&gt;</description></item>
        /// <item><description>Make sure that you understand the billing methods and prices of Cloud Storage Gateway.</description></item>
        /// <item><description>You can use the renewal link that is returned by this operation to renew your gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewayCachesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCachesResponse
        /// </returns>
        public async Task<DescribeGatewayCachesResponse> DescribeGatewayCachesAsync(DescribeGatewayCachesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayCachesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCategoriesResponse
        /// </returns>
        public DescribeGatewayCategoriesResponse DescribeGatewayCategoriesWithOptions(DescribeGatewayCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayLocation))
            {
                query["GatewayLocation"] = request.GatewayLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayCategories",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayCategoriesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCategoriesResponse
        /// </returns>
        public async Task<DescribeGatewayCategoriesResponse> DescribeGatewayCategoriesWithOptionsAsync(DescribeGatewayCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayLocation))
            {
                query["GatewayLocation"] = request.GatewayLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayCategories",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayCategoriesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCategoriesResponse
        /// </returns>
        public DescribeGatewayCategoriesResponse DescribeGatewayCategories(DescribeGatewayCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayCategoriesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayCategoriesResponse
        /// </returns>
        public async Task<DescribeGatewayCategoriesResponse> DescribeGatewayCategoriesAsync(DescribeGatewayCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayCategoriesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available gateway editions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayClassesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayClassesResponse
        /// </returns>
        public DescribeGatewayClassesResponse DescribeGatewayClassesWithOptions(DescribeGatewayClassesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayClasses",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayClassesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available gateway editions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayClassesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayClassesResponse
        /// </returns>
        public async Task<DescribeGatewayClassesResponse> DescribeGatewayClassesWithOptionsAsync(DescribeGatewayClassesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayClasses",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayClassesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available gateway editions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayClassesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayClassesResponse
        /// </returns>
        public DescribeGatewayClassesResponse DescribeGatewayClasses(DescribeGatewayClassesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayClassesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available gateway editions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayClassesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayClassesResponse
        /// </returns>
        public async Task<DescribeGatewayClassesResponse> DescribeGatewayClassesAsync(DescribeGatewayClassesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayClassesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeGatewayDNS operation to query the DNS servers that are configured on a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayDNSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayDNSResponse
        /// </returns>
        public DescribeGatewayDNSResponse DescribeGatewayDNSWithOptions(DescribeGatewayDNSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayDNS",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayDNSResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeGatewayDNS operation to query the DNS servers that are configured on a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayDNSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayDNSResponse
        /// </returns>
        public async Task<DescribeGatewayDNSResponse> DescribeGatewayDNSWithOptionsAsync(DescribeGatewayDNSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayDNS",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayDNSResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeGatewayDNS operation to query the DNS servers that are configured on a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayDNSRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayDNSResponse
        /// </returns>
        public DescribeGatewayDNSResponse DescribeGatewayDNS(DescribeGatewayDNSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayDNSWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeGatewayDNS operation to query the DNS servers that are configured on a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayDNSRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayDNSResponse
        /// </returns>
        public async Task<DescribeGatewayDNSResponse> DescribeGatewayDNSAsync(DescribeGatewayDNSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayDNSWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the configuration information of file shares on a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileSharesResponse
        /// </returns>
        public DescribeGatewayFileSharesResponse DescribeGatewayFileSharesWithOptions(DescribeGatewayFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refresh))
            {
                query["Refresh"] = request.Refresh;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayFileSharesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the configuration information of file shares on a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileSharesResponse
        /// </returns>
        public async Task<DescribeGatewayFileSharesResponse> DescribeGatewayFileSharesWithOptionsAsync(DescribeGatewayFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refresh))
            {
                query["Refresh"] = request.Refresh;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayFileSharesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the configuration information of file shares on a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileSharesResponse
        /// </returns>
        public DescribeGatewayFileSharesResponse DescribeGatewayFileShares(DescribeGatewayFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayFileSharesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the configuration information of file shares on a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileSharesResponse
        /// </returns>
        public async Task<DescribeGatewayFileSharesResponse> DescribeGatewayFileSharesAsync(DescribeGatewayFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayFileSharesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a single file in a file gateway\&quot;s file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileStatusResponse
        /// </returns>
        public DescribeGatewayFileStatusResponse DescribeGatewayFileStatusWithOptions(DescribeGatewayFileStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilePath))
            {
                query["FilePath"] = request.FilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayFileStatus",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayFileStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a single file in a file gateway\&quot;s file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileStatusResponse
        /// </returns>
        public async Task<DescribeGatewayFileStatusResponse> DescribeGatewayFileStatusWithOptionsAsync(DescribeGatewayFileStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilePath))
            {
                query["FilePath"] = request.FilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayFileStatus",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayFileStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a single file in a file gateway\&quot;s file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileStatusResponse
        /// </returns>
        public DescribeGatewayFileStatusResponse DescribeGatewayFileStatus(DescribeGatewayFileStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayFileStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a single file in a file gateway\&quot;s file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayFileStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayFileStatusResponse
        /// </returns>
        public async Task<DescribeGatewayFileStatusResponse> DescribeGatewayFileStatusAsync(DescribeGatewayFileStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayFileStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about on-premises gateway images, including the names and descriptions of the images.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayImagesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayImagesResponse
        /// </returns>
        public DescribeGatewayImagesResponse DescribeGatewayImagesWithOptions(DescribeGatewayImagesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Action = "DescribeGatewayImages",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayImagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about on-premises gateway images, including the names and descriptions of the images.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayImagesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayImagesResponse
        /// </returns>
        public async Task<DescribeGatewayImagesResponse> DescribeGatewayImagesWithOptionsAsync(DescribeGatewayImagesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Action = "DescribeGatewayImages",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayImagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about on-premises gateway images, including the names and descriptions of the images.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayImagesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayImagesResponse
        /// </returns>
        public DescribeGatewayImagesResponse DescribeGatewayImages(DescribeGatewayImagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayImagesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about on-premises gateway images, including the names and descriptions of the images.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayImagesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayImagesResponse
        /// </returns>
        public async Task<DescribeGatewayImagesResponse> DescribeGatewayImagesAsync(DescribeGatewayImagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayImagesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of gateway locations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLocationsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLocationsResponse
        /// </returns>
        public DescribeGatewayLocationsResponse DescribeGatewayLocationsWithOptions(DescribeGatewayLocationsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayLocations",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayLocationsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of gateway locations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLocationsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLocationsResponse
        /// </returns>
        public async Task<DescribeGatewayLocationsResponse> DescribeGatewayLocationsWithOptionsAsync(DescribeGatewayLocationsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayLocations",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayLocationsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of gateway locations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLocationsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLocationsResponse
        /// </returns>
        public DescribeGatewayLocationsResponse DescribeGatewayLocations(DescribeGatewayLocationsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayLocationsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of gateway locations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLocationsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLocationsResponse
        /// </returns>
        public async Task<DescribeGatewayLocationsResponse> DescribeGatewayLocationsAsync(DescribeGatewayLocationsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayLocationsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the logging configurations of a gateway, including the logging status, Simple Log Service (SLS) project name, and Logstore name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLoggingResponse
        /// </returns>
        public DescribeGatewayLoggingResponse DescribeGatewayLoggingWithOptions(DescribeGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayLoggingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the logging configurations of a gateway, including the logging status, Simple Log Service (SLS) project name, and Logstore name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLoggingResponse
        /// </returns>
        public async Task<DescribeGatewayLoggingResponse> DescribeGatewayLoggingWithOptionsAsync(DescribeGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayLoggingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the logging configurations of a gateway, including the logging status, Simple Log Service (SLS) project name, and Logstore name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLoggingResponse
        /// </returns>
        public DescribeGatewayLoggingResponse DescribeGatewayLogging(DescribeGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayLoggingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the logging configurations of a gateway, including the logging status, Simple Log Service (SLS) project name, and Logstore name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayLoggingResponse
        /// </returns>
        public async Task<DescribeGatewayLoggingResponse> DescribeGatewayLoggingAsync(DescribeGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayLoggingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the upgradable specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayModificationClassesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayModificationClassesResponse
        /// </returns>
        public DescribeGatewayModificationClassesResponse DescribeGatewayModificationClassesWithOptions(DescribeGatewayModificationClassesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayModificationClasses",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayModificationClassesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the upgradable specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayModificationClassesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayModificationClassesResponse
        /// </returns>
        public async Task<DescribeGatewayModificationClassesResponse> DescribeGatewayModificationClassesWithOptionsAsync(DescribeGatewayModificationClassesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayModificationClasses",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayModificationClassesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the upgradable specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayModificationClassesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayModificationClassesResponse
        /// </returns>
        public DescribeGatewayModificationClassesResponse DescribeGatewayModificationClasses(DescribeGatewayModificationClassesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayModificationClassesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the upgradable specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayModificationClassesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayModificationClassesResponse
        /// </returns>
        public async Task<DescribeGatewayModificationClassesResponse> DescribeGatewayModificationClassesAsync(DescribeGatewayModificationClassesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayModificationClassesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the NFS clients for a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayNFSClientsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayNFSClientsResponse
        /// </returns>
        public DescribeGatewayNFSClientsResponse DescribeGatewayNFSClientsWithOptions(DescribeGatewayNFSClientsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayNFSClients",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayNFSClientsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the NFS clients for a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayNFSClientsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayNFSClientsResponse
        /// </returns>
        public async Task<DescribeGatewayNFSClientsResponse> DescribeGatewayNFSClientsWithOptionsAsync(DescribeGatewayNFSClientsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayNFSClients",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayNFSClientsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the NFS clients for a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayNFSClientsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayNFSClientsResponse
        /// </returns>
        public DescribeGatewayNFSClientsResponse DescribeGatewayNFSClients(DescribeGatewayNFSClientsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayNFSClientsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the NFS clients for a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayNFSClientsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayNFSClientsResponse
        /// </returns>
        public async Task<DescribeGatewayNFSClientsResponse> DescribeGatewayNFSClientsAsync(DescribeGatewayNFSClientsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayNFSClientsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB-mounted clients in a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBClientsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBClientsResponse
        /// </returns>
        public DescribeGatewaySMBClientsResponse DescribeGatewaySMBClientsWithOptions(DescribeGatewaySMBClientsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBClients",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBClientsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB-mounted clients in a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBClientsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBClientsResponse
        /// </returns>
        public async Task<DescribeGatewaySMBClientsResponse> DescribeGatewaySMBClientsWithOptionsAsync(DescribeGatewaySMBClientsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBClients",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBClientsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB-mounted clients in a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBClientsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBClientsResponse
        /// </returns>
        public DescribeGatewaySMBClientsResponse DescribeGatewaySMBClients(DescribeGatewaySMBClientsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewaySMBClientsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB-mounted clients in a file gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBClientsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBClientsResponse
        /// </returns>
        public async Task<DescribeGatewaySMBClientsResponse> DescribeGatewaySMBClientsAsync(DescribeGatewaySMBClientsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewaySMBClientsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMB security level configuration of a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBSecurityStrategyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBSecurityStrategyResponse
        /// </returns>
        public DescribeGatewaySMBSecurityStrategyResponse DescribeGatewaySMBSecurityStrategyWithOptions(DescribeGatewaySMBSecurityStrategyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBSecurityStrategy",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBSecurityStrategyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMB security level configuration of a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBSecurityStrategyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBSecurityStrategyResponse
        /// </returns>
        public async Task<DescribeGatewaySMBSecurityStrategyResponse> DescribeGatewaySMBSecurityStrategyWithOptionsAsync(DescribeGatewaySMBSecurityStrategyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBSecurityStrategy",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBSecurityStrategyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMB security level configuration of a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBSecurityStrategyRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBSecurityStrategyResponse
        /// </returns>
        public DescribeGatewaySMBSecurityStrategyResponse DescribeGatewaySMBSecurityStrategy(DescribeGatewaySMBSecurityStrategyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewaySMBSecurityStrategyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMB security level configuration of a gateway.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBSecurityStrategyRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBSecurityStrategyResponse
        /// </returns>
        public async Task<DescribeGatewaySMBSecurityStrategyResponse> DescribeGatewaySMBSecurityStrategyAsync(DescribeGatewaySMBSecurityStrategyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewaySMBSecurityStrategyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB usernames on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you have added an Active Directory (AD) server to your Cloud Storage Gateway, this operation returns the list of SMB users on the server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBUsersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBUsersResponse
        /// </returns>
        public DescribeGatewaySMBUsersResponse DescribeGatewaySMBUsersWithOptions(DescribeGatewaySMBUsersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBUsers",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBUsersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB usernames on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you have added an Active Directory (AD) server to your Cloud Storage Gateway, this operation returns the list of SMB users on the server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBUsersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBUsersResponse
        /// </returns>
        public async Task<DescribeGatewaySMBUsersResponse> DescribeGatewaySMBUsersWithOptionsAsync(DescribeGatewaySMBUsersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewaySMBUsers",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaySMBUsersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB usernames on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you have added an Active Directory (AD) server to your Cloud Storage Gateway, this operation returns the list of SMB users on the server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBUsersResponse
        /// </returns>
        public DescribeGatewaySMBUsersResponse DescribeGatewaySMBUsers(DescribeGatewaySMBUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewaySMBUsersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMB usernames on a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you have added an Active Directory (AD) server to your Cloud Storage Gateway, this operation returns the list of SMB users on the server.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeGatewaySMBUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaySMBUsersResponse
        /// </returns>
        public async Task<DescribeGatewaySMBUsersResponse> DescribeGatewaySMBUsersAsync(DescribeGatewaySMBUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewaySMBUsersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway types for a specified location.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayTypesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayTypesResponse
        /// </returns>
        public DescribeGatewayTypesResponse DescribeGatewayTypesWithOptions(DescribeGatewayTypesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayLocation))
            {
                query["GatewayLocation"] = request.GatewayLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayTypes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayTypesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway types for a specified location.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayTypesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayTypesResponse
        /// </returns>
        public async Task<DescribeGatewayTypesResponse> DescribeGatewayTypesWithOptionsAsync(DescribeGatewayTypesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayLocation))
            {
                query["GatewayLocation"] = request.GatewayLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGatewayTypes",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewayTypesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway types for a specified location.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayTypesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayTypesResponse
        /// </returns>
        public DescribeGatewayTypesResponse DescribeGatewayTypes(DescribeGatewayTypesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewayTypesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available gateway types for a specified location.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewayTypesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewayTypesResponse
        /// </returns>
        public async Task<DescribeGatewayTypesResponse> DescribeGatewayTypesAsync(DescribeGatewayTypesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewayTypesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gateways, including the gateway IDs and gateway names.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaysRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaysResponse
        /// </returns>
        public DescribeGatewaysResponse DescribeGatewaysWithOptions(DescribeGatewaysRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGateways",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaysResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gateways, including the gateway IDs and gateway names.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaysRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaysResponse
        /// </returns>
        public async Task<DescribeGatewaysResponse> DescribeGatewaysWithOptionsAsync(DescribeGatewaysRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeGateways",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeGatewaysResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gateways, including the gateway IDs and gateway names.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaysRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaysResponse
        /// </returns>
        public DescribeGatewaysResponse DescribeGateways(DescribeGatewaysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeGatewaysWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of gateways, including the gateway IDs and gateway names.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeGatewaysRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeGatewaysResponse
        /// </returns>
        public async Task<DescribeGatewaysResponse> DescribeGatewaysAsync(DescribeGatewaysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeGatewaysWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeRegions operation to query the valid regions for gateways.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public DescribeRegionsResponse DescribeRegionsWithOptions(DescribeRegionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRegions",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeRegions operation to query the valid regions for gateways.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public async Task<DescribeRegionsResponse> DescribeRegionsWithOptionsAsync(DescribeRegionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRegions",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeRegions operation to query the valid regions for gateways.</para>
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
            return DescribeRegionsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the DescribeRegions operation to query the valid regions for gateways.</para>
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
            return await DescribeRegionsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about a gateway cluster, including its region, timestamp, name, and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundleResponse
        /// </returns>
        public DescribeStorageBundleResponse DescribeStorageBundleWithOptions(DescribeStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeStorageBundleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about a gateway cluster, including its region, timestamp, name, and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundleResponse
        /// </returns>
        public async Task<DescribeStorageBundleResponse> DescribeStorageBundleWithOptionsAsync(DescribeStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeStorageBundleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about a gateway cluster, including its region, timestamp, name, and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundleResponse
        /// </returns>
        public DescribeStorageBundleResponse DescribeStorageBundle(DescribeStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeStorageBundleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about a gateway cluster, including its region, timestamp, name, and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundleResponse
        /// </returns>
        public async Task<DescribeStorageBundleResponse> DescribeStorageBundleAsync(DescribeStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeStorageBundleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about storage bundles, including their names, descriptions, and creation time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundlesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundlesResponse
        /// </returns>
        public DescribeStorageBundlesResponse DescribeStorageBundlesWithOptions(DescribeStorageBundlesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendBucketRegionId))
            {
                query["BackendBucketRegionId"] = request.BackendBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeStorageBundles",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeStorageBundlesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about storage bundles, including their names, descriptions, and creation time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundlesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundlesResponse
        /// </returns>
        public async Task<DescribeStorageBundlesResponse> DescribeStorageBundlesWithOptionsAsync(DescribeStorageBundlesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendBucketRegionId))
            {
                query["BackendBucketRegionId"] = request.BackendBucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeStorageBundles",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeStorageBundlesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about storage bundles, including their names, descriptions, and creation time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundlesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundlesResponse
        /// </returns>
        public DescribeStorageBundlesResponse DescribeStorageBundles(DescribeStorageBundlesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeStorageBundlesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about storage bundles, including their names, descriptions, and creation time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeStorageBundlesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeStorageBundlesResponse
        /// </returns>
        public async Task<DescribeStorageBundlesResponse> DescribeStorageBundlesAsync(DescribeStorageBundlesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeStorageBundlesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task, including the task progress and name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public DescribeTasksResponse DescribeTasksWithOptions(DescribeTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetId))
            {
                query["TargetId"] = request.TargetId;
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
                Action = "DescribeTasks",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task, including the task progress and name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public async Task<DescribeTasksResponse> DescribeTasksWithOptionsAsync(DescribeTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetId))
            {
                query["TargetId"] = request.TargetId;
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
                Action = "DescribeTasks",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task, including the task progress and name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public DescribeTasksResponse DescribeTasks(DescribeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeTasksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task, including the task progress and name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public async Task<DescribeTasksResponse> DescribeTasksAsync(DescribeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeTasksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables the log monitoring feature for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to temporarily disable the log monitoring feature for a gateway.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and enabled the log monitoring feature for it. The status of the log monitoring feature must be Enabled.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of the log monitoring feature for a gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableGatewayLoggingResponse
        /// </returns>
        public DisableGatewayLoggingResponse DisableGatewayLoggingWithOptions(DisableGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableGatewayLoggingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables the log monitoring feature for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to temporarily disable the log monitoring feature for a gateway.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and enabled the log monitoring feature for it. The status of the log monitoring feature must be Enabled.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of the log monitoring feature for a gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableGatewayLoggingResponse
        /// </returns>
        public async Task<DisableGatewayLoggingResponse> DisableGatewayLoggingWithOptionsAsync(DisableGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableGatewayLoggingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables the log monitoring feature for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to temporarily disable the log monitoring feature for a gateway.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and enabled the log monitoring feature for it. The status of the log monitoring feature must be Enabled.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of the log monitoring feature for a gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableGatewayLoggingResponse
        /// </returns>
        public DisableGatewayLoggingResponse DisableGatewayLogging(DisableGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DisableGatewayLoggingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables the log monitoring feature for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to temporarily disable the log monitoring feature for a gateway.</description></item>
        /// <item><description>Make sure that you have created a Cloud Storage Gateway and enabled the log monitoring feature for it. The status of the log monitoring feature must be Enabled.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of the log monitoring feature for a gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableGatewayLoggingResponse
        /// </returns>
        public async Task<DisableGatewayLoggingResponse> DisableGatewayLoggingAsync(DisableGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DisableGatewayLoggingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables log monitoring for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to enable the log monitoring feature for a specified gateway.</description></item>
        /// <item><description>Make sure that a Cloud Storage Gateway is created and that the log monitoring feature for the gateway is in the Disabled state.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableGatewayLoggingResponse
        /// </returns>
        public EnableGatewayLoggingResponse EnableGatewayLoggingWithOptions(EnableGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableGatewayLoggingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables log monitoring for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to enable the log monitoring feature for a specified gateway.</description></item>
        /// <item><description>Make sure that a Cloud Storage Gateway is created and that the log monitoring feature for the gateway is in the Disabled state.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableGatewayLoggingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableGatewayLoggingResponse
        /// </returns>
        public async Task<EnableGatewayLoggingResponse> EnableGatewayLoggingWithOptionsAsync(EnableGatewayLoggingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableGatewayLogging",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableGatewayLoggingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables log monitoring for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to enable the log monitoring feature for a specified gateway.</description></item>
        /// <item><description>Make sure that a Cloud Storage Gateway is created and that the log monitoring feature for the gateway is in the Disabled state.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableGatewayLoggingResponse
        /// </returns>
        public EnableGatewayLoggingResponse EnableGatewayLogging(EnableGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return EnableGatewayLoggingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables log monitoring for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Description</h3>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation to enable the log monitoring feature for a specified gateway.</description></item>
        /// <item><description>Make sure that a Cloud Storage Gateway is created and that the log monitoring feature for the gateway is in the Disabled state.</description></item>
        /// <item><description>You can call the DescribeGatewayLogging operation to query the status of gateway log monitoring.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableGatewayLoggingRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableGatewayLoggingResponse
        /// </returns>
        public async Task<EnableGatewayLoggingResponse> EnableGatewayLoggingAsync(EnableGatewayLoggingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await EnableGatewayLoggingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the cache disk of a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway. &lt;props=&quot;intl&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and pricing of Cloud Storage Gateway.</para>
        /// <list type="bullet">
        /// <item><description>Make sure that a cache disk is created. You can use the purchase URL returned by this operation to complete the payment and expand the cache disk.</description></item>
        /// <item><description>The maximum cache disk capacity is 4 TB for a Basic gateway, 8 TB for a Medium gateway, and 32 TB for an Enhanced or Performance gateway.</description></item>
        /// <item><description>Cloud Storage Gateway lets you scale out cache disks, but you cannot scale them in.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandCacheDiskResponse
        /// </returns>
        public ExpandCacheDiskResponse ExpandCacheDiskWithOptions(ExpandCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewSizeInGB))
            {
                query["NewSizeInGB"] = request.NewSizeInGB;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandCacheDiskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the cache disk of a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway. &lt;props=&quot;intl&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and pricing of Cloud Storage Gateway.</para>
        /// <list type="bullet">
        /// <item><description>Make sure that a cache disk is created. You can use the purchase URL returned by this operation to complete the payment and expand the cache disk.</description></item>
        /// <item><description>The maximum cache disk capacity is 4 TB for a Basic gateway, 8 TB for a Medium gateway, and 32 TB for an Enhanced or Performance gateway.</description></item>
        /// <item><description>Cloud Storage Gateway lets you scale out cache disks, but you cannot scale them in.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandCacheDiskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandCacheDiskResponse
        /// </returns>
        public async Task<ExpandCacheDiskResponse> ExpandCacheDiskWithOptionsAsync(ExpandCacheDiskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LocalFilePath))
            {
                query["LocalFilePath"] = request.LocalFilePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewSizeInGB))
            {
                query["NewSizeInGB"] = request.NewSizeInGB;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandCacheDisk",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandCacheDiskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the cache disk of a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway. &lt;props=&quot;intl&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and pricing of Cloud Storage Gateway.</para>
        /// <list type="bullet">
        /// <item><description>Make sure that a cache disk is created. You can use the purchase URL returned by this operation to complete the payment and expand the cache disk.</description></item>
        /// <item><description>The maximum cache disk capacity is 4 TB for a Basic gateway, 8 TB for a Medium gateway, and 32 TB for an Enhanced or Performance gateway.</description></item>
        /// <item><description>Cloud Storage Gateway lets you scale out cache disks, but you cannot scale them in.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandCacheDiskResponse
        /// </returns>
        public ExpandCacheDiskResponse ExpandCacheDisk(ExpandCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ExpandCacheDiskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the cache disk of a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5%5C&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway. &lt;props=&quot;intl&quot;&gt;Before you call this operation, make sure that you are familiar with the billing and pricing of Cloud Storage Gateway.</para>
        /// <list type="bullet">
        /// <item><description>Make sure that a cache disk is created. You can use the purchase URL returned by this operation to complete the payment and expand the cache disk.</description></item>
        /// <item><description>The maximum cache disk capacity is 4 TB for a Basic gateway, 8 TB for a Medium gateway, and 32 TB for an Enhanced or Performance gateway.</description></item>
        /// <item><description>Cloud Storage Gateway lets you scale out cache disks, but you cannot scale them in.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandCacheDiskRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandCacheDiskResponse
        /// </returns>
        public async Task<ExpandCacheDiskResponse> ExpandCacheDiskAsync(ExpandCacheDiskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ExpandCacheDiskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Increases the capacity of a share for an on-premises gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, take note of the following information:
        /// In the virtual environment where the on-premises gateway is installed, you must first increase the capacity of the cache disk that corresponds to the share.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayFileShareResponse
        /// </returns>
        public ExpandGatewayFileShareResponse ExpandGatewayFileShareWithOptions(ExpandGatewayFileShareRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandGatewayFileShareResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Increases the capacity of a share for an on-premises gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, take note of the following information:
        /// In the virtual environment where the on-premises gateway is installed, you must first increase the capacity of the cache disk that corresponds to the share.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayFileShareResponse
        /// </returns>
        public async Task<ExpandGatewayFileShareResponse> ExpandGatewayFileShareWithOptionsAsync(ExpandGatewayFileShareRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandGatewayFileShareResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Increases the capacity of a share for an on-premises gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, take note of the following information:
        /// In the virtual environment where the on-premises gateway is installed, you must first increase the capacity of the cache disk that corresponds to the share.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayFileShareResponse
        /// </returns>
        public ExpandGatewayFileShareResponse ExpandGatewayFileShare(ExpandGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ExpandGatewayFileShareWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Increases the capacity of a share for an on-premises gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, take note of the following information:
        /// In the virtual environment where the on-premises gateway is installed, you must first increase the capacity of the cache disk that corresponds to the share.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayFileShareResponse
        /// </returns>
        public async Task<ExpandGatewayFileShareResponse> ExpandGatewayFileShareAsync(ExpandGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ExpandGatewayFileShareWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the public bandwidth of a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:
        /// If the gateway and the target OSS bucket are in different regions, you must call this operation to expand the public bandwidth for cross-region mounting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayNetworkBandwidthRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayNetworkBandwidthResponse
        /// </returns>
        public ExpandGatewayNetworkBandwidthResponse ExpandGatewayNetworkBandwidthWithOptions(ExpandGatewayNetworkBandwidthRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewNetworkBandwidth))
            {
                query["NewNetworkBandwidth"] = request.NewNetworkBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandGatewayNetworkBandwidth",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandGatewayNetworkBandwidthResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the public bandwidth of a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:
        /// If the gateway and the target OSS bucket are in different regions, you must call this operation to expand the public bandwidth for cross-region mounting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayNetworkBandwidthRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayNetworkBandwidthResponse
        /// </returns>
        public async Task<ExpandGatewayNetworkBandwidthResponse> ExpandGatewayNetworkBandwidthWithOptionsAsync(ExpandGatewayNetworkBandwidthRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewNetworkBandwidth))
            {
                query["NewNetworkBandwidth"] = request.NewNetworkBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExpandGatewayNetworkBandwidth",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExpandGatewayNetworkBandwidthResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the public bandwidth of a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:
        /// If the gateway and the target OSS bucket are in different regions, you must call this operation to expand the public bandwidth for cross-region mounting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayNetworkBandwidthRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayNetworkBandwidthResponse
        /// </returns>
        public ExpandGatewayNetworkBandwidthResponse ExpandGatewayNetworkBandwidth(ExpandGatewayNetworkBandwidthRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ExpandGatewayNetworkBandwidthWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Expands the public bandwidth of a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:
        /// If the gateway and the target OSS bucket are in different regions, you must call this operation to expand the public bandwidth for cross-region mounting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ExpandGatewayNetworkBandwidthRequest
        /// </param>
        /// 
        /// <returns>
        /// ExpandGatewayNetworkBandwidthResponse
        /// </returns>
        public async Task<ExpandGatewayNetworkBandwidthResponse> ExpandGatewayNetworkBandwidthAsync(ExpandGatewayNetworkBandwidthRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ExpandGatewayNetworkBandwidthWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists gateway alert events.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAlertEventsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAlertEventsResponse
        /// </returns>
        public ListAlertEventsResponse ListAlertEventsWithOptions(ListAlertEventsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FirstTriggerTimestampEndTime))
            {
                query["FirstTriggerTimestampEndTime"] = request.FirstTriggerTimestampEndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FirstTriggerTimestampStartTime))
            {
                query["FirstTriggerTimestampStartTime"] = request.FirstTriggerTimestampStartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayRegionId))
            {
                query["GatewayRegionId"] = request.GatewayRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareIndexId))
            {
                query["ShareIndexId"] = request.ShareIndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAlertEvents",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAlertEventsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists gateway alert events.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAlertEventsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAlertEventsResponse
        /// </returns>
        public async Task<ListAlertEventsResponse> ListAlertEventsWithOptionsAsync(ListAlertEventsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FirstTriggerTimestampEndTime))
            {
                query["FirstTriggerTimestampEndTime"] = request.FirstTriggerTimestampEndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FirstTriggerTimestampStartTime))
            {
                query["FirstTriggerTimestampStartTime"] = request.FirstTriggerTimestampStartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayRegionId))
            {
                query["GatewayRegionId"] = request.GatewayRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareIndexId))
            {
                query["ShareIndexId"] = request.ShareIndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAlertEvents",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAlertEventsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists gateway alert events.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAlertEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAlertEventsResponse
        /// </returns>
        public ListAlertEventsResponse ListAlertEvents(ListAlertEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListAlertEventsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists gateway alert events.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAlertEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAlertEventsResponse
        /// </returns>
        public async Task<ListAlertEventsResponse> ListAlertEventsAsync(ListAlertEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListAlertEventsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tags attached to one or more gateways.</para>
        /// </summary>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Lists the tags attached to one or more gateways.</para>
        /// </summary>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Lists the tags attached to one or more gateways.</para>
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
            return ListTagResourcesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tags attached to one or more gateways.</para>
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
            return await ListTagResourcesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies a specified gateway\&quot;s basic information, including its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayResponse
        /// </returns>
        public ModifyGatewayResponse ModifyGatewayWithOptions(ModifyGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies a specified gateway\&quot;s basic information, including its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayResponse
        /// </returns>
        public async Task<ModifyGatewayResponse> ModifyGatewayWithOptionsAsync(ModifyGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies a specified gateway\&quot;s basic information, including its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayResponse
        /// </returns>
        public ModifyGatewayResponse ModifyGateway(ModifyGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies a specified gateway\&quot;s basic information, including its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayResponse
        /// </returns>
        public async Task<ModifyGatewayResponse> ModifyGatewayAsync(ModifyGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you call this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods of Cloud Storage Gateway before you call this operation.</para>
        /// <list type="bullet">
        /// <item><description>If your gateway uses the subscription billing method, you must use the purchase link returned in the response to complete the purchase and upgrade the gateway specifications.</description></item>
        /// <item><description>You can call the DescribeGatewayModificationClasses operation to query the specifications to which a specified online gateway can be upgraded.</description></item>
        /// <item><description>You can only upgrade an online gateway to a supported higher specification. You cannot downgrade an online gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyGatewayClassRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayClassResponse
        /// </returns>
        public ModifyGatewayClassResponse ModifyGatewayClassWithOptions(ModifyGatewayClassRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGatewayClass",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayClassResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you call this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods of Cloud Storage Gateway before you call this operation.</para>
        /// <list type="bullet">
        /// <item><description>If your gateway uses the subscription billing method, you must use the purchase link returned in the response to complete the purchase and upgrade the gateway specifications.</description></item>
        /// <item><description>You can call the DescribeGatewayModificationClasses operation to query the specifications to which a specified online gateway can be upgraded.</description></item>
        /// <item><description>You can only upgrade an online gateway to a supported higher specification. You cannot downgrade an online gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyGatewayClassRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayClassResponse
        /// </returns>
        public async Task<ModifyGatewayClassResponse> ModifyGatewayClassWithOptionsAsync(ModifyGatewayClassRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayClass))
            {
                query["GatewayClass"] = request.GatewayClass;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGatewayClass",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayClassResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you call this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods of Cloud Storage Gateway before you call this operation.</para>
        /// <list type="bullet">
        /// <item><description>If your gateway uses the subscription billing method, you must use the purchase link returned in the response to complete the purchase and upgrade the gateway specifications.</description></item>
        /// <item><description>You can call the DescribeGatewayModificationClasses operation to query the specifications to which a specified online gateway can be upgraded.</description></item>
        /// <item><description>You can only upgrade an online gateway to a supported higher specification. You cannot downgrade an online gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyGatewayClassRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayClassResponse
        /// </returns>
        public ModifyGatewayClassResponse ModifyGatewayClass(ModifyGatewayClassRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyGatewayClassWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the specifications of an online gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <para>When you call this operation, note the following:
        /// &lt;props=&quot;china&quot;&gt;- Make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/price/product?spm=5176.144914.752642.btn2.1fea7d70I6QIr5&aly_as=C81M1m5N#/hcs_sgw/detail">pricing</a> of Cloud Storage Gateway before you call this operation.
        /// &lt;props=&quot;intl&quot;&gt;- Make sure that you fully understand the billing methods of Cloud Storage Gateway before you call this operation.</para>
        /// <list type="bullet">
        /// <item><description>If your gateway uses the subscription billing method, you must use the purchase link returned in the response to complete the purchase and upgrade the gateway specifications.</description></item>
        /// <item><description>You can call the DescribeGatewayModificationClasses operation to query the specifications to which a specified online gateway can be upgraded.</description></item>
        /// <item><description>You can only upgrade an online gateway to a supported higher specification. You cannot downgrade an online gateway.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyGatewayClassRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayClassResponse
        /// </returns>
        public async Task<ModifyGatewayClassResponse> ModifyGatewayClassAsync(ModifyGatewayClassRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyGatewayClassWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the watermark for a gateway file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayFileShareWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayFileShareWatermarkResponse
        /// </returns>
        public ModifyGatewayFileShareWatermarkResponse ModifyGatewayFileShareWatermarkWithOptions(ModifyGatewayFileShareWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Watermark))
            {
                query["Watermark"] = request.Watermark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGatewayFileShareWatermark",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayFileShareWatermarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the watermark for a gateway file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayFileShareWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayFileShareWatermarkResponse
        /// </returns>
        public async Task<ModifyGatewayFileShareWatermarkResponse> ModifyGatewayFileShareWatermarkWithOptionsAsync(ModifyGatewayFileShareWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Watermark))
            {
                query["Watermark"] = request.Watermark;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyGatewayFileShareWatermark",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyGatewayFileShareWatermarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the watermark for a gateway file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayFileShareWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayFileShareWatermarkResponse
        /// </returns>
        public ModifyGatewayFileShareWatermarkResponse ModifyGatewayFileShareWatermark(ModifyGatewayFileShareWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyGatewayFileShareWatermarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the watermark for a gateway file share.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyGatewayFileShareWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyGatewayFileShareWatermarkResponse
        /// </returns>
        public async Task<ModifyGatewayFileShareWatermarkResponse> ModifyGatewayFileShareWatermarkAsync(ModifyGatewayFileShareWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyGatewayFileShareWatermarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a specified gateway cluster, such as its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyStorageBundleResponse
        /// </returns>
        public ModifyStorageBundleResponse ModifyStorageBundleWithOptions(ModifyStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyStorageBundleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a specified gateway cluster, such as its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyStorageBundleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyStorageBundleResponse
        /// </returns>
        public async Task<ModifyStorageBundleResponse> ModifyStorageBundleWithOptionsAsync(ModifyStorageBundleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageBundleId))
            {
                query["StorageBundleId"] = request.StorageBundleId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyStorageBundle",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyStorageBundleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a specified gateway cluster, such as its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyStorageBundleResponse
        /// </returns>
        public ModifyStorageBundleResponse ModifyStorageBundle(ModifyStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyStorageBundleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a specified gateway cluster, such as its name and description.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyStorageBundleRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyStorageBundleResponse
        /// </returns>
        public async Task<ModifyStorageBundleResponse> ModifyStorageBundleAsync(ModifyStorageBundleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyStorageBundleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the gateway service. The service must be activated before you can use the product.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenSgwServiceResponse
        /// </returns>
        public OpenSgwServiceResponse OpenSgwServiceWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenSgwService",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenSgwServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the gateway service. The service must be activated before you can use the product.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenSgwServiceResponse
        /// </returns>
        public async Task<OpenSgwServiceResponse> OpenSgwServiceWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenSgwService",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenSgwServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the gateway service. The service must be activated before you can use the product.</para>
        /// </summary>
        /// 
        /// <returns>
        /// OpenSgwServiceResponse
        /// </returns>
        public OpenSgwServiceResponse OpenSgwService()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OpenSgwServiceWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the gateway service. The service must be activated before you can use the product.</para>
        /// </summary>
        /// 
        /// <returns>
        /// OpenSgwServiceResponse
        /// </returns>
        public async Task<OpenSgwServiceResponse> OpenSgwServiceAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OpenSgwServiceWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the RemoveSharesFromExpressSync operation to delete multiple shares from an express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveSharesFromExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveSharesFromExpressSyncResponse
        /// </returns>
        public RemoveSharesFromExpressSyncResponse RemoveSharesFromExpressSyncWithOptions(RemoveSharesFromExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayShares))
            {
                query["GatewayShares"] = request.GatewayShares;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveSharesFromExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveSharesFromExpressSyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the RemoveSharesFromExpressSync operation to delete multiple shares from an express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveSharesFromExpressSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveSharesFromExpressSyncResponse
        /// </returns>
        public async Task<RemoveSharesFromExpressSyncResponse> RemoveSharesFromExpressSyncWithOptionsAsync(RemoveSharesFromExpressSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressSyncId))
            {
                query["ExpressSyncId"] = request.ExpressSyncId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayShares))
            {
                query["GatewayShares"] = request.GatewayShares;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveSharesFromExpressSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveSharesFromExpressSyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the RemoveSharesFromExpressSync operation to delete multiple shares from an express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveSharesFromExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveSharesFromExpressSyncResponse
        /// </returns>
        public RemoveSharesFromExpressSyncResponse RemoveSharesFromExpressSync(RemoveSharesFromExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RemoveSharesFromExpressSyncWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>You can call the RemoveSharesFromExpressSync operation to delete multiple shares from an express synchronization group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveSharesFromExpressSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveSharesFromExpressSyncResponse
        /// </returns>
        public async Task<RemoveSharesFromExpressSyncResponse> RemoveSharesFromExpressSyncAsync(RemoveSharesFromExpressSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RemoveSharesFromExpressSyncWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes RestartFileShares to restart file sharing on a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <remarks>
        /// <para>Warning: Restarting a file share causes temporary service interruptions. Proceed with caution.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RestartFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RestartFileSharesResponse
        /// </returns>
        public RestartFileSharesResponse RestartFileSharesWithOptions(RestartFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareProtocol))
            {
                query["ShareProtocol"] = request.ShareProtocol;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RestartFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RestartFileSharesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes RestartFileShares to restart file sharing on a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <remarks>
        /// <para>Warning: Restarting a file share causes temporary service interruptions. Proceed with caution.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RestartFileSharesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RestartFileSharesResponse
        /// </returns>
        public async Task<RestartFileSharesResponse> RestartFileSharesWithOptionsAsync(RestartFileSharesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShareProtocol))
            {
                query["ShareProtocol"] = request.ShareProtocol;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RestartFileShares",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RestartFileSharesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes RestartFileShares to restart file sharing on a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <remarks>
        /// <para>Warning: Restarting a file share causes temporary service interruptions. Proceed with caution.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RestartFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// RestartFileSharesResponse
        /// </returns>
        public RestartFileSharesResponse RestartFileShares(RestartFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RestartFileSharesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Invokes RestartFileShares to restart file sharing on a Cloud Storage Gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Operation description</h3>
        /// <remarks>
        /// <para>Warning: Restarting a file share causes temporary service interruptions. Proceed with caution.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RestartFileSharesRequest
        /// </param>
        /// 
        /// <returns>
        /// RestartFileSharesResponse
        /// </returns>
        public async Task<RestartFileSharesResponse> RestartFileSharesAsync(RestartFileSharesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RestartFileSharesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets or purges the AD server information for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you want to add an AD server, ensure that the AD server information is valid and the gateway can access the AD server using its DNS. You can call the SetGatewayDNS operation to set the DNS for the Cloud Storage Gateway.</description></item>
        /// <item><description>If you add AD server information and information for another AD server already exists, the new information overwrites the existing information.</description></item>
        /// <item><description>To purge the AD server information, set the IsEnabled parameter to false.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayADInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayADInfoResponse
        /// </returns>
        public SetGatewayADInfoResponse SetGatewayADInfoWithOptions(SetGatewayADInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsEnabled))
            {
                query["IsEnabled"] = request.IsEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["Password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerIp))
            {
                query["ServerIp"] = request.ServerIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewayADInfo",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewayADInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets or purges the AD server information for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you want to add an AD server, ensure that the AD server information is valid and the gateway can access the AD server using its DNS. You can call the SetGatewayDNS operation to set the DNS for the Cloud Storage Gateway.</description></item>
        /// <item><description>If you add AD server information and information for another AD server already exists, the new information overwrites the existing information.</description></item>
        /// <item><description>To purge the AD server information, set the IsEnabled parameter to false.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayADInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayADInfoResponse
        /// </returns>
        public async Task<SetGatewayADInfoResponse> SetGatewayADInfoWithOptionsAsync(SetGatewayADInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsEnabled))
            {
                query["IsEnabled"] = request.IsEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["Password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerIp))
            {
                query["ServerIp"] = request.ServerIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["Username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewayADInfo",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewayADInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets or purges the AD server information for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you want to add an AD server, ensure that the AD server information is valid and the gateway can access the AD server using its DNS. You can call the SetGatewayDNS operation to set the DNS for the Cloud Storage Gateway.</description></item>
        /// <item><description>If you add AD server information and information for another AD server already exists, the new information overwrites the existing information.</description></item>
        /// <item><description>To purge the AD server information, set the IsEnabled parameter to false.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayADInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayADInfoResponse
        /// </returns>
        public SetGatewayADInfoResponse SetGatewayADInfo(SetGatewayADInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SetGatewayADInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets or purges the AD server information for a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If you want to add an AD server, ensure that the AD server information is valid and the gateway can access the AD server using its DNS. You can call the SetGatewayDNS operation to set the DNS for the Cloud Storage Gateway.</description></item>
        /// <item><description>If you add AD server information and information for another AD server already exists, the new information overwrites the existing information.</description></item>
        /// <item><description>To purge the AD server information, set the IsEnabled parameter to false.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayADInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayADInfoResponse
        /// </returns>
        public async Task<SetGatewayADInfoResponse> SetGatewayADInfoAsync(SetGatewayADInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SetGatewayADInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds DNS server information to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If the Cloud Storage Gateway has existing DNS server information, it is overwritten by the information that you specify.</description></item>
        /// <item><description>Ensure that the DNS server information that you specify is valid.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayDNSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayDNSResponse
        /// </returns>
        public SetGatewayDNSResponse SetGatewayDNSWithOptions(SetGatewayDNSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DnsServer))
            {
                query["DnsServer"] = request.DnsServer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewayDNS",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewayDNSResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds DNS server information to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If the Cloud Storage Gateway has existing DNS server information, it is overwritten by the information that you specify.</description></item>
        /// <item><description>Ensure that the DNS server information that you specify is valid.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayDNSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayDNSResponse
        /// </returns>
        public async Task<SetGatewayDNSResponse> SetGatewayDNSWithOptionsAsync(SetGatewayDNSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DnsServer))
            {
                query["DnsServer"] = request.DnsServer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewayDNS",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewayDNSResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds DNS server information to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If the Cloud Storage Gateway has existing DNS server information, it is overwritten by the information that you specify.</description></item>
        /// <item><description>Ensure that the DNS server information that you specify is valid.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayDNSRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayDNSResponse
        /// </returns>
        public SetGatewayDNSResponse SetGatewayDNS(SetGatewayDNSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SetGatewayDNSWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds DNS server information to a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>If the Cloud Storage Gateway has existing DNS server information, it is overwritten by the information that you specify.</description></item>
        /// <item><description>Ensure that the DNS server information that you specify is valid.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetGatewayDNSRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewayDNSResponse
        /// </returns>
        public async Task<SetGatewayDNSResponse> SetGatewayDNSAsync(SetGatewayDNSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SetGatewayDNSWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the SMB security level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetGatewaySMBSecurityStrategyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewaySMBSecurityStrategyResponse
        /// </returns>
        public SetGatewaySMBSecurityStrategyResponse SetGatewaySMBSecurityStrategyWithOptions(SetGatewaySMBSecurityStrategyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityStrategy))
            {
                query["SecurityStrategy"] = request.SecurityStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmbEncryptStrategy))
            {
                query["SmbEncryptStrategy"] = request.SmbEncryptStrategy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewaySMBSecurityStrategy",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewaySMBSecurityStrategyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the SMB security level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetGatewaySMBSecurityStrategyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetGatewaySMBSecurityStrategyResponse
        /// </returns>
        public async Task<SetGatewaySMBSecurityStrategyResponse> SetGatewaySMBSecurityStrategyWithOptionsAsync(SetGatewaySMBSecurityStrategyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityStrategy))
            {
                query["SecurityStrategy"] = request.SecurityStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmbEncryptStrategy))
            {
                query["SmbEncryptStrategy"] = request.SmbEncryptStrategy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetGatewaySMBSecurityStrategy",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetGatewaySMBSecurityStrategyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the SMB security level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetGatewaySMBSecurityStrategyRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewaySMBSecurityStrategyResponse
        /// </returns>
        public SetGatewaySMBSecurityStrategyResponse SetGatewaySMBSecurityStrategy(SetGatewaySMBSecurityStrategyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SetGatewaySMBSecurityStrategyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the SMB security level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetGatewaySMBSecurityStrategyRequest
        /// </param>
        /// 
        /// <returns>
        /// SetGatewaySMBSecurityStrategyResponse
        /// </returns>
        public async Task<SetGatewaySMBSecurityStrategyResponse> SetGatewaySMBSecurityStrategyAsync(SetGatewaySMBSecurityStrategyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SetGatewaySMBSecurityStrategyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates tags and attaches the tags to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If you have a large number of instances, you can create multiple tags and add these tags to the instances. Then, you can query instances by tag.</para>
        /// <list type="bullet">
        /// <item><description>A tag consists of a key and a value. Each key must be unique in a region within an Alibaba Cloud account. Different keys can be mapped to the same value.</description></item>
        /// <item><description>If you specify a tag that does not exist, the tag is automatically created and added to the specified gateway.</description></item>
        /// <item><description>If the key of the tag that you want to add to a gateway is the same as the key of an existing tag that is added to the gateway, the tag that you want to add overwrites the existing tag.</description></item>
        /// <item><description>You can attach up to 20 tags to each gateway.</description></item>
        /// <item><description>You can attach tags to up to 50 gateways in an API request.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Creates tags and attaches the tags to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If you have a large number of instances, you can create multiple tags and add these tags to the instances. Then, you can query instances by tag.</para>
        /// <list type="bullet">
        /// <item><description>A tag consists of a key and a value. Each key must be unique in a region within an Alibaba Cloud account. Different keys can be mapped to the same value.</description></item>
        /// <item><description>If you specify a tag that does not exist, the tag is automatically created and added to the specified gateway.</description></item>
        /// <item><description>If the key of the tag that you want to add to a gateway is the same as the key of an existing tag that is added to the gateway, the tag that you want to add overwrites the existing tag.</description></item>
        /// <item><description>You can attach up to 20 tags to each gateway.</description></item>
        /// <item><description>You can attach tags to up to 50 gateways in an API request.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Creates tags and attaches the tags to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If you have a large number of instances, you can create multiple tags and add these tags to the instances. Then, you can query instances by tag.</para>
        /// <list type="bullet">
        /// <item><description>A tag consists of a key and a value. Each key must be unique in a region within an Alibaba Cloud account. Different keys can be mapped to the same value.</description></item>
        /// <item><description>If you specify a tag that does not exist, the tag is automatically created and added to the specified gateway.</description></item>
        /// <item><description>If the key of the tag that you want to add to a gateway is the same as the key of an existing tag that is added to the gateway, the tag that you want to add overwrites the existing tag.</description></item>
        /// <item><description>You can attach up to 20 tags to each gateway.</description></item>
        /// <item><description>You can attach tags to up to 50 gateways in an API request.</description></item>
        /// </list>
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
        /// <para>Creates tags and attaches the tags to resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If you have a large number of instances, you can create multiple tags and add these tags to the instances. Then, you can query instances by tag.</para>
        /// <list type="bullet">
        /// <item><description>A tag consists of a key and a value. Each key must be unique in a region within an Alibaba Cloud account. Different keys can be mapped to the same value.</description></item>
        /// <item><description>If you specify a tag that does not exist, the tag is automatically created and added to the specified gateway.</description></item>
        /// <item><description>If the key of the tag that you want to add to a gateway is the same as the key of an existing tag that is added to the gateway, the tag that you want to add overwrites the existing tag.</description></item>
        /// <item><description>You can attach up to 20 tags to each gateway.</description></item>
        /// <item><description>You can attach tags to up to 50 gateways in an API request.</description></item>
        /// </list>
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
        /// <para>Actively triggers a file gateway to perform a reverse synchronization on the specified path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerGatewayRemoteSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerGatewayRemoteSyncResponse
        /// </returns>
        public TriggerGatewayRemoteSyncResponse TriggerGatewayRemoteSyncWithOptions(TriggerGatewayRemoteSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["Path"] = request.Path;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerGatewayRemoteSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerGatewayRemoteSyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Actively triggers a file gateway to perform a reverse synchronization on the specified path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerGatewayRemoteSyncRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerGatewayRemoteSyncResponse
        /// </returns>
        public async Task<TriggerGatewayRemoteSyncResponse> TriggerGatewayRemoteSyncWithOptionsAsync(TriggerGatewayRemoteSyncRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Path))
            {
                query["Path"] = request.Path;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerGatewayRemoteSync",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerGatewayRemoteSyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Actively triggers a file gateway to perform a reverse synchronization on the specified path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerGatewayRemoteSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerGatewayRemoteSyncResponse
        /// </returns>
        public TriggerGatewayRemoteSyncResponse TriggerGatewayRemoteSync(TriggerGatewayRemoteSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return TriggerGatewayRemoteSyncWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Actively triggers a file gateway to perform a reverse synchronization on the specified path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerGatewayRemoteSyncRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerGatewayRemoteSyncResponse
        /// </returns>
        public async Task<TriggerGatewayRemoteSyncResponse> TriggerGatewayRemoteSyncAsync(TriggerGatewayRemoteSyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await TriggerGatewayRemoteSyncWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Detaches tags from a specified gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can detach a maximum of 20 tags at a time.</description></item>
        /// <item><description>After a tag is detached from an instance, the tag is automatically deleted if it is not attached to any other instances.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Detaches tags from a specified gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can detach a maximum of 20 tags at a time.</description></item>
        /// <item><description>After a tag is detached from an instance, the tag is automatically deleted if it is not attached to any other instances.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceRegionId))
            {
                query["ResourceRegionId"] = request.ResourceRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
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
                Version = "2018-05-11",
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
        /// <para>Detaches tags from a specified gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can detach a maximum of 20 tags at a time.</description></item>
        /// <item><description>After a tag is detached from an instance, the tag is automatically deleted if it is not attached to any other instances.</description></item>
        /// </list>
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
        /// <para>Detaches tags from a specified gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You can detach a maximum of 20 tags at a time.</description></item>
        /// <item><description>After a tag is detached from an instance, the tag is automatically deleted if it is not attached to any other instances.</description></item>
        /// </list>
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

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of a block volume on an iSCSI gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed an iSCSI gateway and configured a block volume.</description></item>
        /// <item><description>This operation updates all exposed parameters of the block volume. If you do not want to update a specific parameter, you must specify its initial value in the request. Otherwise, the parameter is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayBlockVolumeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayBlockVolumeResponse
        /// </returns>
        public UpdateGatewayBlockVolumeResponse UpdateGatewayBlockVolumeWithOptions(UpdateGatewayBlockVolumeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapEnabled))
            {
                query["ChapEnabled"] = request.ChapEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInPassword))
            {
                query["ChapInPassword"] = request.ChapInPassword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInUser))
            {
                query["ChapInUser"] = request.ChapInUser;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["Size"] = request.Size;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGatewayBlockVolume",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGatewayBlockVolumeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of a block volume on an iSCSI gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed an iSCSI gateway and configured a block volume.</description></item>
        /// <item><description>This operation updates all exposed parameters of the block volume. If you do not want to update a specific parameter, you must specify its initial value in the request. Otherwise, the parameter is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayBlockVolumeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayBlockVolumeResponse
        /// </returns>
        public async Task<UpdateGatewayBlockVolumeResponse> UpdateGatewayBlockVolumeWithOptionsAsync(UpdateGatewayBlockVolumeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapEnabled))
            {
                query["ChapEnabled"] = request.ChapEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInPassword))
            {
                query["ChapInPassword"] = request.ChapInPassword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChapInUser))
            {
                query["ChapInUser"] = request.ChapInUser;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["Size"] = request.Size;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGatewayBlockVolume",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGatewayBlockVolumeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of a block volume on an iSCSI gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed an iSCSI gateway and configured a block volume.</description></item>
        /// <item><description>This operation updates all exposed parameters of the block volume. If you do not want to update a specific parameter, you must specify its initial value in the request. Otherwise, the parameter is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayBlockVolumeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayBlockVolumeResponse
        /// </returns>
        public UpdateGatewayBlockVolumeResponse UpdateGatewayBlockVolume(UpdateGatewayBlockVolumeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateGatewayBlockVolumeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the configuration of a block volume on an iSCSI gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed an iSCSI gateway and configured a block volume.</description></item>
        /// <item><description>This operation updates all exposed parameters of the block volume. If you do not want to update a specific parameter, you must specify its initial value in the request. Otherwise, the parameter is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayBlockVolumeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayBlockVolumeResponse
        /// </returns>
        public async Task<UpdateGatewayBlockVolumeResponse> UpdateGatewayBlockVolumeAsync(UpdateGatewayBlockVolumeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateGatewayBlockVolumeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation updates the configuration of a file share for a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed a file gateway, and configured a file share.</description></item>
        /// <item><description>This operation updates all exposed parameters of the specified file share. If you do not want to change the value of a specific parameter, set it to its current value. Otherwise, it is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayFileShareResponse
        /// </returns>
        public UpdateGatewayFileShareResponse UpdateGatewayFileShareWithOptions(UpdateGatewayFileShareRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessBasedEnumeration))
            {
                query["AccessBasedEnumeration"] = request.AccessBasedEnumeration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendLimit))
            {
                query["BackendLimit"] = request.BackendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Browsable))
            {
                query["Browsable"] = request.Browsable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BypassCacheRead))
            {
                query["BypassCacheRead"] = request.BypassCacheRead;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideCmk))
            {
                query["ClientSideCmk"] = request.ClientSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideEncryption))
            {
                query["ClientSideEncryption"] = request.ClientSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectIO))
            {
                query["DirectIO"] = request.DirectIO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DownloadLimit))
            {
                query["DownloadLimit"] = request.DownloadLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FastReclaim))
            {
                query["FastReclaim"] = request.FastReclaim;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrontendLimit))
            {
                query["FrontendLimit"] = request.FrontendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreDelete))
            {
                query["IgnoreDelete"] = request.IgnoreDelete;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InPlace))
            {
                query["InPlace"] = request.InPlace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KmsRotatePeriod))
            {
                query["KmsRotatePeriod"] = request.KmsRotatePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LagPeriod))
            {
                query["LagPeriod"] = request.LagPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NfsV4Optimization))
            {
                query["NfsV4Optimization"] = request.NfsV4Optimization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PollingInterval))
            {
                query["PollingInterval"] = request.PollingInterval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyClientList))
            {
                query["ReadOnlyClientList"] = request.ReadOnlyClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyUserList))
            {
                query["ReadOnlyUserList"] = request.ReadOnlyUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteClientList))
            {
                query["ReadWriteClientList"] = request.ReadWriteClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteUserList))
            {
                query["ReadWriteUserList"] = request.ReadWriteUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSync))
            {
                query["RemoteSync"] = request.RemoteSync;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSyncDownload))
            {
                query["RemoteSyncDownload"] = request.RemoteSyncDownload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideAlgorithm))
            {
                query["ServerSideAlgorithm"] = request.ServerSideAlgorithm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideCmk))
            {
                query["ServerSideCmk"] = request.ServerSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideEncryption))
            {
                query["ServerSideEncryption"] = request.ServerSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Squash))
            {
                query["Squash"] = request.Squash;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransferAcceleration))
            {
                query["TransferAcceleration"] = request.TransferAcceleration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowsAcl))
            {
                query["WindowsAcl"] = request.WindowsAcl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGatewayFileShareResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation updates the configuration of a file share for a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed a file gateway, and configured a file share.</description></item>
        /// <item><description>This operation updates all exposed parameters of the specified file share. If you do not want to change the value of a specific parameter, set it to its current value. Otherwise, it is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayFileShareRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayFileShareResponse
        /// </returns>
        public async Task<UpdateGatewayFileShareResponse> UpdateGatewayFileShareWithOptionsAsync(UpdateGatewayFileShareRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessBasedEnumeration))
            {
                query["AccessBasedEnumeration"] = request.AccessBasedEnumeration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BackendLimit))
            {
                query["BackendLimit"] = request.BackendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Browsable))
            {
                query["Browsable"] = request.Browsable;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BypassCacheRead))
            {
                query["BypassCacheRead"] = request.BypassCacheRead;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CacheMode))
            {
                query["CacheMode"] = request.CacheMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideCmk))
            {
                query["ClientSideCmk"] = request.ClientSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSideEncryption))
            {
                query["ClientSideEncryption"] = request.ClientSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectIO))
            {
                query["DirectIO"] = request.DirectIO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DownloadLimit))
            {
                query["DownloadLimit"] = request.DownloadLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FastReclaim))
            {
                query["FastReclaim"] = request.FastReclaim;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrontendLimit))
            {
                query["FrontendLimit"] = request.FrontendLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreDelete))
            {
                query["IgnoreDelete"] = request.IgnoreDelete;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InPlace))
            {
                query["InPlace"] = request.InPlace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IndexId))
            {
                query["IndexId"] = request.IndexId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KmsRotatePeriod))
            {
                query["KmsRotatePeriod"] = request.KmsRotatePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LagPeriod))
            {
                query["LagPeriod"] = request.LagPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NfsV4Optimization))
            {
                query["NfsV4Optimization"] = request.NfsV4Optimization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PollingInterval))
            {
                query["PollingInterval"] = request.PollingInterval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyClientList))
            {
                query["ReadOnlyClientList"] = request.ReadOnlyClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadOnlyUserList))
            {
                query["ReadOnlyUserList"] = request.ReadOnlyUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteClientList))
            {
                query["ReadWriteClientList"] = request.ReadWriteClientList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReadWriteUserList))
            {
                query["ReadWriteUserList"] = request.ReadWriteUserList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSync))
            {
                query["RemoteSync"] = request.RemoteSync;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteSyncDownload))
            {
                query["RemoteSyncDownload"] = request.RemoteSyncDownload;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideAlgorithm))
            {
                query["ServerSideAlgorithm"] = request.ServerSideAlgorithm;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideCmk))
            {
                query["ServerSideCmk"] = request.ServerSideCmk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerSideEncryption))
            {
                query["ServerSideEncryption"] = request.ServerSideEncryption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Squash))
            {
                query["Squash"] = request.Squash;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TransferAcceleration))
            {
                query["TransferAcceleration"] = request.TransferAcceleration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WindowsAcl))
            {
                query["WindowsAcl"] = request.WindowsAcl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateGatewayFileShare",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateGatewayFileShareResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation updates the configuration of a file share for a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed a file gateway, and configured a file share.</description></item>
        /// <item><description>This operation updates all exposed parameters of the specified file share. If you do not want to change the value of a specific parameter, set it to its current value. Otherwise, it is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayFileShareResponse
        /// </returns>
        public UpdateGatewayFileShareResponse UpdateGatewayFileShare(UpdateGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateGatewayFileShareWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation updates the configuration of a file share for a file gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, note the following:</para>
        /// <list type="bullet">
        /// <item><description>You have created and deployed a file gateway, and configured a file share.</description></item>
        /// <item><description>This operation updates all exposed parameters of the specified file share. If you do not want to change the value of a specific parameter, set it to its current value. Otherwise, it is reset to its default value.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateGatewayFileShareRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateGatewayFileShareResponse
        /// </returns>
        public async Task<UpdateGatewayFileShareResponse> UpdateGatewayFileShareAsync(UpdateGatewayFileShareRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateGatewayFileShareWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3><a href="#"></a>Usage notes</h3>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can update a gateway that is only in the Running or Activated state.</description></item>
        /// <item><description>During the update process, the gateway cannot respond to other requests.
        /// **
        /// <b>Warning</b> Updating gateways will cause temporary business interruptions. Exercise caution when performing this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeGatewayResponse
        /// </returns>
        public UpgradeGatewayResponse UpgradeGatewayWithOptions(UpgradeGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeGatewayResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3><a href="#"></a>Usage notes</h3>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can update a gateway that is only in the Running or Activated state.</description></item>
        /// <item><description>During the update process, the gateway cannot respond to other requests.
        /// **
        /// <b>Warning</b> Updating gateways will cause temporary business interruptions. Exercise caution when performing this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeGatewayRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeGatewayResponse
        /// </returns>
        public async Task<UpgradeGatewayResponse> UpgradeGatewayWithOptionsAsync(UpgradeGatewayRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeGateway",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeGatewayResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3><a href="#"></a>Usage notes</h3>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can update a gateway that is only in the Running or Activated state.</description></item>
        /// <item><description>During the update process, the gateway cannot respond to other requests.
        /// **
        /// <b>Warning</b> Updating gateways will cause temporary business interruptions. Exercise caution when performing this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeGatewayResponse
        /// </returns>
        public UpgradeGatewayResponse UpgradeGateway(UpgradeGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpgradeGatewayWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a gateway.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3><a href="#"></a>Usage notes</h3>
        /// <para>When you call this operation, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can update a gateway that is only in the Running or Activated state.</description></item>
        /// <item><description>During the update process, the gateway cannot respond to other requests.
        /// **
        /// <b>Warning</b> Updating gateways will cause temporary business interruptions. Exercise caution when performing this operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeGatewayRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeGatewayResponse
        /// </returns>
        public async Task<UpgradeGatewayResponse> UpgradeGatewayAsync(UpgradeGatewayRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpgradeGatewayWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads gateway support information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation only when the gateway is in the Running or Activated state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadGatewayLogRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UploadGatewayLogResponse
        /// </returns>
        public UploadGatewayLogResponse UploadGatewayLogWithOptions(UploadGatewayLogRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UploadGatewayLog",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UploadGatewayLogResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads gateway support information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation only when the gateway is in the Running or Activated state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadGatewayLogRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UploadGatewayLogResponse
        /// </returns>
        public async Task<UploadGatewayLogResponse> UploadGatewayLogWithOptionsAsync(UploadGatewayLogRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UploadGatewayLog",
                Version = "2018-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UploadGatewayLogResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads gateway support information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation only when the gateway is in the Running or Activated state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadGatewayLogRequest
        /// </param>
        /// 
        /// <returns>
        /// UploadGatewayLogResponse
        /// </returns>
        public UploadGatewayLogResponse UploadGatewayLog(UploadGatewayLogRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UploadGatewayLogWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads gateway support information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call this operation, note the following items:</para>
        /// <list type="bullet">
        /// <item><description>You can call this operation only when the gateway is in the Running or Activated state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadGatewayLogRequest
        /// </param>
        /// 
        /// <returns>
        /// UploadGatewayLogResponse
        /// </returns>
        public async Task<UploadGatewayLogResponse> UploadGatewayLogAsync(UploadGatewayLogRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UploadGatewayLogWithOptionsAsync(request, runtime);
        }

    }
}
