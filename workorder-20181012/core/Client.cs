// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Workorder20181012.Models;

namespace AlibabaCloud.SDK.Workorder20181012
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Workorder";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "central";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-northeast-1", "workorder.ap-northeast-1.aliyuncs.com"},
                {"ap-southeast-1", "workorder.ap-southeast-1.aliyuncs.com"},
                {"ap-northeast-2", "pai-dlc.ap-northeast-2.aliyuncs.com"},
                {"ap-southeast-6", "r-kvstore.ap-southeast-6.aliyuncs.com"},
                {"ap-southeast-7", "clickhouse.aliyuncs.com"},
                {"ap-southeast-8", "mongodb.ap-southeast-8.aliyuncs.com"},
                {"cn-fuzhou", "cs.cn-fuzhou.aliyuncs.com"},
                {"cn-guangzhou", "imm.cn-guangzhou.aliyuncs.com"},
                {"cn-heyuan", "vpc.cn-heyuan.aliyuncs.com"},
                {"cn-nanjing", "nlb.cn-nanjing.aliyuncs.com"},
                {"cn-wuhan-lr", "dts.cn-wuhan-lr.aliyuncs.com"},
                {"cn-wulanchabu", "paillmtrace.cn-wulanchabu.aliyuncs.com"},
                {"cn-zhengzhou-jva", "mse.cn-zhengzhou-jva.aliyuncs.com"},
                {"cn-zhongwei", "eflo-controller.cn-zhongwei.aliyuncs.com"},
                {"mq-internet-access", "ons-share.aliyuncs.com"},
                {"us-southeast-1", "oos.us-southeast-1.aliyuncs.com"},
                {"sa-east-1", "acc.sa-east-1.aliyuncs.com"},
                {"na-south-1", "mongodb.na-south-1.aliyuncs.com"},
                {"eu-west-3", "kms.eu-west-3.aliyuncs.com"},
                {"eu-west-2", "nas.eu-west-2.aliyuncs.com"},
                {"public", "acm.public.aliyuncs.com"},
                {"me-central-1", "mse.me-central-1.aliyuncs.com"},
                {"cn-wulanchabu-gic-1", "cs.cn-wulanchabu-gic-1.aliyuncs.com"},
                {"cn-heyuan-acdr-1", "ros.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("workorder", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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

        /// <param name="request">
        /// GetAttachTempURLRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAttachTempURLResponse
        /// </returns>
        public GetAttachTempURLResponse GetAttachTempURLWithOptions(GetAttachTempURLRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AttachId))
            {
                query["AttachId"] = request.AttachId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAttachTempURL",
                Version = "2018-10-12",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAttachTempURLResponse>(CallApi(params_, req, runtime));
        }

        /// <param name="request">
        /// GetAttachTempURLRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAttachTempURLResponse
        /// </returns>
        public async Task<GetAttachTempURLResponse> GetAttachTempURLWithOptionsAsync(GetAttachTempURLRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AttachId))
            {
                query["AttachId"] = request.AttachId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAttachTempURL",
                Version = "2018-10-12",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAttachTempURLResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <param name="request">
        /// GetAttachTempURLRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAttachTempURLResponse
        /// </returns>
        public GetAttachTempURLResponse GetAttachTempURL(GetAttachTempURLRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAttachTempURLWithOptions(request, runtime);
        }

        /// <param name="request">
        /// GetAttachTempURLRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAttachTempURLResponse
        /// </returns>
        public async Task<GetAttachTempURLResponse> GetAttachTempURLAsync(GetAttachTempURLRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAttachTempURLWithOptionsAsync(request, runtime);
        }

    }
}
