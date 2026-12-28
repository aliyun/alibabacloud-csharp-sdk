// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Dysmsapi20180501.Models;

namespace AlibabaCloud.SDK.Dysmsapi20180501
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Dysmsapi";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "central";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-southeast-1", "dysmsapi.ap-southeast-1.aliyuncs.com"},
                {"ap-southeast-5", "dysmsapi.ap-southeast-5.aliyuncs.com"},
                {"cn-beijing", "dysmsapi-proxy.cn-beijing.aliyuncs.com"},
                {"cn-hongkong", "dysmsapi-xman.cn-hongkong.aliyuncs.com"},
                {"eu-central-1", "dysmsapi.eu-central-1.aliyuncs.com"},
                {"us-east-1", "dysmsapi.us-east-1.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("dysmsapi", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Sends text messages in batches to destinations outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>The BatchSendMessageToGlobe operation is mainly used for sending small batches of promotional and notification text messages. To send text messages in large batches, use the quick send feature in the Short Message Service (SMS) console.</description></item>
        /// <item><description>If you have requirements for text message timeliness, use the <a href="https://www.alibabacloud.com/help/zh/sms/developer-reference/api-dysmsapi-2018-05-01-batchsendmessagetoglobe">SendMessageToGlobe</a> operation.</description></item>
        /// <item><description>In a single request, you can send text messages to up to 1,000 mobile phone numbers.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) is 1 call per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchSendMessageToGlobeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchSendMessageToGlobeResponse
        /// </returns>
        public BatchSendMessageToGlobeResponse BatchSendMessageToGlobeWithOptions(BatchSendMessageToGlobeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Message))
            {
                query["Message"] = request.Message;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchSendMessageToGlobe",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchSendMessageToGlobeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text messages in batches to destinations outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>The BatchSendMessageToGlobe operation is mainly used for sending small batches of promotional and notification text messages. To send text messages in large batches, use the quick send feature in the Short Message Service (SMS) console.</description></item>
        /// <item><description>If you have requirements for text message timeliness, use the <a href="https://www.alibabacloud.com/help/zh/sms/developer-reference/api-dysmsapi-2018-05-01-batchsendmessagetoglobe">SendMessageToGlobe</a> operation.</description></item>
        /// <item><description>In a single request, you can send text messages to up to 1,000 mobile phone numbers.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) is 1 call per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchSendMessageToGlobeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchSendMessageToGlobeResponse
        /// </returns>
        public async Task<BatchSendMessageToGlobeResponse> BatchSendMessageToGlobeWithOptionsAsync(BatchSendMessageToGlobeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Message))
            {
                query["Message"] = request.Message;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchSendMessageToGlobe",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchSendMessageToGlobeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text messages in batches to destinations outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>The BatchSendMessageToGlobe operation is mainly used for sending small batches of promotional and notification text messages. To send text messages in large batches, use the quick send feature in the Short Message Service (SMS) console.</description></item>
        /// <item><description>If you have requirements for text message timeliness, use the <a href="https://www.alibabacloud.com/help/zh/sms/developer-reference/api-dysmsapi-2018-05-01-batchsendmessagetoglobe">SendMessageToGlobe</a> operation.</description></item>
        /// <item><description>In a single request, you can send text messages to up to 1,000 mobile phone numbers.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) is 1 call per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchSendMessageToGlobeRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchSendMessageToGlobeResponse
        /// </returns>
        public BatchSendMessageToGlobeResponse BatchSendMessageToGlobe(BatchSendMessageToGlobeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BatchSendMessageToGlobeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text messages in batches to destinations outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>The BatchSendMessageToGlobe operation is mainly used for sending small batches of promotional and notification text messages. To send text messages in large batches, use the quick send feature in the Short Message Service (SMS) console.</description></item>
        /// <item><description>If you have requirements for text message timeliness, use the <a href="https://www.alibabacloud.com/help/zh/sms/developer-reference/api-dysmsapi-2018-05-01-batchsendmessagetoglobe">SendMessageToGlobe</a> operation.</description></item>
        /// <item><description>In a single request, you can send text messages to up to 1,000 mobile phone numbers.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) is 1 call per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchSendMessageToGlobeRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchSendMessageToGlobeResponse
        /// </returns>
        public async Task<BatchSendMessageToGlobeResponse> BatchSendMessageToGlobeAsync(BatchSendMessageToGlobeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BatchSendMessageToGlobeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric descriptions:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of OTP messages sent.</description></item>
        /// <item><description>OTP conversions: The number of OTP conversions. (The user successfully receives the verification code, and the event is reported back.)
        /// Conversion rate = OTP conversions / OTP sent.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataResponse
        /// </returns>
        public ConversionDataResponse ConversionDataWithOptions(ConversionDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionRate))
            {
                body["ConversionRate"] = request.ConversionRate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTime))
            {
                body["ReportTime"] = request.ReportTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConversionData",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConversionDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric descriptions:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of OTP messages sent.</description></item>
        /// <item><description>OTP conversions: The number of OTP conversions. (The user successfully receives the verification code, and the event is reported back.)
        /// Conversion rate = OTP conversions / OTP sent.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataResponse
        /// </returns>
        public async Task<ConversionDataResponse> ConversionDataWithOptionsAsync(ConversionDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionRate))
            {
                body["ConversionRate"] = request.ConversionRate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTime))
            {
                body["ReportTime"] = request.ReportTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConversionData",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConversionDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric descriptions:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of OTP messages sent.</description></item>
        /// <item><description>OTP conversions: The number of OTP conversions. (The user successfully receives the verification code, and the event is reported back.)
        /// Conversion rate = OTP conversions / OTP sent.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataRequest
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataResponse
        /// </returns>
        public ConversionDataResponse ConversionData(ConversionDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ConversionDataWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric descriptions:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of OTP messages sent.</description></item>
        /// <item><description>OTP conversions: The number of OTP conversions. (The user successfully receives the verification code, and the event is reported back.)
        /// Conversion rate = OTP conversions / OTP sent.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataRequest
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataResponse
        /// </returns>
        public async Task<ConversionDataResponse> ConversionDataAsync(ConversionDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ConversionDataWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS delivery records by using the message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit on this API operation for a single user (within the same Alibaba Cloud account) is 300 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMessageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryMessageResponse
        /// </returns>
        public QueryMessageResponse QueryMessageWithOptions(QueryMessageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryMessage",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryMessageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS delivery records by using the message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit on this API operation for a single user (within the same Alibaba Cloud account) is 300 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMessageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryMessageResponse
        /// </returns>
        public async Task<QueryMessageResponse> QueryMessageWithOptionsAsync(QueryMessageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryMessage",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryMessageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS delivery records by using the message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit on this API operation for a single user (within the same Alibaba Cloud account) is 300 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryMessageResponse
        /// </returns>
        public QueryMessageResponse QueryMessage(QueryMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryMessageWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS delivery records by using the message ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit on this API operation for a single user (within the same Alibaba Cloud account) is 300 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryMessageResponse
        /// </returns>
        public async Task<QueryMessageResponse> QueryMessageAsync(QueryMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryMessageWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can invoke this operation to send text messages to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland, or manually send text messages on the <a href="https://sms.console.alibabacloud.com/batch">Send node</a> interface.</description></item>
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>Resource plans cannot be used when your account has an overdue payment. Check your <a href="https://home.console.alibabacloud.com/home/dashboard/ProductAndService">account balance</a> and <a href="https://sms-intl.console.aliyun.com/expense">resource plan balance</a> before you invoke this operation.</description></item>
        /// <item><description>Short Message Service (SMS) on the international site is billed based on the commit status of text messages. You are still charged even if the carrier receipt indicates &quot;failed&quot;. For details about resource plans and the pay-as-you-go billing method, see <a href="https://www.alibabacloud.com/help/zh/sms/product-overview/pricing">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) on this operation is 2,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageToGlobeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageToGlobeResponse
        /// </returns>
        public SendMessageToGlobeResponse SendMessageToGlobeWithOptions(SendMessageToGlobeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Message))
            {
                query["Message"] = request.Message;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessageToGlobe",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendMessageToGlobeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can invoke this operation to send text messages to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland, or manually send text messages on the <a href="https://sms.console.alibabacloud.com/batch">Send node</a> interface.</description></item>
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>Resource plans cannot be used when your account has an overdue payment. Check your <a href="https://home.console.alibabacloud.com/home/dashboard/ProductAndService">account balance</a> and <a href="https://sms-intl.console.aliyun.com/expense">resource plan balance</a> before you invoke this operation.</description></item>
        /// <item><description>Short Message Service (SMS) on the international site is billed based on the commit status of text messages. You are still charged even if the carrier receipt indicates &quot;failed&quot;. For details about resource plans and the pay-as-you-go billing method, see <a href="https://www.alibabacloud.com/help/zh/sms/product-overview/pricing">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) on this operation is 2,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageToGlobeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageToGlobeResponse
        /// </returns>
        public async Task<SendMessageToGlobeResponse> SendMessageToGlobeWithOptionsAsync(SendMessageToGlobeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Message))
            {
                query["Message"] = request.Message;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessageToGlobe",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendMessageToGlobeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can invoke this operation to send text messages to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland, or manually send text messages on the <a href="https://sms.console.alibabacloud.com/batch">Send node</a> interface.</description></item>
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>Resource plans cannot be used when your account has an overdue payment. Check your <a href="https://home.console.alibabacloud.com/home/dashboard/ProductAndService">account balance</a> and <a href="https://sms-intl.console.aliyun.com/expense">resource plan balance</a> before you invoke this operation.</description></item>
        /// <item><description>Short Message Service (SMS) on the international site is billed based on the commit status of text messages. You are still charged even if the carrier receipt indicates &quot;failed&quot;. For details about resource plans and the pay-as-you-go billing method, see <a href="https://www.alibabacloud.com/help/zh/sms/product-overview/pricing">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) on this operation is 2,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageToGlobeRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageToGlobeResponse
        /// </returns>
        public SendMessageToGlobeResponse SendMessageToGlobe(SendMessageToGlobeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendMessageToGlobeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can invoke this operation to send text messages to Hong Kong (China), Macao (China), Taiwan (China), and regions outside the Chinese mainland, or manually send text messages on the <a href="https://sms.console.alibabacloud.com/batch">Send node</a> interface.</description></item>
        /// <item><description>This operation does not support sending text messages to the Chinese mainland.</description></item>
        /// <item><description>Resource plans cannot be used when your account has an overdue payment. Check your <a href="https://home.console.alibabacloud.com/home/dashboard/ProductAndService">account balance</a> and <a href="https://sms-intl.console.aliyun.com/expense">resource plan balance</a> before you invoke this operation.</description></item>
        /// <item><description>Short Message Service (SMS) on the international site is billed based on the commit status of text messages. You are still charged even if the carrier receipt indicates &quot;failed&quot;. For details about resource plans and the pay-as-you-go billing method, see <a href="https://www.alibabacloud.com/help/zh/sms/product-overview/pricing">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user (the same Alibaba Cloud account) on this operation is 2,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Call this operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageToGlobeRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageToGlobeResponse
        /// </returns>
        public async Task<SendMessageToGlobeResponse> SendMessageToGlobeAsync(SendMessageToGlobeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendMessageToGlobeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message by using a message template. This operation supports sending text messages only to the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Usage notes</h3>
        /// <para>The SendMessageWithTemplate operation only supports sending text messages to the Chinese mainland.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageWithTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageWithTemplateResponse
        /// </returns>
        public SendMessageWithTemplateResponse SendMessageWithTemplateWithOptions(SendMessageWithTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCode))
            {
                query["SmsUpExtendCode"] = request.SmsUpExtendCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessageWithTemplate",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendMessageWithTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message by using a message template. This operation supports sending text messages only to the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Usage notes</h3>
        /// <para>The SendMessageWithTemplate operation only supports sending text messages to the Chinese mainland.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageWithTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendMessageWithTemplateResponse
        /// </returns>
        public async Task<SendMessageWithTemplateResponse> SendMessageWithTemplateWithOptionsAsync(SendMessageWithTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChannelId))
            {
                query["ChannelId"] = request.ChannelId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["From"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCode))
            {
                query["SmsUpExtendCode"] = request.SmsUpExtendCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ValidityPeriod))
            {
                query["ValidityPeriod"] = request.ValidityPeriod;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendMessageWithTemplate",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendMessageWithTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message by using a message template. This operation supports sending text messages only to the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Usage notes</h3>
        /// <para>The SendMessageWithTemplate operation only supports sending text messages to the Chinese mainland.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageWithTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageWithTemplateResponse
        /// </returns>
        public SendMessageWithTemplateResponse SendMessageWithTemplate(SendMessageWithTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendMessageWithTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a text message by using a message template. This operation supports sending text messages only to the Chinese mainland.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Usage notes</h3>
        /// <para>The SendMessageWithTemplate operation only supports sending text messages to the Chinese mainland.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendMessageWithTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// SendMessageWithTemplateResponse
        /// </returns>
        public async Task<SendMessageWithTemplateResponse> SendMessageWithTemplateAsync(SendMessageWithTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendMessageWithTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an RCS text, image, video, standalone card, or carousel message to an international mobile phone number. This operation is only supported for international site customers who have activated the international SMS and RCS services. Before calling this operation, ensure that the agent used for sending is registered in the target country or region and the carrier network. The operation synchronously returns the acceptance result. Confirm the delivery and read statuses through receipts.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// SendRcsMessageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRcsMessageResponse
        /// </returns>
        public SendRcsMessageResponse SendRcsMessageWithOptions(SendRcsMessageRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SendRcsMessageShrinkRequest request = new SendRcsMessageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Content))
            {
                request.ContentShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Content, "Content", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentId))
            {
                query["AgentId"] = request.AgentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentShrink))
            {
                query["Content"] = request.ContentShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Extra))
            {
                query["Extra"] = request.Extra;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Recipient))
            {
                query["Recipient"] = request.Recipient;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRcsMessage",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRcsMessageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an RCS text, image, video, standalone card, or carousel message to an international mobile phone number. This operation is only supported for international site customers who have activated the international SMS and RCS services. Before calling this operation, ensure that the agent used for sending is registered in the target country or region and the carrier network. The operation synchronously returns the acceptance result. Confirm the delivery and read statuses through receipts.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// SendRcsMessageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRcsMessageResponse
        /// </returns>
        public async Task<SendRcsMessageResponse> SendRcsMessageWithOptionsAsync(SendRcsMessageRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SendRcsMessageShrinkRequest request = new SendRcsMessageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Content))
            {
                request.ContentShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Content, "Content", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentId))
            {
                query["AgentId"] = request.AgentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentShrink))
            {
                query["Content"] = request.ContentShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Extra))
            {
                query["Extra"] = request.Extra;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Recipient))
            {
                query["Recipient"] = request.Recipient;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRcsMessage",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRcsMessageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an RCS text, image, video, standalone card, or carousel message to an international mobile phone number. This operation is only supported for international site customers who have activated the international SMS and RCS services. Before calling this operation, ensure that the agent used for sending is registered in the target country or region and the carrier network. The operation synchronously returns the acceptance result. Confirm the delivery and read statuses through receipts.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendRcsMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRcsMessageResponse
        /// </returns>
        public SendRcsMessageResponse SendRcsMessage(SendRcsMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendRcsMessageWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an RCS text, image, video, standalone card, or carousel message to an international mobile phone number. This operation is only supported for international site customers who have activated the international SMS and RCS services. Before calling this operation, ensure that the agent used for sending is registered in the target country or region and the carrier network. The operation synchronously returns the acceptance result. Confirm the delivery and read statuses through receipts.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendRcsMessageRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRcsMessageResponse
        /// </returns>
        public async Task<SendRcsMessageResponse> SendRcsMessageAsync(SendRcsMessageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendRcsMessageWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of the SMS message corresponding to each message ID to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes successfully received and reported back by users.
        /// Conversion rate = OTP conversions / OTP sent.<remarks>
        /// <para>The conversion rate feedback feature may intrude on your business system to some extent. To prevent API call fluctuations from affecting your business logic, consider the following measures:</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>Use an asynchronous mode, such as a queue or event-driven approach, to call the API.</description></item>
        /// <item><description>Implement a fallback mechanism to protect your business logic, such as manual fallback or automatic fallback by using a circuit breaker.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionResponse
        /// </returns>
        public SmsConversionResponse SmsConversionWithOptions(SmsConversionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionTime))
            {
                query["ConversionTime"] = request.ConversionTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Delivered))
            {
                query["Delivered"] = request.Delivered;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SmsConversion",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SmsConversionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of the SMS message corresponding to each message ID to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes successfully received and reported back by users.
        /// Conversion rate = OTP conversions / OTP sent.<remarks>
        /// <para>The conversion rate feedback feature may intrude on your business system to some extent. To prevent API call fluctuations from affecting your business logic, consider the following measures:</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>Use an asynchronous mode, such as a queue or event-driven approach, to call the API.</description></item>
        /// <item><description>Implement a fallback mechanism to protect your business logic, such as manual fallback or automatic fallback by using a circuit breaker.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionResponse
        /// </returns>
        public async Task<SmsConversionResponse> SmsConversionWithOptionsAsync(SmsConversionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionTime))
            {
                query["ConversionTime"] = request.ConversionTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Delivered))
            {
                query["Delivered"] = request.Delivered;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["To"] = request.To;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SmsConversion",
                Version = "2018-05-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SmsConversionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of the SMS message corresponding to each message ID to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes successfully received and reported back by users.
        /// Conversion rate = OTP conversions / OTP sent.<remarks>
        /// <para>The conversion rate feedback feature may intrude on your business system to some extent. To prevent API call fluctuations from affecting your business logic, consider the following measures:</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>Use an asynchronous mode, such as a queue or event-driven approach, to call the API.</description></item>
        /// <item><description>Implement a fallback mechanism to protect your business logic, such as manual fallback or automatic fallback by using a circuit breaker.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionRequest
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionResponse
        /// </returns>
        public SmsConversionResponse SmsConversion(SmsConversionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SmsConversionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of the SMS message corresponding to each message ID to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP sent: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes successfully received and reported back by users.
        /// Conversion rate = OTP conversions / OTP sent.<remarks>
        /// <para>The conversion rate feedback feature may intrude on your business system to some extent. To prevent API call fluctuations from affecting your business logic, consider the following measures:</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>Use an asynchronous mode, such as a queue or event-driven approach, to call the API.</description></item>
        /// <item><description>Implement a fallback mechanism to protect your business logic, such as manual fallback or automatic fallback by using a circuit breaker.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionRequest
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionResponse
        /// </returns>
        public async Task<SmsConversionResponse> SmsConversionAsync(SmsConversionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SmsConversionWithOptionsAsync(request, runtime);
        }

    }
}
