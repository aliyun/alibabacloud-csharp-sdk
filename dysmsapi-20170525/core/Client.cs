// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Dysmsapi20170525.Models;

namespace AlibabaCloud.SDK.Dysmsapi20170525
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
        /// <para>添加验证码签名信息</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddExtCodeSignResponse
        /// </returns>
        public AddExtCodeSignResponse AddExtCodeSignWithOptions(AddExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddExtCodeSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>添加验证码签名信息</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddExtCodeSignResponse
        /// </returns>
        public async Task<AddExtCodeSignResponse> AddExtCodeSignWithOptionsAsync(AddExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddExtCodeSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>添加验证码签名信息</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// AddExtCodeSignResponse
        /// </returns>
        public AddExtCodeSignResponse AddExtCodeSign(AddExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddExtCodeSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>添加验证码签名信息</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// AddExtCodeSignResponse
        /// </returns>
        public async Task<AddExtCodeSignResponse> AddExtCodeSignAsync(AddExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddExtCodeSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or modifies a fixed menu for 5G messaging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>Only one fixed menu is supported under the same signature. Repeated calls overwrite the existing menu content.</description></item>
        /// </list>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddRcsSignMenuRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddRcsSignMenuResponse
        /// </returns>
        public AddRcsSignMenuResponse AddRcsSignMenuWithOptions(AddRcsSignMenuRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MenuContent))
            {
                query["MenuContent"] = request.MenuContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddRcsSignMenu",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddRcsSignMenuResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or modifies a fixed menu for 5G messaging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>Only one fixed menu is supported under the same signature. Repeated calls overwrite the existing menu content.</description></item>
        /// </list>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddRcsSignMenuRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddRcsSignMenuResponse
        /// </returns>
        public async Task<AddRcsSignMenuResponse> AddRcsSignMenuWithOptionsAsync(AddRcsSignMenuRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MenuContent))
            {
                query["MenuContent"] = request.MenuContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddRcsSignMenu",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddRcsSignMenuResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or modifies a fixed menu for 5G messaging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>Only one fixed menu is supported under the same signature. Repeated calls overwrite the existing menu content.</description></item>
        /// </list>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddRcsSignMenuRequest
        /// </param>
        /// 
        /// <returns>
        /// AddRcsSignMenuResponse
        /// </returns>
        public AddRcsSignMenuResponse AddRcsSignMenu(AddRcsSignMenuRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddRcsSignMenuWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or modifies a fixed menu for 5G messaging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>Only one fixed menu is supported under the same signature. Repeated calls overwrite the existing menu content.</description></item>
        /// </list>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddRcsSignMenuRequest
        /// </param>
        /// 
        /// <returns>
        /// AddRcsSignMenuResponse
        /// </returns>
        public async Task<AddRcsSignMenuResponse> AddRcsSignMenuAsync(AddRcsSignMenuRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddRcsSignMenuWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a short URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can create up to 3,000 short URLs per calendar year day.</description></item>
        /// <item><description>After a short URL is generated, it must undergo a security review. The review typically takes 10 minutes to 2 hours. The short URL cannot be accessed until the security review is passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddShortUrlResponse
        /// </returns>
        public AddShortUrlResponse AddShortUrlWithOptions(AddShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EffectiveDays))
            {
                body["EffectiveDays"] = request.EffectiveDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrlName))
            {
                body["ShortUrlName"] = request.ShortUrlName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                body["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddShortUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a short URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can create up to 3,000 short URLs per calendar year day.</description></item>
        /// <item><description>After a short URL is generated, it must undergo a security review. The review typically takes 10 minutes to 2 hours. The short URL cannot be accessed until the security review is passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddShortUrlResponse
        /// </returns>
        public async Task<AddShortUrlResponse> AddShortUrlWithOptionsAsync(AddShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EffectiveDays))
            {
                body["EffectiveDays"] = request.EffectiveDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrlName))
            {
                body["ShortUrlName"] = request.ShortUrlName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                body["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddShortUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a short URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can create up to 3,000 short URLs per calendar year day.</description></item>
        /// <item><description>After a short URL is generated, it must undergo a security review. The review typically takes 10 minutes to 2 hours. The short URL cannot be accessed until the security review is passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// AddShortUrlResponse
        /// </returns>
        public AddShortUrlResponse AddShortUrl(AddShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddShortUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a short URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can create up to 3,000 short URLs per calendar year day.</description></item>
        /// <item><description>After a short URL is generated, it must undergo a security review. The review typically takes 10 minutes to 2 hours. The short URL cannot be accessed until the security review is passed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// AddShortUrlResponse
        /// </returns>
        public async Task<AddShortUrlResponse> AddShortUrlAsync(AddShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddShortUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation is deprecated.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the signature-related API feature. To improve the review efficiency and approval rate of your signatures, use the new operation <a href="https://help.aliyun.com/document_detail/2807427.html">CreateSmsSign</a>.</description></item>
        /// <item><description>Individual users can apply for one signature per calendar day per Alibaba Cloud account. Enterprise users have no limit on the number of applications. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// <item><description>Signatures applied for through this operation are synchronized to the Short Message Service console. For information about how to manage signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// <item><description>After you submit a signature application, you can call the <a href="https://help.aliyun.com/document_detail/419283.html">QuerySmsSign</a> operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and call the <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a> operation to obtain the review status of the signature.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1 call per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSmsSignResponse
        /// </returns>
        public AddSmsSignResponse AddSmsSignWithOptions(AddSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignFileList))
            {
                body["SignFileList"] = request.SignFileList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation is deprecated.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the signature-related API feature. To improve the review efficiency and approval rate of your signatures, use the new operation <a href="https://help.aliyun.com/document_detail/2807427.html">CreateSmsSign</a>.</description></item>
        /// <item><description>Individual users can apply for one signature per calendar day per Alibaba Cloud account. Enterprise users have no limit on the number of applications. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// <item><description>Signatures applied for through this operation are synchronized to the Short Message Service console. For information about how to manage signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// <item><description>After you submit a signature application, you can call the <a href="https://help.aliyun.com/document_detail/419283.html">QuerySmsSign</a> operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and call the <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a> operation to obtain the review status of the signature.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1 call per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSmsSignResponse
        /// </returns>
        public async Task<AddSmsSignResponse> AddSmsSignWithOptionsAsync(AddSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignFileList))
            {
                body["SignFileList"] = request.SignFileList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation is deprecated.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the signature-related API feature. To improve the review efficiency and approval rate of your signatures, use the new operation <a href="https://help.aliyun.com/document_detail/2807427.html">CreateSmsSign</a>.</description></item>
        /// <item><description>Individual users can apply for one signature per calendar day per Alibaba Cloud account. Enterprise users have no limit on the number of applications. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// <item><description>Signatures applied for through this operation are synchronized to the Short Message Service console. For information about how to manage signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// <item><description>After you submit a signature application, you can call the <a href="https://help.aliyun.com/document_detail/419283.html">QuerySmsSign</a> operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and call the <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a> operation to obtain the review status of the signature.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1 call per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSmsSignResponse
        /// </returns>
        public AddSmsSignResponse AddSmsSign(AddSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddSmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation is deprecated.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the signature-related API feature. To improve the review efficiency and approval rate of your signatures, use the new operation <a href="https://help.aliyun.com/document_detail/2807427.html">CreateSmsSign</a>.</description></item>
        /// <item><description>Individual users can apply for one signature per calendar day per Alibaba Cloud account. Enterprise users have no limit on the number of applications. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// <item><description>Signatures applied for through this operation are synchronized to the Short Message Service console. For information about how to manage signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// <item><description>After you submit a signature application, you can call the <a href="https://help.aliyun.com/document_detail/419283.html">QuerySmsSign</a> operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and call the <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a> operation to obtain the review status of the signature.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1 call per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSmsSignResponse
        /// </returns>
        public async Task<AddSmsSignResponse> AddSmsSignAsync(AddSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddSmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation has been discontinued.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the template-related API features. To improve the review efficiency and approval rate of your templates, use the new operation <a href="https://help.aliyun.com/document_detail/2807431.html">CreateSmsTemplate</a>.</description></item>
        /// <item><description>You can commit up to 100 SMS template applications per calendar day through the API. Wait at least 30 seconds between submissions. If you apply for SMS templates through the <a href="https://dysms.console.aliyun.com/domestic/text/template">console</a>, there is no limit on the number of submissions.</description></item>
        /// <item><description>Template information submitted through the API is synchronized with the China Short Message Service (China SMS) console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you commit a template application, you can call the <a href="https://help.aliyun.com/document_detail/419289.html">QuerySmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and obtain the template review status through <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a>.</description></item>
        /// <item><description>China SMS templates and international/Hong Kong, Macao, and Taiwan SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users who verify your identity - Enterprise account can apply for promotional SMS messages and international/Hong Kong, Macao, and Taiwan messages. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.")]
        // Deprecated
        public AddSmsTemplateResponse AddSmsTemplateWithOptions(AddSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation has been discontinued.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the template-related API features. To improve the review efficiency and approval rate of your templates, use the new operation <a href="https://help.aliyun.com/document_detail/2807431.html">CreateSmsTemplate</a>.</description></item>
        /// <item><description>You can commit up to 100 SMS template applications per calendar day through the API. Wait at least 30 seconds between submissions. If you apply for SMS templates through the <a href="https://dysms.console.aliyun.com/domestic/text/template">console</a>, there is no limit on the number of submissions.</description></item>
        /// <item><description>Template information submitted through the API is synchronized with the China Short Message Service (China SMS) console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you commit a template application, you can call the <a href="https://help.aliyun.com/document_detail/419289.html">QuerySmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and obtain the template review status through <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a>.</description></item>
        /// <item><description>China SMS templates and international/Hong Kong, Macao, and Taiwan SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users who verify your identity - Enterprise account can apply for promotional SMS messages and international/Hong Kong, Macao, and Taiwan messages. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddSmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.")]
        // Deprecated
        public async Task<AddSmsTemplateResponse> AddSmsTemplateWithOptionsAsync(AddSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation has been discontinued.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the template-related API features. To improve the review efficiency and approval rate of your templates, use the new operation <a href="https://help.aliyun.com/document_detail/2807431.html">CreateSmsTemplate</a>.</description></item>
        /// <item><description>You can commit up to 100 SMS template applications per calendar day through the API. Wait at least 30 seconds between submissions. If you apply for SMS templates through the <a href="https://dysms.console.aliyun.com/domestic/text/template">console</a>, there is no limit on the number of submissions.</description></item>
        /// <item><description>Template information submitted through the API is synchronized with the China Short Message Service (China SMS) console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you commit a template application, you can call the <a href="https://help.aliyun.com/document_detail/419289.html">QuerySmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and obtain the template review status through <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a>.</description></item>
        /// <item><description>China SMS templates and international/Hong Kong, Macao, and Taiwan SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users who verify your identity - Enterprise account can apply for promotional SMS messages and international/Hong Kong, Macao, and Taiwan messages. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.")]
        // Deprecated
        public AddSmsTemplateResponse AddSmsTemplate(AddSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation has been discontinued.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and <a href="https://help.aliyun.com/document_detail/2806975.html">carrier requirements</a>, Alibaba Cloud has upgraded the template-related API features. To improve the review efficiency and approval rate of your templates, use the new operation <a href="https://help.aliyun.com/document_detail/2807431.html">CreateSmsTemplate</a>.</description></item>
        /// <item><description>You can commit up to 100 SMS template applications per calendar day through the API. Wait at least 30 seconds between submissions. If you apply for SMS templates through the <a href="https://dysms.console.aliyun.com/domestic/text/template">console</a>, there is no limit on the number of submissions.</description></item>
        /// <item><description>Template information submitted through the API is synchronized with the China Short Message Service (China SMS) console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you commit a template application, you can call the <a href="https://help.aliyun.com/document_detail/419289.html">QuerySmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and obtain the template review status through <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a>.</description></item>
        /// <item><description>China SMS templates and international/Hong Kong, Macao, and Taiwan SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users who verify your identity - Enterprise account can apply for promotional SMS messages and international/Hong Kong, Macao, and Taiwan messages. For more information about the differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Before you begin</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// AddSmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI AddSmsTemplate is deprecated, please use Dysmsapi::2017-05-25::CreateSmsTemplate instead.")]
        // Deprecated
        public async Task<AddSmsTemplateResponse> AddSmsTemplateAsync(AddSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Associates signatures with a template. When you use this template to send messages, the SMS service specifications corresponding to the template are applied to the associated signatures.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddTemplateSignRelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddTemplateSignRelResponse
        /// </returns>
        public AddTemplateSignRelResponse AddTemplateSignRelWithOptions(AddTemplateSignRelRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNames))
            {
                query["SignNames"] = request.SignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddTemplateSignRel",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddTemplateSignRelResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Associates signatures with a template. When you use this template to send messages, the SMS service specifications corresponding to the template are applied to the associated signatures.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddTemplateSignRelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddTemplateSignRelResponse
        /// </returns>
        public async Task<AddTemplateSignRelResponse> AddTemplateSignRelWithOptionsAsync(AddTemplateSignRelRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNames))
            {
                query["SignNames"] = request.SignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddTemplateSignRel",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddTemplateSignRelResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Associates signatures with a template. When you use this template to send messages, the SMS service specifications corresponding to the template are applied to the associated signatures.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddTemplateSignRelRequest
        /// </param>
        /// 
        /// <returns>
        /// AddTemplateSignRelResponse
        /// </returns>
        public AddTemplateSignRelResponse AddTemplateSignRel(AddTemplateSignRelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddTemplateSignRelWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Associates signatures with a template. When you use this template to send messages, the SMS service specifications corresponding to the template are applied to the associated signatures.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddTemplateSignRelRequest
        /// </param>
        /// 
        /// <returns>
        /// AddTemplateSignRelResponse
        /// </returns>
        public async Task<AddTemplateSignRelResponse> AddTemplateSignRelAsync(AddTemplateSignRelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddTemplateSignRelWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the qualification and authorization letter for a signature.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeSignatureQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeSignatureQualificationResponse
        /// </returns>
        public ChangeSignatureQualificationResponse ChangeSignatureQualificationWithOptions(ChangeSignatureQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureName))
            {
                query["SignatureName"] = request.SignatureName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChangeSignatureQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeSignatureQualificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the qualification and authorization letter for a signature.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeSignatureQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeSignatureQualificationResponse
        /// </returns>
        public async Task<ChangeSignatureQualificationResponse> ChangeSignatureQualificationWithOptionsAsync(ChangeSignatureQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureName))
            {
                query["SignatureName"] = request.SignatureName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChangeSignatureQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeSignatureQualificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the qualification and authorization letter for a signature.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeSignatureQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeSignatureQualificationResponse
        /// </returns>
        public ChangeSignatureQualificationResponse ChangeSignatureQualification(ChangeSignatureQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ChangeSignatureQualificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the qualification and authorization letter for a signature.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeSignatureQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeSignatureQualificationResponse
        /// </returns>
        public async Task<ChangeSignatureQualificationResponse> ChangeSignatureQualificationAsync(ChangeSignatureQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ChangeSignatureQualificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a phone number supports card messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>Use the new operation <a href="~~QueryMobilesCardSupport~~">QueryMobilesCardSupport</a> to query whether a phone number supports card messages.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 2,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckMobilesCardSupportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckMobilesCardSupportResponse
        /// </returns>
        public CheckMobilesCardSupportResponse CheckMobilesCardSupportWithOptions(CheckMobilesCardSupportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mobiles))
            {
                query["Mobiles"] = request.Mobiles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckMobilesCardSupport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckMobilesCardSupportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a phone number supports card messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>Use the new operation <a href="~~QueryMobilesCardSupport~~">QueryMobilesCardSupport</a> to query whether a phone number supports card messages.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 2,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckMobilesCardSupportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckMobilesCardSupportResponse
        /// </returns>
        public async Task<CheckMobilesCardSupportResponse> CheckMobilesCardSupportWithOptionsAsync(CheckMobilesCardSupportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mobiles))
            {
                query["Mobiles"] = request.Mobiles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckMobilesCardSupport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckMobilesCardSupportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a phone number supports card messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>Use the new operation <a href="~~QueryMobilesCardSupport~~">QueryMobilesCardSupport</a> to query whether a phone number supports card messages.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 2,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckMobilesCardSupportRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckMobilesCardSupportResponse
        /// </returns>
        public CheckMobilesCardSupportResponse CheckMobilesCardSupport(CheckMobilesCardSupportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CheckMobilesCardSupportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a phone number supports card messages.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>Use the new operation <a href="~~QueryMobilesCardSupport~~">QueryMobilesCardSupport</a> to query whether a phone number supports card messages.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 2,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckMobilesCardSupportRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckMobilesCardSupportResponse
        /// </returns>
        public async Task<CheckMobilesCardSupportResponse> CheckMobilesCardSupportAsync(CheckMobilesCardSupportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CheckMobilesCardSupportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description: Conversion rate = OTP conversions / OTP sends.</para>
        /// <list type="bullet">
        /// <item><description>OTP sends: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes converted (the user successfully obtains the verification code and reports it back).<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter from calling the conversion rate API from affecting your business logic, consider the following: </para>
        /// <list type="bullet">
        /// <item><description>Use an asynchronous mode (such as a queue or event-driven approach) to call the API. </description></item>
        /// <item><description>Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataIntlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataIntlResponse
        /// </returns>
        public ConversionDataIntlResponse ConversionDataIntlWithOptions(ConversionDataIntlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionRate))
            {
                query["ConversionRate"] = request.ConversionRate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTime))
            {
                query["ReportTime"] = request.ReportTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConversionDataIntl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConversionDataIntlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description: Conversion rate = OTP conversions / OTP sends.</para>
        /// <list type="bullet">
        /// <item><description>OTP sends: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes converted (the user successfully obtains the verification code and reports it back).<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter from calling the conversion rate API from affecting your business logic, consider the following: </para>
        /// <list type="bullet">
        /// <item><description>Use an asynchronous mode (such as a queue or event-driven approach) to call the API. </description></item>
        /// <item><description>Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataIntlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataIntlResponse
        /// </returns>
        public async Task<ConversionDataIntlResponse> ConversionDataIntlWithOptionsAsync(ConversionDataIntlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversionRate))
            {
                query["ConversionRate"] = request.ConversionRate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTime))
            {
                query["ReportTime"] = request.ReportTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConversionDataIntl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConversionDataIntlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description: Conversion rate = OTP conversions / OTP sends.</para>
        /// <list type="bullet">
        /// <item><description>OTP sends: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes converted (the user successfully obtains the verification code and reports it back).<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter from calling the conversion rate API from affecting your business logic, consider the following: </para>
        /// <list type="bullet">
        /// <item><description>Use an asynchronous mode (such as a queue or event-driven approach) to call the API. </description></item>
        /// <item><description>Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataIntlRequest
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataIntlResponse
        /// </returns>
        public ConversionDataIntlResponse ConversionDataIntl(ConversionDataIntlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ConversionDataIntlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports SMS conversion rate statistics to the Alibaba Cloud SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description: Conversion rate = OTP conversions / OTP sends.</para>
        /// <list type="bullet">
        /// <item><description>OTP sends: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversions: The number of verification codes converted (the user successfully obtains the verification code and reports it back).<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter from calling the conversion rate API from affecting your business logic, consider the following: </para>
        /// <list type="bullet">
        /// <item><description>Use an asynchronous mode (such as a queue or event-driven approach) to call the API. </description></item>
        /// <item><description>Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ConversionDataIntlRequest
        /// </param>
        /// 
        /// <returns>
        /// ConversionDataIntlResponse
        /// </returns>
        public async Task<ConversionDataIntlResponse> ConversionDataIntlAsync(ConversionDataIntlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ConversionDataIntlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a card SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation, or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Saves the card SMS template information, submits it to mobile phone manufacturers for review, and returns the template code.</description></item>
        /// <item><description>When you use CreateCardSmsTemplate to create a card SMS template, if the template contains templatetypes or events that are not supported by a manufacturer, the template is not committed to that manufacturer for review. For more information, see <a href="https://help.aliyun.com/document_detail/434611.html">Template types supported by manufacturers</a>.</description></item>
        /// <item><description>For more card SMS template examples, see <a href="https://help.aliyun.com/document_detail/435361.html">Card SMS template examples</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API invocations are throttled, which may affect your business. Invoke this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateCardSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateCardSmsTemplateResponse
        /// </returns>
        public CreateCardSmsTemplateResponse CreateCardSmsTemplateWithOptions(CreateCardSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateCardSmsTemplateShrinkRequest request = new CreateCardSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Template))
            {
                request.TemplateShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Template, "Template", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Factorys))
            {
                query["Factorys"] = request.Factorys;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memo))
            {
                query["Memo"] = request.Memo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateShrink))
            {
                query["Template"] = request.TemplateShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateCardSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateCardSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a card SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation, or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Saves the card SMS template information, submits it to mobile phone manufacturers for review, and returns the template code.</description></item>
        /// <item><description>When you use CreateCardSmsTemplate to create a card SMS template, if the template contains templatetypes or events that are not supported by a manufacturer, the template is not committed to that manufacturer for review. For more information, see <a href="https://help.aliyun.com/document_detail/434611.html">Template types supported by manufacturers</a>.</description></item>
        /// <item><description>For more card SMS template examples, see <a href="https://help.aliyun.com/document_detail/435361.html">Card SMS template examples</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API invocations are throttled, which may affect your business. Invoke this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateCardSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateCardSmsTemplateResponse
        /// </returns>
        public async Task<CreateCardSmsTemplateResponse> CreateCardSmsTemplateWithOptionsAsync(CreateCardSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateCardSmsTemplateShrinkRequest request = new CreateCardSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Template))
            {
                request.TemplateShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Template, "Template", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Factorys))
            {
                query["Factorys"] = request.Factorys;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memo))
            {
                query["Memo"] = request.Memo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateShrink))
            {
                query["Template"] = request.TemplateShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateCardSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateCardSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a card SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation, or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Saves the card SMS template information, submits it to mobile phone manufacturers for review, and returns the template code.</description></item>
        /// <item><description>When you use CreateCardSmsTemplate to create a card SMS template, if the template contains templatetypes or events that are not supported by a manufacturer, the template is not committed to that manufacturer for review. For more information, see <a href="https://help.aliyun.com/document_detail/434611.html">Template types supported by manufacturers</a>.</description></item>
        /// <item><description>For more card SMS template examples, see <a href="https://help.aliyun.com/document_detail/435361.html">Card SMS template examples</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API invocations are throttled, which may affect your business. Invoke this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateCardSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateCardSmsTemplateResponse
        /// </returns>
        public CreateCardSmsTemplateResponse CreateCardSmsTemplate(CreateCardSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateCardSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a card SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation, or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Saves the card SMS template information, submits it to mobile phone manufacturers for review, and returns the template code.</description></item>
        /// <item><description>When you use CreateCardSmsTemplate to create a card SMS template, if the template contains templatetypes or events that are not supported by a manufacturer, the template is not committed to that manufacturer for review. For more information, see <a href="https://help.aliyun.com/document_detail/434611.html">Template types supported by manufacturers</a>.</description></item>
        /// <item><description>For more card SMS template examples, see <a href="https://help.aliyun.com/document_detail/435361.html">Card SMS template examples</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API invocations are throttled, which may affect your business. Invoke this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateCardSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateCardSmsTemplateResponse
        /// </returns>
        public async Task<CreateCardSmsTemplateResponse> CreateCardSmsTemplateAsync(CreateCardSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateCardSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manages operation orders for digital SMS signatures.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates, updates, or deletes a signature.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateDigitalSignOrderRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSignOrderResponse
        /// </returns>
        public CreateDigitalSignOrderResponse CreateDigitalSignOrderWithOptions(CreateDigitalSignOrderRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateDigitalSignOrderShrinkRequest request = new CreateDigitalSignOrderShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderContext))
            {
                request.OrderContextShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderContext, "OrderContext", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtendMessage))
            {
                query["ExtendMessage"] = request.ExtendMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderContextShrink))
            {
                query["OrderContext"] = request.OrderContextShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderType))
            {
                query["OrderType"] = request.OrderType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationVersion))
            {
                query["QualificationVersion"] = request.QualificationVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignId))
            {
                query["SignId"] = request.SignId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignIndustry))
            {
                query["SignIndustry"] = request.SignIndustry;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Submitter))
            {
                query["Submitter"] = request.Submitter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDigitalSignOrder",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDigitalSignOrderResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manages operation orders for digital SMS signatures.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates, updates, or deletes a signature.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateDigitalSignOrderRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSignOrderResponse
        /// </returns>
        public async Task<CreateDigitalSignOrderResponse> CreateDigitalSignOrderWithOptionsAsync(CreateDigitalSignOrderRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateDigitalSignOrderShrinkRequest request = new CreateDigitalSignOrderShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderContext))
            {
                request.OrderContextShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderContext, "OrderContext", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtendMessage))
            {
                query["ExtendMessage"] = request.ExtendMessage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderContextShrink))
            {
                query["OrderContext"] = request.OrderContextShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderType))
            {
                query["OrderType"] = request.OrderType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationVersion))
            {
                query["QualificationVersion"] = request.QualificationVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignId))
            {
                query["SignId"] = request.SignId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignIndustry))
            {
                query["SignIndustry"] = request.SignIndustry;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Submitter))
            {
                query["Submitter"] = request.Submitter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDigitalSignOrder",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDigitalSignOrderResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manages operation orders for digital SMS signatures.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates, updates, or deletes a signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSignOrderRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSignOrderResponse
        /// </returns>
        public CreateDigitalSignOrderResponse CreateDigitalSignOrder(CreateDigitalSignOrderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDigitalSignOrderWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Manages operation orders for digital SMS signatures.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates, updates, or deletes a signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSignOrderRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSignOrderResponse
        /// </returns>
        public async Task<CreateDigitalSignOrderResponse> CreateDigitalSignOrderAsync(CreateDigitalSignOrderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDigitalSignOrderWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a digital SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a digital SMS template.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSmsTemplateResponse
        /// </returns>
        public CreateDigitalSmsTemplateResponse CreateDigitalSmsTemplateWithOptions(CreateDigitalSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContents))
            {
                query["TemplateContents"] = request.TemplateContents;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDigitalSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDigitalSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a digital SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a digital SMS template.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSmsTemplateResponse
        /// </returns>
        public async Task<CreateDigitalSmsTemplateResponse> CreateDigitalSmsTemplateWithOptionsAsync(CreateDigitalSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContents))
            {
                query["TemplateContents"] = request.TemplateContents;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDigitalSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDigitalSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a digital SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a digital SMS template.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSmsTemplateResponse
        /// </returns>
        public CreateDigitalSmsTemplateResponse CreateDigitalSmsTemplate(CreateDigitalSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDigitalSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a digital SMS template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a digital SMS template.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDigitalSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDigitalSmsTemplateResponse
        /// </returns>
        public async Task<CreateDigitalSmsTemplateResponse> CreateDigitalSmsTemplateAsync(CreateDigitalSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDigitalSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G messaging asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have obtained the OSS upload information by calling the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation with the BusinessType parameter set to fcMediaSms, and uploaded the file directly to OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">How to upload files to OSS</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you pass in the OSS key, an asset record is synchronously created and the asset code (assetCode) is returned. The format is ASSET_ followed by a timestamp and a random suffix. The review task is triggered asynchronously.</description></item>
        /// <item><description>The maximum size of an image is 20 MB. Supported formats include JPG, JPEG, PNG, BMP, and GIF. The maximum size of an audio file is 20 MB. Supported formats include AMR, MP3, M4A, and AAC. The maximum size of a video file is 20 MB. Supported formats include 3GP, MP4, and WEBM. The maximum size of a thumbnail is 10 KB. Supported formats include JPG, JPEG, PNG, and BMP.</description></item>
        /// <item><description>Thumbnails are optional for images, but required for audio and video files.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it expires. Expired assets do not count towards the asset quantity and storage capacity quotas.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, the Success parameter returns false and the Code parameter returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The Message parameter returns the specific verification error message.</description></item>
        /// <item><description><b>SIGN_NOT_FOUND</b>: The signature does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call the operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSAssetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSAssetResponse
        /// </returns>
        public CreateRCSAssetResponse CreateRCSAssetWithOptions(CreateRCSAssetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetFileOssKey))
            {
                query["AssetFileOssKey"] = request.AssetFileOssKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetFileType))
            {
                query["AssetFileType"] = request.AssetFileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThumbnailFileOssKey))
            {
                query["ThumbnailFileOssKey"] = request.ThumbnailFileOssKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSAsset",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSAssetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G messaging asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have obtained the OSS upload information by calling the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation with the BusinessType parameter set to fcMediaSms, and uploaded the file directly to OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">How to upload files to OSS</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you pass in the OSS key, an asset record is synchronously created and the asset code (assetCode) is returned. The format is ASSET_ followed by a timestamp and a random suffix. The review task is triggered asynchronously.</description></item>
        /// <item><description>The maximum size of an image is 20 MB. Supported formats include JPG, JPEG, PNG, BMP, and GIF. The maximum size of an audio file is 20 MB. Supported formats include AMR, MP3, M4A, and AAC. The maximum size of a video file is 20 MB. Supported formats include 3GP, MP4, and WEBM. The maximum size of a thumbnail is 10 KB. Supported formats include JPG, JPEG, PNG, and BMP.</description></item>
        /// <item><description>Thumbnails are optional for images, but required for audio and video files.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it expires. Expired assets do not count towards the asset quantity and storage capacity quotas.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, the Success parameter returns false and the Code parameter returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The Message parameter returns the specific verification error message.</description></item>
        /// <item><description><b>SIGN_NOT_FOUND</b>: The signature does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call the operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSAssetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSAssetResponse
        /// </returns>
        public async Task<CreateRCSAssetResponse> CreateRCSAssetWithOptionsAsync(CreateRCSAssetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetFileOssKey))
            {
                query["AssetFileOssKey"] = request.AssetFileOssKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetFileType))
            {
                query["AssetFileType"] = request.AssetFileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThumbnailFileOssKey))
            {
                query["ThumbnailFileOssKey"] = request.ThumbnailFileOssKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSAsset",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSAssetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G messaging asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have obtained the OSS upload information by calling the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation with the BusinessType parameter set to fcMediaSms, and uploaded the file directly to OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">How to upload files to OSS</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you pass in the OSS key, an asset record is synchronously created and the asset code (assetCode) is returned. The format is ASSET_ followed by a timestamp and a random suffix. The review task is triggered asynchronously.</description></item>
        /// <item><description>The maximum size of an image is 20 MB. Supported formats include JPG, JPEG, PNG, BMP, and GIF. The maximum size of an audio file is 20 MB. Supported formats include AMR, MP3, M4A, and AAC. The maximum size of a video file is 20 MB. Supported formats include 3GP, MP4, and WEBM. The maximum size of a thumbnail is 10 KB. Supported formats include JPG, JPEG, PNG, and BMP.</description></item>
        /// <item><description>Thumbnails are optional for images, but required for audio and video files.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it expires. Expired assets do not count towards the asset quantity and storage capacity quotas.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, the Success parameter returns false and the Code parameter returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The Message parameter returns the specific verification error message.</description></item>
        /// <item><description><b>SIGN_NOT_FOUND</b>: The signature does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call the operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSAssetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSAssetResponse
        /// </returns>
        public CreateRCSAssetResponse CreateRCSAsset(CreateRCSAssetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateRCSAssetWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G messaging asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G messaging signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have obtained the OSS upload information by calling the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation with the BusinessType parameter set to fcMediaSms, and uploaded the file directly to OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">How to upload files to OSS</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you pass in the OSS key, an asset record is synchronously created and the asset code (assetCode) is returned. The format is ASSET_ followed by a timestamp and a random suffix. The review task is triggered asynchronously.</description></item>
        /// <item><description>The maximum size of an image is 20 MB. Supported formats include JPG, JPEG, PNG, BMP, and GIF. The maximum size of an audio file is 20 MB. Supported formats include AMR, MP3, M4A, and AAC. The maximum size of a video file is 20 MB. Supported formats include 3GP, MP4, and WEBM. The maximum size of a thumbnail is 10 KB. Supported formats include JPG, JPEG, PNG, and BMP.</description></item>
        /// <item><description>Thumbnails are optional for images, but required for audio and video files.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it expires. Expired assets do not count towards the asset quantity and storage capacity quotas.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, the Success parameter returns false and the Code parameter returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The Message parameter returns the specific verification error message.</description></item>
        /// <item><description><b>SIGN_NOT_FOUND</b>: The signature does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Call the operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSAssetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSAssetResponse
        /// </returns>
        public async Task<CreateRCSAssetResponse> CreateRCSAssetAsync(CreateRCSAssetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateRCSAssetWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous task to query the 5G compatibility of terminals.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the CreateRCSMobileCapableTask operation to create a task that queries the 5G compatibility of terminals.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>The maximum QPS for the task submission operation is 5, and up to 100,000 mobile phone numbers can be submitted in a single request.</description></item>
        /// <item><description>After submission, you must asynchronously poll the results by calling the QueryRCSMobileCapableTaskResult operation.</description></item>
        /// <item><description>The task completes the query within a maximum of 1 hour.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSMobileCapableTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSMobileCapableTaskResponse
        /// </returns>
        public CreateRCSMobileCapableTaskResponse CreateRCSMobileCapableTaskWithOptions(CreateRCSMobileCapableTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbersFile))
            {
                query["PhoneNumbersFile"] = request.PhoneNumbersFile;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSMobileCapableTask",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSMobileCapableTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous task to query the 5G compatibility of terminals.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the CreateRCSMobileCapableTask operation to create a task that queries the 5G compatibility of terminals.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>The maximum QPS for the task submission operation is 5, and up to 100,000 mobile phone numbers can be submitted in a single request.</description></item>
        /// <item><description>After submission, you must asynchronously poll the results by calling the QueryRCSMobileCapableTaskResult operation.</description></item>
        /// <item><description>The task completes the query within a maximum of 1 hour.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSMobileCapableTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSMobileCapableTaskResponse
        /// </returns>
        public async Task<CreateRCSMobileCapableTaskResponse> CreateRCSMobileCapableTaskWithOptionsAsync(CreateRCSMobileCapableTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbersFile))
            {
                query["PhoneNumbersFile"] = request.PhoneNumbersFile;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSMobileCapableTask",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSMobileCapableTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous task to query the 5G compatibility of terminals.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the CreateRCSMobileCapableTask operation to create a task that queries the 5G compatibility of terminals.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>The maximum QPS for the task submission operation is 5, and up to 100,000 mobile phone numbers can be submitted in a single request.</description></item>
        /// <item><description>After submission, you must asynchronously poll the results by calling the QueryRCSMobileCapableTaskResult operation.</description></item>
        /// <item><description>The task completes the query within a maximum of 1 hour.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSMobileCapableTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSMobileCapableTaskResponse
        /// </returns>
        public CreateRCSMobileCapableTaskResponse CreateRCSMobileCapableTask(CreateRCSMobileCapableTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateRCSMobileCapableTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous task to query the 5G compatibility of terminals.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls the CreateRCSMobileCapableTask operation to create a task that queries the 5G compatibility of terminals.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>The maximum QPS for the task submission operation is 5, and up to 100,000 mobile phone numbers can be submitted in a single request.</description></item>
        /// <item><description>After submission, you must asynchronously poll the results by calling the QueryRCSMobileCapableTaskResult operation.</description></item>
        /// <item><description>The task completes the query within a maximum of 1 hour.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSMobileCapableTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSMobileCapableTaskResponse
        /// </returns>
        public async Task<CreateRCSMobileCapableTaskResponse> CreateRCSMobileCapableTaskAsync(CreateRCSMobileCapableTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateRCSMobileCapableTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>After a template is created and submitted, it must be reviewed. You can use the template to send messages only after it passes the review. The TemplateCode returned after a successful creation can be used as an input parameter for the <a href="~~SendRCS~~">SendRCS</a> and <a href="~~SendRCSReply~~">SendRCSReply</a> operations to send messages. The template variable rules specified in TemplateRule must correspond one-to-one with the variables in the template content.</para>
        /// <h2>QPS limit</h2>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSTemplateResponse
        /// </returns>
        public CreateRCSTemplateResponse CreateRCSTemplateWithOptions(CreateRCSTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignNames))
            {
                query["RelatedSignNames"] = request.RelatedSignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateFormat))
            {
                query["TemplateFormat"] = request.TemplateFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateMenu))
            {
                query["TemplateMenu"] = request.TemplateMenu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>After a template is created and submitted, it must be reviewed. You can use the template to send messages only after it passes the review. The TemplateCode returned after a successful creation can be used as an input parameter for the <a href="~~SendRCS~~">SendRCS</a> and <a href="~~SendRCSReply~~">SendRCSReply</a> operations to send messages. The template variable rules specified in TemplateRule must correspond one-to-one with the variables in the template content.</para>
        /// <h2>QPS limit</h2>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSTemplateResponse
        /// </returns>
        public async Task<CreateRCSTemplateResponse> CreateRCSTemplateWithOptionsAsync(CreateRCSTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignNames))
            {
                query["RelatedSignNames"] = request.RelatedSignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateFormat))
            {
                query["TemplateFormat"] = request.TemplateFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateMenu))
            {
                query["TemplateMenu"] = request.TemplateMenu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRCSTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRCSTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>After a template is created and submitted, it must be reviewed. You can use the template to send messages only after it passes the review. The TemplateCode returned after a successful creation can be used as an input parameter for the <a href="~~SendRCS~~">SendRCS</a> and <a href="~~SendRCSReply~~">SendRCSReply</a> operations to send messages. The template variable rules specified in TemplateRule must correspond one-to-one with the variables in the template content.</para>
        /// <h2>QPS limit</h2>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSTemplateResponse
        /// </returns>
        public CreateRCSTemplateResponse CreateRCSTemplate(CreateRCSTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateRCSTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>After a template is created and submitted, it must be reviewed. You can use the template to send messages only after it passes the review. The TemplateCode returned after a successful creation can be used as an input parameter for the <a href="~~SendRCS~~">SendRCS</a> and <a href="~~SendRCSReply~~">SendRCSReply</a> operations to send messages. The template variable rules specified in TemplateRule must correspond one-to-one with the variables in the template content.</para>
        /// <h2>QPS limit</h2>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateRCSTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRCSTemplateResponse
        /// </returns>
        public async Task<CreateRCSTemplateResponse> CreateRCSTemplateAsync(CreateRCSTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateRCSTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建短链</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSmartShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmartShortUrlResponse
        /// </returns>
        public CreateSmartShortUrlResponse CreateSmartShortUrlWithOptions(CreateSmartShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                query["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmartShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmartShortUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建短链</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSmartShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmartShortUrlResponse
        /// </returns>
        public async Task<CreateSmartShortUrlResponse> CreateSmartShortUrlWithOptionsAsync(CreateSmartShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                query["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmartShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmartShortUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建短链</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSmartShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmartShortUrlResponse
        /// </returns>
        public CreateSmartShortUrlResponse CreateSmartShortUrl(CreateSmartShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmartShortUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建短链</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSmartShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmartShortUrlResponse
        /// </returns>
        public async Task<CreateSmartShortUrlResponse> CreateSmartShortUrlAsync(CreateSmartShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmartShortUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an APP-ICP filing entity. Scenarios: ICP filing information must be uploaded when the signature source is APP. The signature source online APP is no longer supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The signature source <b>Released APP</b> is no longer supported.</notice>
        /// If you select Released APP as the signature source, you must upload an ICP filing screenshot.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAppIcpRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAppIcpRecordResponse
        /// </returns>
        public CreateSmsAppIcpRecordResponse CreateSmsAppIcpRecordWithOptions(CreateSmsAppIcpRecordRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppApprovalDate))
            {
                query["AppApprovalDate"] = request.AppApprovalDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpLicenseNumber))
            {
                query["AppIcpLicenseNumber"] = request.AppIcpLicenseNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordPic))
            {
                query["AppIcpRecordPic"] = request.AppIcpRecordPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppPrincipalUnitName))
            {
                query["AppPrincipalUnitName"] = request.AppPrincipalUnitName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppRuntimePic))
            {
                query["AppRuntimePic"] = request.AppRuntimePic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppServiceName))
            {
                query["AppServiceName"] = request.AppServiceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppStoreDownloadPic))
            {
                query["AppStoreDownloadPic"] = request.AppStoreDownloadPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                query["Domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsAppIcpRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsAppIcpRecordResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an APP-ICP filing entity. Scenarios: ICP filing information must be uploaded when the signature source is APP. The signature source online APP is no longer supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The signature source <b>Released APP</b> is no longer supported.</notice>
        /// If you select Released APP as the signature source, you must upload an ICP filing screenshot.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAppIcpRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAppIcpRecordResponse
        /// </returns>
        public async Task<CreateSmsAppIcpRecordResponse> CreateSmsAppIcpRecordWithOptionsAsync(CreateSmsAppIcpRecordRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppApprovalDate))
            {
                query["AppApprovalDate"] = request.AppApprovalDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpLicenseNumber))
            {
                query["AppIcpLicenseNumber"] = request.AppIcpLicenseNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordPic))
            {
                query["AppIcpRecordPic"] = request.AppIcpRecordPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppPrincipalUnitName))
            {
                query["AppPrincipalUnitName"] = request.AppPrincipalUnitName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppRuntimePic))
            {
                query["AppRuntimePic"] = request.AppRuntimePic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppServiceName))
            {
                query["AppServiceName"] = request.AppServiceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppStoreDownloadPic))
            {
                query["AppStoreDownloadPic"] = request.AppStoreDownloadPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                query["Domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsAppIcpRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsAppIcpRecordResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an APP-ICP filing entity. Scenarios: ICP filing information must be uploaded when the signature source is APP. The signature source online APP is no longer supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The signature source <b>Released APP</b> is no longer supported.</notice>
        /// If you select Released APP as the signature source, you must upload an ICP filing screenshot.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAppIcpRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAppIcpRecordResponse
        /// </returns>
        public CreateSmsAppIcpRecordResponse CreateSmsAppIcpRecord(CreateSmsAppIcpRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmsAppIcpRecordWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an APP-ICP filing entity. Scenarios: ICP filing information must be uploaded when the signature source is APP. The signature source online APP is no longer supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><notice>The signature source <b>Released APP</b> is no longer supported.</notice>
        /// If you select Released APP as the signature source, you must upload an ICP filing screenshot.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAppIcpRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAppIcpRecordResponse
        /// </returns>
        public async Task<CreateSmsAppIcpRecordResponse> CreateSmsAppIcpRecordAsync(CreateSmsAppIcpRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmsAppIcpRecordWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an authorization letter. If the qualification is applied for third-party use or the signature involves third-party rights, you must obtain third-party authorization and create an authorization letter before submitting the application.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you begin, read the <a href="https://help.aliyun.com/document_detail/56741.html">Authorization letter specifications</a>, download the <a href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/bvpcmo/%E6%8E%88%E6%9D%83%E5%A7%94%E6%89%98%E4%B9%A6%E6%A8%A1%E7%89%88.doc">authorization letter template</a>, fill in the template according to the specifications, stamp it, and upload it.</description></item>
        /// <item><description>The authorization letter you create can be used when you apply for SMS qualifications or SMS signatures. If your qualification or signature involves third-party use, you must create and submit an authorization letter.</description></item>
        /// <item><description>After creating an authorization letter, you can call <a href="~~QuerySmsAuthorizationLetter~~">QuerySmsAuthorizationLetter</a> to query the details of the created authorization letter. Authorization letter information created through the API is synchronized to the Short Message Service console.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsAuthorizationLetterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAuthorizationLetterResponse
        /// </returns>
        public CreateSmsAuthorizationLetterResponse CreateSmsAuthorizationLetterWithOptions(CreateSmsAuthorizationLetterRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsAuthorizationLetterShrinkRequest request = new CreateSmsAuthorizationLetterShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SignList))
            {
                request.SignListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SignList, "SignList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Authorization))
            {
                query["Authorization"] = request.Authorization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterExpDate))
            {
                query["AuthorizationLetterExpDate"] = request.AuthorizationLetterExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterName))
            {
                query["AuthorizationLetterName"] = request.AuthorizationLetterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterPic))
            {
                query["AuthorizationLetterPic"] = request.AuthorizationLetterPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProxyAuthorization))
            {
                query["ProxyAuthorization"] = request.ProxyAuthorization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignListShrink))
            {
                query["SignList"] = request.SignListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsAuthorizationLetter",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsAuthorizationLetterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an authorization letter. If the qualification is applied for third-party use or the signature involves third-party rights, you must obtain third-party authorization and create an authorization letter before submitting the application.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you begin, read the <a href="https://help.aliyun.com/document_detail/56741.html">Authorization letter specifications</a>, download the <a href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/bvpcmo/%E6%8E%88%E6%9D%83%E5%A7%94%E6%89%98%E4%B9%A6%E6%A8%A1%E7%89%88.doc">authorization letter template</a>, fill in the template according to the specifications, stamp it, and upload it.</description></item>
        /// <item><description>The authorization letter you create can be used when you apply for SMS qualifications or SMS signatures. If your qualification or signature involves third-party use, you must create and submit an authorization letter.</description></item>
        /// <item><description>After creating an authorization letter, you can call <a href="~~QuerySmsAuthorizationLetter~~">QuerySmsAuthorizationLetter</a> to query the details of the created authorization letter. Authorization letter information created through the API is synchronized to the Short Message Service console.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsAuthorizationLetterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAuthorizationLetterResponse
        /// </returns>
        public async Task<CreateSmsAuthorizationLetterResponse> CreateSmsAuthorizationLetterWithOptionsAsync(CreateSmsAuthorizationLetterRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsAuthorizationLetterShrinkRequest request = new CreateSmsAuthorizationLetterShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SignList))
            {
                request.SignListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SignList, "SignList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Authorization))
            {
                query["Authorization"] = request.Authorization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterExpDate))
            {
                query["AuthorizationLetterExpDate"] = request.AuthorizationLetterExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterName))
            {
                query["AuthorizationLetterName"] = request.AuthorizationLetterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterPic))
            {
                query["AuthorizationLetterPic"] = request.AuthorizationLetterPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProxyAuthorization))
            {
                query["ProxyAuthorization"] = request.ProxyAuthorization;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignListShrink))
            {
                query["SignList"] = request.SignListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsAuthorizationLetter",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsAuthorizationLetterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an authorization letter. If the qualification is applied for third-party use or the signature involves third-party rights, you must obtain third-party authorization and create an authorization letter before submitting the application.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you begin, read the <a href="https://help.aliyun.com/document_detail/56741.html">Authorization letter specifications</a>, download the <a href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/bvpcmo/%E6%8E%88%E6%9D%83%E5%A7%94%E6%89%98%E4%B9%A6%E6%A8%A1%E7%89%88.doc">authorization letter template</a>, fill in the template according to the specifications, stamp it, and upload it.</description></item>
        /// <item><description>The authorization letter you create can be used when you apply for SMS qualifications or SMS signatures. If your qualification or signature involves third-party use, you must create and submit an authorization letter.</description></item>
        /// <item><description>After creating an authorization letter, you can call <a href="~~QuerySmsAuthorizationLetter~~">QuerySmsAuthorizationLetter</a> to query the details of the created authorization letter. Authorization letter information created through the API is synchronized to the Short Message Service console.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAuthorizationLetterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAuthorizationLetterResponse
        /// </returns>
        public CreateSmsAuthorizationLetterResponse CreateSmsAuthorizationLetter(CreateSmsAuthorizationLetterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmsAuthorizationLetterWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an authorization letter. If the qualification is applied for third-party use or the signature involves third-party rights, you must obtain third-party authorization and create an authorization letter before submitting the application.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you begin, read the <a href="https://help.aliyun.com/document_detail/56741.html">Authorization letter specifications</a>, download the <a href="https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/bvpcmo/%E6%8E%88%E6%9D%83%E5%A7%94%E6%89%98%E4%B9%A6%E6%A8%A1%E7%89%88.doc">authorization letter template</a>, fill in the template according to the specifications, stamp it, and upload it.</description></item>
        /// <item><description>The authorization letter you create can be used when you apply for SMS qualifications or SMS signatures. If your qualification or signature involves third-party use, you must create and submit an authorization letter.</description></item>
        /// <item><description>After creating an authorization letter, you can call <a href="~~QuerySmsAuthorizationLetter~~">QuerySmsAuthorizationLetter</a> to query the details of the created authorization letter. Authorization letter information created through the API is synchronized to the Short Message Service console.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsAuthorizationLetterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsAuthorizationLetterResponse
        /// </returns>
        public async Task<CreateSmsAuthorizationLetterResponse> CreateSmsAuthorizationLetterAsync(CreateSmsAuthorizationLetterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmsAuthorizationLetterWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text message signature. A text message signature identifies the sender of a text message. Before you send text messages, you must apply for a signature and a template. The system adds the approved signature to the beginning of the message content and sends it to the recipient along with the content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Users who verify your identity - Individual account can apply for one formal signature per natural day under the same Alibaba Cloud account. Users who verify your identity - Enterprise account currently have no limits. For details about the differences in benefits between individual and enterprise users, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// <item><description>Read the <a href="https://help.aliyun.com/document_detail/108076.html">Signature specifications</a> to understand the specific review specifications for text message signatures.</description></item>
        /// <item><description>Signature information applied through the API operation undergoes synchronization in the Short Message Service console. For console Related operations, see <a href="https://help.aliyun.com/document_detail/108073.html">Text message signatures</a>.</description></item>
        /// <item><description>After committing a signature application, you can call the <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign</a> API operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> to obtain the review status messages of the signature through <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsSignResponse
        /// </returns>
        public CreateSmsSignResponse CreateSmsSignWithOptions(CreateSmsSignRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsSignShrinkRequest request = new CreateSmsSignShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordId))
            {
                query["AppIcpRecordId"] = request.AppIcpRecordId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThirdParty))
            {
                query["ThirdParty"] = request.ThirdParty;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkId))
            {
                query["TrademarkId"] = request.TrademarkId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text message signature. A text message signature identifies the sender of a text message. Before you send text messages, you must apply for a signature and a template. The system adds the approved signature to the beginning of the message content and sends it to the recipient along with the content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Users who verify your identity - Individual account can apply for one formal signature per natural day under the same Alibaba Cloud account. Users who verify your identity - Enterprise account currently have no limits. For details about the differences in benefits between individual and enterprise users, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// <item><description>Read the <a href="https://help.aliyun.com/document_detail/108076.html">Signature specifications</a> to understand the specific review specifications for text message signatures.</description></item>
        /// <item><description>Signature information applied through the API operation undergoes synchronization in the Short Message Service console. For console Related operations, see <a href="https://help.aliyun.com/document_detail/108073.html">Text message signatures</a>.</description></item>
        /// <item><description>After committing a signature application, you can call the <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign</a> API operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> to obtain the review status messages of the signature through <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsSignResponse
        /// </returns>
        public async Task<CreateSmsSignResponse> CreateSmsSignWithOptionsAsync(CreateSmsSignRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsSignShrinkRequest request = new CreateSmsSignShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordId))
            {
                query["AppIcpRecordId"] = request.AppIcpRecordId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThirdParty))
            {
                query["ThirdParty"] = request.ThirdParty;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkId))
            {
                query["TrademarkId"] = request.TrademarkId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text message signature. A text message signature identifies the sender of a text message. Before you send text messages, you must apply for a signature and a template. The system adds the approved signature to the beginning of the message content and sends it to the recipient along with the content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Users who verify your identity - Individual account can apply for one formal signature per natural day under the same Alibaba Cloud account. Users who verify your identity - Enterprise account currently have no limits. For details about the differences in benefits between individual and enterprise users, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// <item><description>Read the <a href="https://help.aliyun.com/document_detail/108076.html">Signature specifications</a> to understand the specific review specifications for text message signatures.</description></item>
        /// <item><description>Signature information applied through the API operation undergoes synchronization in the Short Message Service console. For console Related operations, see <a href="https://help.aliyun.com/document_detail/108073.html">Text message signatures</a>.</description></item>
        /// <item><description>After committing a signature application, you can call the <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign</a> API operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> to obtain the review status messages of the signature through <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsSignResponse
        /// </returns>
        public CreateSmsSignResponse CreateSmsSign(CreateSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a text message signature. A text message signature identifies the sender of a text message. Before you send text messages, you must apply for a signature and a template. The system adds the approved signature to the beginning of the message content and sends it to the recipient along with the content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Users who verify your identity - Individual account can apply for one formal signature per natural day under the same Alibaba Cloud account. Users who verify your identity - Enterprise account currently have no limits. For details about the differences in benefits between individual and enterprise users, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// <item><description>Read the <a href="https://help.aliyun.com/document_detail/108076.html">Signature specifications</a> to understand the specific review specifications for text message signatures.</description></item>
        /// <item><description>Signature information applied through the API operation undergoes synchronization in the Short Message Service console. For console Related operations, see <a href="https://help.aliyun.com/document_detail/108073.html">Text message signatures</a>.</description></item>
        /// <item><description>After committing a signature application, you can call the <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign</a> API operation to query the review status and details of the signature. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> to obtain the review status messages of the signature through <a href="https://help.aliyun.com/document_detail/120998.html">SignSmsReport</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsSignResponse
        /// </returns>
        public async Task<CreateSmsSignResponse> CreateSmsSignAsync(CreateSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>An SMS template defines the content that recipients receive, including variables and template body. You can apply for verification code, notification, or promotional SMS templates based on your business needs. SMS messages can be sent only after the template is approved.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>When applying for SMS templates through the API, allow at least 30 seconds between consecutive requests.</description></item>
        /// <item><description>Templates applied through the API are synchronized to the Short Message Service console in synchronization. For console-based operations on templates, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you submit a template application, you can call the <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and use <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a> to obtain the template review status.</description></item>
        /// <item><description>China mainland SMS templates and international/Hong Kong (China), Macao (China), and Taiwan (China) SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users that have completed verify your identity - Enterprise account can apply for promotional SMS and international/Hong Kong (China), Macao (China), and Taiwan (China) messages. For differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTemplateResponse
        /// </returns>
        public CreateSmsTemplateResponse CreateSmsTemplateWithOptions(CreateSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsTemplateShrinkRequest request = new CreateSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntlType))
            {
                query["IntlType"] = request.IntlType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignName))
            {
                query["RelatedSignName"] = request.RelatedSignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleSkuCode))
            {
                query["SaleSkuCode"] = request.SaleSkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrafficDriving))
            {
                query["TrafficDriving"] = request.TrafficDriving;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>An SMS template defines the content that recipients receive, including variables and template body. You can apply for verification code, notification, or promotional SMS templates based on your business needs. SMS messages can be sent only after the template is approved.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>When applying for SMS templates through the API, allow at least 30 seconds between consecutive requests.</description></item>
        /// <item><description>Templates applied through the API are synchronized to the Short Message Service console in synchronization. For console-based operations on templates, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you submit a template application, you can call the <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and use <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a> to obtain the template review status.</description></item>
        /// <item><description>China mainland SMS templates and international/Hong Kong (China), Macao (China), and Taiwan (China) SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users that have completed verify your identity - Enterprise account can apply for promotional SMS and international/Hong Kong (China), Macao (China), and Taiwan (China) messages. For differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTemplateResponse
        /// </returns>
        public async Task<CreateSmsTemplateResponse> CreateSmsTemplateWithOptionsAsync(CreateSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateSmsTemplateShrinkRequest request = new CreateSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntlType))
            {
                query["IntlType"] = request.IntlType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignName))
            {
                query["RelatedSignName"] = request.RelatedSignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleSkuCode))
            {
                query["SaleSkuCode"] = request.SaleSkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrafficDriving))
            {
                query["TrafficDriving"] = request.TrafficDriving;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>An SMS template defines the content that recipients receive, including variables and template body. You can apply for verification code, notification, or promotional SMS templates based on your business needs. SMS messages can be sent only after the template is approved.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>When applying for SMS templates through the API, allow at least 30 seconds between consecutive requests.</description></item>
        /// <item><description>Templates applied through the API are synchronized to the Short Message Service console in synchronization. For console-based operations on templates, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you submit a template application, you can call the <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and use <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a> to obtain the template review status.</description></item>
        /// <item><description>China mainland SMS templates and international/Hong Kong (China), Macao (China), and Taiwan (China) SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users that have completed verify your identity - Enterprise account can apply for promotional SMS and international/Hong Kong (China), Macao (China), and Taiwan (China) messages. For differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTemplateResponse
        /// </returns>
        public CreateSmsTemplateResponse CreateSmsTemplate(CreateSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>An SMS template defines the content that recipients receive, including variables and template body. You can apply for verification code, notification, or promotional SMS templates based on your business needs. SMS messages can be sent only after the template is approved.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>When applying for SMS templates through the API, allow at least 30 seconds between consecutive requests.</description></item>
        /// <item><description>Templates applied through the API are synchronized to the Short Message Service console in synchronization. For console-based operations on templates, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// <item><description>After you submit a template application, you can call the <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate</a> operation to query the template review status and details. You can also <a href="https://help.aliyun.com/document_detail/101508.html">configure receipt messages</a> and use <a href="https://help.aliyun.com/document_detail/120999.html">TemplateSmsReport</a> to obtain the template review status.</description></item>
        /// <item><description>China mainland SMS templates and international/Hong Kong (China), Macao (China), and Taiwan (China) SMS templates are not interchangeable. Apply for templates based on your business scenarios.</description></item>
        /// <item><description>Only users that have completed verify your identity - Enterprise account can apply for promotional SMS and international/Hong Kong (China), Macao (China), and Taiwan (China) messages. For differences between individual and enterprise user privileges, see <a href="https://help.aliyun.com/document_detail/55324.html">Usage notes</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTemplateResponse
        /// </returns>
        public async Task<CreateSmsTemplateResponse> CreateSmsTemplateAsync(CreateSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trademark entity. Scenarios: Upload trademark information when the signature source is set to trademark.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The trademark must be searchable on the China Trademark Office website of the National Intellectual Property Administration, and the trademark owner must match the enterprise name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTrademarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTrademarkResponse
        /// </returns>
        public CreateSmsTrademarkResponse CreateSmsTrademarkWithOptions(CreateSmsTrademarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkApplicantName))
            {
                query["TrademarkApplicantName"] = request.TrademarkApplicantName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkEffExpDate))
            {
                query["TrademarkEffExpDate"] = request.TrademarkEffExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkName))
            {
                query["TrademarkName"] = request.TrademarkName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkPic))
            {
                query["TrademarkPic"] = request.TrademarkPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkRegistrationNumber))
            {
                query["TrademarkRegistrationNumber"] = request.TrademarkRegistrationNumber;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsTrademark",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsTrademarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trademark entity. Scenarios: Upload trademark information when the signature source is set to trademark.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The trademark must be searchable on the China Trademark Office website of the National Intellectual Property Administration, and the trademark owner must match the enterprise name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTrademarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTrademarkResponse
        /// </returns>
        public async Task<CreateSmsTrademarkResponse> CreateSmsTrademarkWithOptionsAsync(CreateSmsTrademarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkApplicantName))
            {
                query["TrademarkApplicantName"] = request.TrademarkApplicantName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkEffExpDate))
            {
                query["TrademarkEffExpDate"] = request.TrademarkEffExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkName))
            {
                query["TrademarkName"] = request.TrademarkName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkPic))
            {
                query["TrademarkPic"] = request.TrademarkPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkRegistrationNumber))
            {
                query["TrademarkRegistrationNumber"] = request.TrademarkRegistrationNumber;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSmsTrademark",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSmsTrademarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trademark entity. Scenarios: Upload trademark information when the signature source is set to trademark.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The trademark must be searchable on the China Trademark Office website of the National Intellectual Property Administration, and the trademark owner must match the enterprise name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTrademarkRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTrademarkResponse
        /// </returns>
        public CreateSmsTrademarkResponse CreateSmsTrademark(CreateSmsTrademarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSmsTrademarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a trademark entity. Scenarios: Upload trademark information when the signature source is set to trademark.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The trademark must be searchable on the China Trademark Office website of the National Intellectual Property Administration, and the trademark owner must match the enterprise name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSmsTrademarkRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSmsTrademarkResponse
        /// </returns>
        public async Task<CreateSmsTrademarkResponse> CreateSmsTrademarkAsync(CreateSmsTrademarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSmsTrademarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExtCodeSignResponse
        /// </returns>
        public DeleteExtCodeSignResponse DeleteExtCodeSignWithOptions(DeleteExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExtCodeSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteExtCodeSignResponse
        /// </returns>
        public async Task<DeleteExtCodeSignResponse> DeleteExtCodeSignWithOptionsAsync(DeleteExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteExtCodeSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExtCodeSignResponse
        /// </returns>
        public DeleteExtCodeSignResponse DeleteExtCodeSign(DeleteExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteExtCodeSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteExtCodeSignResponse
        /// </returns>
        public async Task<DeleteExtCodeSignResponse> DeleteExtCodeSignAsync(DeleteExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteExtCodeSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Synchronously marks the asset as deleted and asynchronously triggers the vendor to clean up files.</description></item>
        /// <item><description>Deleted assets cannot be recovered. If you attempt to delete an already deleted asset, an error is returned.</description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The specific error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>ASSET_ALREADY_DELETED</b>: The asset is already deleted.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls within the limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteRCSAssetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRCSAssetResponse
        /// </returns>
        public DeleteRCSAssetResponse DeleteRCSAssetWithOptions(DeleteRCSAssetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRCSAsset",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRCSAssetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Synchronously marks the asset as deleted and asynchronously triggers the vendor to clean up files.</description></item>
        /// <item><description>Deleted assets cannot be recovered. If you attempt to delete an already deleted asset, an error is returned.</description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The specific error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>ASSET_ALREADY_DELETED</b>: The asset is already deleted.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls within the limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteRCSAssetRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRCSAssetResponse
        /// </returns>
        public async Task<DeleteRCSAssetResponse> DeleteRCSAssetWithOptionsAsync(DeleteRCSAssetRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRCSAsset",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRCSAssetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Synchronously marks the asset as deleted and asynchronously triggers the vendor to clean up files.</description></item>
        /// <item><description>Deleted assets cannot be recovered. If you attempt to delete an already deleted asset, an error is returned.</description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The specific error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>ASSET_ALREADY_DELETED</b>: The asset is already deleted.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls within the limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteRCSAssetRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRCSAssetResponse
        /// </returns>
        public DeleteRCSAssetResponse DeleteRCSAsset(DeleteRCSAssetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteRCSAssetWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Synchronously marks the asset as deleted and asynchronously triggers the vendor to clean up files.</description></item>
        /// <item><description>Deleted assets cannot be recovered. If you attempt to delete an already deleted asset, an error is returned.</description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the call fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter verification failed. The specific error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>ASSET_ALREADY_DELETED</b>: The asset is already deleted.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The queries per second (QPS) limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls within the limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteRCSAssetRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRCSAssetResponse
        /// </returns>
        public async Task<DeleteRCSAssetResponse> DeleteRCSAssetAsync(DeleteRCSAssetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteRCSAssetWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a short URL. After deletion, the short URL becomes unusable and cannot be restored to the original URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 100 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteShortUrlResponse
        /// </returns>
        public DeleteShortUrlResponse DeleteShortUrlWithOptions(DeleteShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                body["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteShortUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a short URL. After deletion, the short URL becomes unusable and cannot be restored to the original URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 100 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteShortUrlResponse
        /// </returns>
        public async Task<DeleteShortUrlResponse> DeleteShortUrlWithOptionsAsync(DeleteShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceUrl))
            {
                body["SourceUrl"] = request.SourceUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteShortUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a short URL. After deletion, the short URL becomes unusable and cannot be restored to the original URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 100 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteShortUrlResponse
        /// </returns>
        public DeleteShortUrlResponse DeleteShortUrl(DeleteShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteShortUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a short URL. After deletion, the short URL becomes unusable and cannot be restored to the original URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 100 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteShortUrlResponse
        /// </returns>
        public async Task<DeleteShortUrlResponse> DeleteShortUrlAsync(DeleteShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteShortUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS qualification that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Warning: A deleted qualification cannot be recovered and cannot be selected when you apply for signatures later. Proceed with caution.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified or deleted. You can withdraw the application on the Short Message Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification">console</a> before performing the operation.</description></item>
        /// <item><description>An approved qualification that is already bound to a signature cannot be deleted.</description></item>
        /// <item><description>A rejected qualification can be resubmitted for review after you <a href="~~UpdateSmsQualification~~">update the qualification information</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsQualificationResponse
        /// </returns>
        public DeleteSmsQualificationResponse DeleteSmsQualificationWithOptions(DeleteSmsQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsQualificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS qualification that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Warning: A deleted qualification cannot be recovered and cannot be selected when you apply for signatures later. Proceed with caution.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified or deleted. You can withdraw the application on the Short Message Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification">console</a> before performing the operation.</description></item>
        /// <item><description>An approved qualification that is already bound to a signature cannot be deleted.</description></item>
        /// <item><description>A rejected qualification can be resubmitted for review after you <a href="~~UpdateSmsQualification~~">update the qualification information</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsQualificationResponse
        /// </returns>
        public async Task<DeleteSmsQualificationResponse> DeleteSmsQualificationWithOptionsAsync(DeleteSmsQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsQualificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS qualification that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Warning: A deleted qualification cannot be recovered and cannot be selected when you apply for signatures later. Proceed with caution.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified or deleted. You can withdraw the application on the Short Message Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification">console</a> before performing the operation.</description></item>
        /// <item><description>An approved qualification that is already bound to a signature cannot be deleted.</description></item>
        /// <item><description>A rejected qualification can be resubmitted for review after you <a href="~~UpdateSmsQualification~~">update the qualification information</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsQualificationResponse
        /// </returns>
        public DeleteSmsQualificationResponse DeleteSmsQualification(DeleteSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSmsQualificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS qualification that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Warning: A deleted qualification cannot be recovered and cannot be selected when you apply for signatures later. Proceed with caution.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified or deleted. You can withdraw the application on the Short Message Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification">console</a> before performing the operation.</description></item>
        /// <item><description>An approved qualification that is already bound to a signature cannot be deleted.</description></item>
        /// <item><description>A rejected qualification can be resubmitted for review after you <a href="~~UpdateSmsQualification~~">update the qualification information</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsQualificationResponse
        /// </returns>
        public async Task<DeleteSmsQualificationResponse> DeleteSmsQualificationAsync(DeleteSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSmsQualificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS signature that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete signatures that have been withdrawn, failed the review, or passed the review. Signatures that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS signatures cannot be recovered, and the deleted signature can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Signature deletions performed through this API are subject to synchronization with the China Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsSignResponse
        /// </returns>
        public DeleteSmsSignResponse DeleteSmsSignWithOptions(DeleteSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS signature that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete signatures that have been withdrawn, failed the review, or passed the review. Signatures that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS signatures cannot be recovered, and the deleted signature can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Signature deletions performed through this API are subject to synchronization with the China Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsSignResponse
        /// </returns>
        public async Task<DeleteSmsSignResponse> DeleteSmsSignWithOptionsAsync(DeleteSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS signature that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete signatures that have been withdrawn, failed the review, or passed the review. Signatures that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS signatures cannot be recovered, and the deleted signature can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Signature deletions performed through this API are subject to synchronization with the China Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsSignResponse
        /// </returns>
        public DeleteSmsSignResponse DeleteSmsSign(DeleteSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS signature that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete signatures that have been withdrawn, failed the review, or passed the review. Signatures that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS signatures cannot be recovered, and the deleted signature can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Signature deletions performed through this API are subject to synchronization with the China Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsSignResponse
        /// </returns>
        public async Task<DeleteSmsSignResponse> DeleteSmsSignAsync(DeleteSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS template that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete templates that are withdrawn, rejected, or approved. Templates that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS templates cannot be recovered, and the deleted template can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Deleting a template through this API operation is synchronized to the Short Message Service (SMS) console. For information about template-related operations in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 1,000 calls per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsTemplateResponse
        /// </returns>
        public DeleteSmsTemplateResponse DeleteSmsTemplateWithOptions(DeleteSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS template that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete templates that are withdrawn, rejected, or approved. Templates that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS templates cannot be recovered, and the deleted template can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Deleting a template through this API operation is synchronized to the Short Message Service (SMS) console. For information about template-related operations in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 1,000 calls per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsTemplateResponse
        /// </returns>
        public async Task<DeleteSmsTemplateResponse> DeleteSmsTemplateWithOptionsAsync(DeleteSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS template that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete templates that are withdrawn, rejected, or approved. Templates that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS templates cannot be recovered, and the deleted template can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Deleting a template through this API operation is synchronized to the Short Message Service (SMS) console. For information about template-related operations in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 1,000 calls per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsTemplateResponse
        /// </returns>
        public DeleteSmsTemplateResponse DeleteSmsTemplate(DeleteSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SMS template that is no longer needed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can delete templates that are withdrawn, rejected, or approved. Templates that are under review cannot be deleted.</description></item>
        /// <item><description>Deleted SMS templates cannot be recovered, and the deleted template can no longer be used to send messages. Proceed with caution.</description></item>
        /// <item><description>Deleting a template through this API operation is synchronized to the Short Message Service (SMS) console. For information about template-related operations in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 1,000 calls per second. If this limit is exceeded, throttling is triggered, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSmsTemplateResponse
        /// </returns>
        public async Task<DeleteSmsTemplateResponse> DeleteSmsTemplateAsync(DeleteSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dissociates signatures from a template. After the dissociation, the SMS service specifications associated with the signatures no longer apply when the template is used to send messages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteTemplateSignRelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteTemplateSignRelResponse
        /// </returns>
        public DeleteTemplateSignRelResponse DeleteTemplateSignRelWithOptions(DeleteTemplateSignRelRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNames))
            {
                query["SignNames"] = request.SignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteTemplateSignRel",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteTemplateSignRelResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dissociates signatures from a template. After the dissociation, the SMS service specifications associated with the signatures no longer apply when the template is used to send messages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteTemplateSignRelRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteTemplateSignRelResponse
        /// </returns>
        public async Task<DeleteTemplateSignRelResponse> DeleteTemplateSignRelWithOptionsAsync(DeleteTemplateSignRelRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNames))
            {
                query["SignNames"] = request.SignNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteTemplateSignRel",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteTemplateSignRelResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dissociates signatures from a template. After the dissociation, the SMS service specifications associated with the signatures no longer apply when the template is used to send messages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteTemplateSignRelRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteTemplateSignRelResponse
        /// </returns>
        public DeleteTemplateSignRelResponse DeleteTemplateSignRel(DeleteTemplateSignRelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteTemplateSignRelWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dissociates signatures from a template. After the dissociation, the SMS service specifications associated with the signatures no longer apply when the template is used to send messages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteTemplateSignRelRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteTemplateSignRelResponse
        /// </returns>
        public async Task<DeleteTemplateSignRelResponse> DeleteTemplateSignRelAsync(DeleteTemplateSignRelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteTemplateSignRelWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the sending records and sending status of card SMS messages for a single phone number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCardSmsDetailsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsDetailsResponse
        /// </returns>
        public GetCardSmsDetailsResponse GetCardSmsDetailsWithOptions(GetCardSmsDetailsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizCardId))
            {
                query["BizCardId"] = request.BizCardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizDigitId))
            {
                query["BizDigitId"] = request.BizDigitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizSmsId))
            {
                query["BizSmsId"] = request.BizSmsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SendDate))
            {
                query["SendDate"] = request.SendDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCardSmsDetails",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCardSmsDetailsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the sending records and sending status of card SMS messages for a single phone number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCardSmsDetailsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsDetailsResponse
        /// </returns>
        public async Task<GetCardSmsDetailsResponse> GetCardSmsDetailsWithOptionsAsync(GetCardSmsDetailsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizCardId))
            {
                query["BizCardId"] = request.BizCardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizDigitId))
            {
                query["BizDigitId"] = request.BizDigitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizSmsId))
            {
                query["BizSmsId"] = request.BizSmsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SendDate))
            {
                query["SendDate"] = request.SendDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCardSmsDetails",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCardSmsDetailsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the sending records and sending status of card SMS messages for a single phone number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCardSmsDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsDetailsResponse
        /// </returns>
        public GetCardSmsDetailsResponse GetCardSmsDetails(GetCardSmsDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCardSmsDetailsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the sending records and sending status of card SMS messages for a single phone number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCardSmsDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsDetailsResponse
        /// </returns>
        public async Task<GetCardSmsDetailsResponse> GetCardSmsDetailsAsync(GetCardSmsDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCardSmsDetailsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the short link for a card message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The QPS limit for a single user calling this API operation is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Call this API operation at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCardSmsLinkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsLinkResponse
        /// </returns>
        public GetCardSmsLinkResponse GetCardSmsLinkWithOptions(GetCardSmsLinkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardCodeType))
            {
                query["CardCodeType"] = request.CardCodeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardLinkType))
            {
                query["CardLinkType"] = request.CardLinkType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateParamJson))
            {
                query["CardTemplateParamJson"] = request.CardTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomShortCodeJson))
            {
                query["CustomShortCodeJson"] = request.CustomShortCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                query["Domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                query["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                query["SignNameJson"] = request.SignNameJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCardSmsLink",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCardSmsLinkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the short link for a card message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The QPS limit for a single user calling this API operation is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Call this API operation at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCardSmsLinkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsLinkResponse
        /// </returns>
        public async Task<GetCardSmsLinkResponse> GetCardSmsLinkWithOptionsAsync(GetCardSmsLinkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardCodeType))
            {
                query["CardCodeType"] = request.CardCodeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardLinkType))
            {
                query["CardLinkType"] = request.CardLinkType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateParamJson))
            {
                query["CardTemplateParamJson"] = request.CardTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomShortCodeJson))
            {
                query["CustomShortCodeJson"] = request.CustomShortCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                query["Domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                query["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                query["SignNameJson"] = request.SignNameJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCardSmsLink",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCardSmsLinkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the short link for a card message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The QPS limit for a single user calling this API operation is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Call this API operation at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCardSmsLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsLinkResponse
        /// </returns>
        public GetCardSmsLinkResponse GetCardSmsLink(GetCardSmsLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCardSmsLinkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the short link for a card message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213273d4Xe6UEu#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The QPS limit for a single user calling this API operation is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your services. Call this API operation at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCardSmsLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCardSmsLinkResponse
        /// </returns>
        public async Task<GetCardSmsLinkResponse> GetCardSmsLinkAsync(GetCardSmsLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCardSmsLinkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Converts images and videos uploaded by users to the card message OSS storage into resource data for unified management, and returns resource IDs that users can manage on their own.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaResourceIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResourceIdResponse
        /// </returns>
        public GetMediaResourceIdResponse GetMediaResourceIdWithOptions(GetMediaResourceIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtendInfo))
            {
                query["ExtendInfo"] = request.ExtendInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileSize))
            {
                query["FileSize"] = request.FileSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memo))
            {
                query["Memo"] = request.Memo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssKey))
            {
                query["OssKey"] = request.OssKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaResourceId",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaResourceIdResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Converts images and videos uploaded by users to the card message OSS storage into resource data for unified management, and returns resource IDs that users can manage on their own.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaResourceIdRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResourceIdResponse
        /// </returns>
        public async Task<GetMediaResourceIdResponse> GetMediaResourceIdWithOptionsAsync(GetMediaResourceIdRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtendInfo))
            {
                query["ExtendInfo"] = request.ExtendInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileSize))
            {
                query["FileSize"] = request.FileSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memo))
            {
                query["Memo"] = request.Memo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssKey))
            {
                query["OssKey"] = request.OssKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaResourceId",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaResourceIdResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Converts images and videos uploaded by users to the card message OSS storage into resource data for unified management, and returns resource IDs that users can manage on their own.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaResourceIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResourceIdResponse
        /// </returns>
        public GetMediaResourceIdResponse GetMediaResourceId(GetMediaResourceIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetMediaResourceIdWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Converts images and videos uploaded by users to the card message OSS storage into resource data for unified management, and returns resource IDs that users can manage on their own.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaResourceIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResourceIdResponse
        /// </returns>
        public async Task<GetMediaResourceIdResponse> GetMediaResourceIdAsync(GetMediaResourceIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetMediaResourceIdWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Object Storage Service (OSS) resource configuration information for card text messages. This configuration information is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you invoke API operations related to card text messages, you must activate the card text message feature. Currently, the card text message feature is in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Media assets such as images and videos used in card text message templates can be uploaded to the OSS file system for storage. For file upload operations, refer to <a href="https://help.aliyun.com/document_detail/437303.html">OSS file upload</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit for a single user invoking this API operation is 300. If the limit is exceeded, API invocations are throttled, which may affect your services. Invoke the API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForCardTemplateResponse
        /// </returns>
        public GetOSSInfoForCardTemplateResponse GetOSSInfoForCardTemplateWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOSSInfoForCardTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOSSInfoForCardTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Object Storage Service (OSS) resource configuration information for card text messages. This configuration information is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you invoke API operations related to card text messages, you must activate the card text message feature. Currently, the card text message feature is in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Media assets such as images and videos used in card text message templates can be uploaded to the OSS file system for storage. For file upload operations, refer to <a href="https://help.aliyun.com/document_detail/437303.html">OSS file upload</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit for a single user invoking this API operation is 300. If the limit is exceeded, API invocations are throttled, which may affect your services. Invoke the API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForCardTemplateResponse
        /// </returns>
        public async Task<GetOSSInfoForCardTemplateResponse> GetOSSInfoForCardTemplateWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOSSInfoForCardTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOSSInfoForCardTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Object Storage Service (OSS) resource configuration information for card text messages. This configuration information is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you invoke API operations related to card text messages, you must activate the card text message feature. Currently, the card text message feature is in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Media assets such as images and videos used in card text message templates can be uploaded to the OSS file system for storage. For file upload operations, refer to <a href="https://help.aliyun.com/document_detail/437303.html">OSS file upload</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit for a single user invoking this API operation is 300. If the limit is exceeded, API invocations are throttled, which may affect your services. Invoke the API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetOSSInfoForCardTemplateResponse
        /// </returns>
        public GetOSSInfoForCardTemplateResponse GetOSSInfoForCardTemplate()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetOSSInfoForCardTemplateWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Object Storage Service (OSS) resource configuration information for card text messages. This configuration information is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before you invoke API operations related to card text messages, you must activate the card text message feature. Currently, the card text message feature is in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Media assets such as images and videos used in card text message templates can be uploaded to the OSS file system for storage. For file upload operations, refer to <a href="https://help.aliyun.com/document_detail/437303.html">OSS file upload</a>.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <para>The queries per second (QPS) limit for a single user invoking this API operation is 300. If the limit is exceeded, API invocations are throttled, which may affect your services. Invoke the API operation at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetOSSInfoForCardTemplateResponse
        /// </returns>
        public async Task<GetOSSInfoForCardTemplateResponse> GetOSSInfoForCardTemplateAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetOSSInfoForCardTemplateWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS resource configuration information that is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you create a signature or template, you can upload materials such as login page screenshots with links, backend page screenshots, software copyright certificates, and supplementary agreements. These materials help reviewers understand your business details. If you have multiple materials, you can combine them into a single file. Supported formats include png, jpg, jpeg, doc, docx, and pdf.</description></item>
        /// <item><description>Additional materials required for creating a signature or template can be uploaded to the OSS file system for storage. For file upload operations, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files to OSS</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOSSInfoForUploadFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForUploadFileResponse
        /// </returns>
        public GetOSSInfoForUploadFileResponse GetOSSInfoForUploadFileWithOptions(GetOSSInfoForUploadFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizType))
            {
                query["BizType"] = request.BizType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOSSInfoForUploadFile",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOSSInfoForUploadFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS resource configuration information that is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you create a signature or template, you can upload materials such as login page screenshots with links, backend page screenshots, software copyright certificates, and supplementary agreements. These materials help reviewers understand your business details. If you have multiple materials, you can combine them into a single file. Supported formats include png, jpg, jpeg, doc, docx, and pdf.</description></item>
        /// <item><description>Additional materials required for creating a signature or template can be uploaded to the OSS file system for storage. For file upload operations, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files to OSS</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOSSInfoForUploadFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForUploadFileResponse
        /// </returns>
        public async Task<GetOSSInfoForUploadFileResponse> GetOSSInfoForUploadFileWithOptionsAsync(GetOSSInfoForUploadFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizType))
            {
                query["BizType"] = request.BizType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOSSInfoForUploadFile",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOSSInfoForUploadFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS resource configuration information that is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you create a signature or template, you can upload materials such as login page screenshots with links, backend page screenshots, software copyright certificates, and supplementary agreements. These materials help reviewers understand your business details. If you have multiple materials, you can combine them into a single file. Supported formats include png, jpg, jpeg, doc, docx, and pdf.</description></item>
        /// <item><description>Additional materials required for creating a signature or template can be uploaded to the OSS file system for storage. For file upload operations, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files to OSS</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOSSInfoForUploadFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForUploadFileResponse
        /// </returns>
        public GetOSSInfoForUploadFileResponse GetOSSInfoForUploadFile(GetOSSInfoForUploadFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetOSSInfoForUploadFileWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS resource configuration information that is used for subsequent OSS file upload operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you create a signature or template, you can upload materials such as login page screenshots with links, backend page screenshots, software copyright certificates, and supplementary agreements. These materials help reviewers understand your business details. If you have multiple materials, you can combine them into a single file. Supported formats include png, jpg, jpeg, doc, docx, and pdf.</description></item>
        /// <item><description>Additional materials required for creating a signature or template can be uploaded to the OSS file system for storage. For file upload operations, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files to OSS</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOSSInfoForUploadFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOSSInfoForUploadFileResponse
        /// </returns>
        public async Task<GetOSSInfoForUploadFileResponse> GetOSSInfoForUploadFileAsync(GetOSSInfoForUploadFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetOSSInfoForUploadFileWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the OSS resource configuration information for qualification materials. This configuration information will be used for subsequent uploads of qualification files such as authorization letters and enterprise certificates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you apply for a qualification or signature, if the purpose is for other use or involves a third party, you must provide an <a href="https://help.aliyun.com/document_detail/56741.html">authorization letter</a>.</description></item>
        /// <item><description>After you use this API to obtain the OSS resource configuration information, upload the related qualification materials through OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files through OSS</a>.</description></item>
        /// <item><description>The names of files to be uploaded cannot contain Chinese characters or special symbols.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetQualificationOssInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQualificationOssInfoResponse
        /// </returns>
        public GetQualificationOssInfoResponse GetQualificationOssInfoWithOptions(GetQualificationOssInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizType))
            {
                query["BizType"] = request.BizType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQualificationOssInfo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQualificationOssInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the OSS resource configuration information for qualification materials. This configuration information will be used for subsequent uploads of qualification files such as authorization letters and enterprise certificates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you apply for a qualification or signature, if the purpose is for other use or involves a third party, you must provide an <a href="https://help.aliyun.com/document_detail/56741.html">authorization letter</a>.</description></item>
        /// <item><description>After you use this API to obtain the OSS resource configuration information, upload the related qualification materials through OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files through OSS</a>.</description></item>
        /// <item><description>The names of files to be uploaded cannot contain Chinese characters or special symbols.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetQualificationOssInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQualificationOssInfoResponse
        /// </returns>
        public async Task<GetQualificationOssInfoResponse> GetQualificationOssInfoWithOptionsAsync(GetQualificationOssInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizType))
            {
                query["BizType"] = request.BizType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQualificationOssInfo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQualificationOssInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the OSS resource configuration information for qualification materials. This configuration information will be used for subsequent uploads of qualification files such as authorization letters and enterprise certificates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you apply for a qualification or signature, if the purpose is for other use or involves a third party, you must provide an <a href="https://help.aliyun.com/document_detail/56741.html">authorization letter</a>.</description></item>
        /// <item><description>After you use this API to obtain the OSS resource configuration information, upload the related qualification materials through OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files through OSS</a>.</description></item>
        /// <item><description>The names of files to be uploaded cannot contain Chinese characters or special symbols.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetQualificationOssInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQualificationOssInfoResponse
        /// </returns>
        public GetQualificationOssInfoResponse GetQualificationOssInfo(GetQualificationOssInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetQualificationOssInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the OSS resource configuration information for qualification materials. This configuration information will be used for subsequent uploads of qualification files such as authorization letters and enterprise certificates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>When you apply for a qualification or signature, if the purpose is for other use or involves a third party, you must provide an <a href="https://help.aliyun.com/document_detail/56741.html">authorization letter</a>.</description></item>
        /// <item><description>After you use this API to obtain the OSS resource configuration information, upload the related qualification materials through OSS. For more information, see <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files through OSS</a>.</description></item>
        /// <item><description>The names of files to be uploaded cannot contain Chinese characters or special symbols.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetQualificationOssInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQualificationOssInfoResponse
        /// </returns>
        public async Task<GetQualificationOssInfoResponse> GetQualificationOssInfoAsync(GetQualificationOssInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetQualificationOssInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Operation description</h2>
        /// <para>Queries the complete information of a signature by signature name, including Chatbot information, service information, registration results, and listing results.</para>
        /// <h2>Rate limit</h2>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRCSSignatureResponse
        /// </returns>
        public GetRCSSignatureResponse GetRCSSignatureWithOptions(GetRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRCSSignatureResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Operation description</h2>
        /// <para>Queries the complete information of a signature by signature name, including Chatbot information, service information, registration results, and listing results.</para>
        /// <h2>Rate limit</h2>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRCSSignatureResponse
        /// </returns>
        public async Task<GetRCSSignatureResponse> GetRCSSignatureWithOptionsAsync(GetRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRCSSignatureResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Operation description</h2>
        /// <para>Queries the complete information of a signature by signature name, including Chatbot information, service information, registration results, and listing results.</para>
        /// <h2>Rate limit</h2>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRCSSignatureResponse
        /// </returns>
        public GetRCSSignatureResponse GetRCSSignature(GetRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetRCSSignatureWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</para>
        /// <h2>Operation description</h2>
        /// <para>Queries the complete information of a signature by signature name, including Chatbot information, service information, registration results, and listing results.</para>
        /// <h2>Rate limit</h2>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRCSSignatureResponse
        /// </returns>
        public async Task<GetRCSSignatureResponse> GetRCSSignatureAsync(GetRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetRCSSignatureWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS information for OCR.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsOcrOssInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsOcrOssInfoResponse
        /// </returns>
        public GetSmsOcrOssInfoResponse GetSmsOcrOssInfoWithOptions(GetSmsOcrOssInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskType))
            {
                query["TaskType"] = request.TaskType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsOcrOssInfo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsOcrOssInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS information for OCR.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsOcrOssInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsOcrOssInfoResponse
        /// </returns>
        public async Task<GetSmsOcrOssInfoResponse> GetSmsOcrOssInfoWithOptionsAsync(GetSmsOcrOssInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskType))
            {
                query["TaskType"] = request.TaskType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsOcrOssInfo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsOcrOssInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS information for OCR.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsOcrOssInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsOcrOssInfoResponse
        /// </returns>
        public GetSmsOcrOssInfoResponse GetSmsOcrOssInfo(GetSmsOcrOssInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSmsOcrOssInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the OSS information for OCR.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsOcrOssInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsOcrOssInfoResponse
        /// </returns>
        public async Task<GetSmsOcrOssInfoResponse> GetSmsOcrOssInfoAsync(GetSmsOcrOssInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSmsOcrOssInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a signature after the application is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query only the information of signatures that are <b>created for the first time</b> or <b>most recently approved</b>.</description></item>
        /// <item><description>For more information about the changes to the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Review duration: In most cases, Alibaba Cloud completes the review within 2 hours after a signature is submitted. Review working hours are 09:00 to 19:00 from Monday to Sunday. The review time is extended during statutory holidays.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign</a> operation, or modify the unapproved signature on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Signature Management</a> page.</description></item>
        /// <item><description>You can call the <a href="~~QuerySmsSignList~~">QuerySmsSignList</a> operation to query all signatures under your account, including the signature review status, signature type, and signature name.</description></item>
        /// <item><description>The queries per second (QPS) limit per user for this operation is 150. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsSignResponse
        /// </returns>
        public GetSmsSignResponse GetSmsSignWithOptions(GetSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a signature after the application is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query only the information of signatures that are <b>created for the first time</b> or <b>most recently approved</b>.</description></item>
        /// <item><description>For more information about the changes to the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Review duration: In most cases, Alibaba Cloud completes the review within 2 hours after a signature is submitted. Review working hours are 09:00 to 19:00 from Monday to Sunday. The review time is extended during statutory holidays.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign</a> operation, or modify the unapproved signature on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Signature Management</a> page.</description></item>
        /// <item><description>You can call the <a href="~~QuerySmsSignList~~">QuerySmsSignList</a> operation to query all signatures under your account, including the signature review status, signature type, and signature name.</description></item>
        /// <item><description>The queries per second (QPS) limit per user for this operation is 150. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsSignResponse
        /// </returns>
        public async Task<GetSmsSignResponse> GetSmsSignWithOptionsAsync(GetSmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a signature after the application is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query only the information of signatures that are <b>created for the first time</b> or <b>most recently approved</b>.</description></item>
        /// <item><description>For more information about the changes to the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Review duration: In most cases, Alibaba Cloud completes the review within 2 hours after a signature is submitted. Review working hours are 09:00 to 19:00 from Monday to Sunday. The review time is extended during statutory holidays.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign</a> operation, or modify the unapproved signature on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Signature Management</a> page.</description></item>
        /// <item><description>You can call the <a href="~~QuerySmsSignList~~">QuerySmsSignList</a> operation to query all signatures under your account, including the signature review status, signature type, and signature name.</description></item>
        /// <item><description>The queries per second (QPS) limit per user for this operation is 150. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsSignResponse
        /// </returns>
        public GetSmsSignResponse GetSmsSign(GetSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a signature after the application is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can query only the information of signatures that are <b>created for the first time</b> or <b>most recently approved</b>.</description></item>
        /// <item><description>For more information about the changes to the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>Review duration: In most cases, Alibaba Cloud completes the review within 2 hours after a signature is submitted. Review working hours are 09:00 to 19:00 from Monday to Sunday. The review time is extended during statutory holidays.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign</a> operation, or modify the unapproved signature on the <a href="https://dysms.console.aliyun.com/domestic/text/sign">Signature Management</a> page.</description></item>
        /// <item><description>You can call the <a href="~~QuerySmsSignList~~">QuerySmsSignList</a> operation to query all signatures under your account, including the signature review status, signature type, and signature name.</description></item>
        /// <item><description>The queries per second (QPS) limit per user for this operation is 150. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsSignResponse
        /// </returns>
        public async Task<GetSmsSignResponse> GetSmsSignAsync(GetSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a message template to check the review status after the template is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after the template is submitted. The review working hours are 09:00 to 19:00 from Monday to Sunday, and the review time is extended for statutory holidays.</description></item>
        /// <item><description>If the template fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="~~UpdateSmsTemplate~~">UpdateSmsTemplate</a> operation, or modify the message template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single template by template code. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateResponse
        /// </returns>
        public GetSmsTemplateResponse GetSmsTemplateWithOptions(GetSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a message template to check the review status after the template is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after the template is submitted. The review working hours are 09:00 to 19:00 from Monday to Sunday, and the review time is extended for statutory holidays.</description></item>
        /// <item><description>If the template fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="~~UpdateSmsTemplate~~">UpdateSmsTemplate</a> operation, or modify the message template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single template by template code. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateResponse
        /// </returns>
        public async Task<GetSmsTemplateResponse> GetSmsTemplateWithOptionsAsync(GetSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a message template to check the review status after the template is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after the template is submitted. The review working hours are 09:00 to 19:00 from Monday to Sunday, and the review time is extended for statutory holidays.</description></item>
        /// <item><description>If the template fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="~~UpdateSmsTemplate~~">UpdateSmsTemplate</a> operation, or modify the message template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single template by template code. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateResponse
        /// </returns>
        public GetSmsTemplateResponse GetSmsTemplate(GetSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review details of a message template to check the review status after the template is submitted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and template operations for Short Message Service</a>.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after the template is submitted. The review working hours are 09:00 to 19:00 from Monday to Sunday, and the review time is extended for statutory holidays.</description></item>
        /// <item><description>If the template fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="~~UpdateSmsTemplate~~">UpdateSmsTemplate</a> operation, or modify the message template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single template by template code. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> operation to query the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateResponse
        /// </returns>
        public async Task<GetSmsTemplateResponse> GetSmsTemplateAsync(GetSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a template list (new operation).</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetSmsTemplateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateListResponse
        /// </returns>
        public GetSmsTemplateListResponse GetSmsTemplateListWithOptions(GetSmsTemplateListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetSmsTemplateListShrinkRequest request = new GetSmsTemplateListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.UsableStateList))
            {
                request.UsableStateListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.UsableStateList, "UsableStateList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuditStatus))
            {
                query["AuditStatus"] = request.AuditStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateTag))
            {
                query["TemplateTag"] = request.TemplateTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsableStateListShrink))
            {
                query["UsableStateList"] = request.UsableStateListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsTemplateList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsTemplateListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a template list (new operation).</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetSmsTemplateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateListResponse
        /// </returns>
        public async Task<GetSmsTemplateListResponse> GetSmsTemplateListWithOptionsAsync(GetSmsTemplateListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetSmsTemplateListShrinkRequest request = new GetSmsTemplateListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.UsableStateList))
            {
                request.UsableStateListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.UsableStateList, "UsableStateList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuditStatus))
            {
                query["AuditStatus"] = request.AuditStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateTag))
            {
                query["TemplateTag"] = request.TemplateTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsableStateListShrink))
            {
                query["UsableStateList"] = request.UsableStateListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsTemplateList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSmsTemplateListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a template list (new operation).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsTemplateListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateListResponse
        /// </returns>
        public GetSmsTemplateListResponse GetSmsTemplateList(GetSmsTemplateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSmsTemplateListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a template list (new operation).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSmsTemplateListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSmsTemplateListResponse
        /// </returns>
        public async Task<GetSmsTemplateListResponse> GetSmsTemplateListAsync(GetSmsTemplateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSmsTemplateListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Tags are markers that you add to templates. Each tag consists of a key-value pair (Key-Value). You can query the template codes bound to a tag key-value pair, or query all tags bound to a specific template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can log on to the Short Message Service (SMS) console and go to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page to filter SMS templates that are bound to tag key-value pairs, or click <b>Details</b> in the Actions column to view the tags that are bound to the current template.</para>
        /// <h3>QPS limit</h3>
        /// <para>The per-user QPS limit of this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Call this operation properly.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags are markers that you add to templates. Each tag consists of a key-value pair (Key-Value). You can query the template codes bound to a tag key-value pair, or query all tags bound to a specific template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can log on to the Short Message Service (SMS) console and go to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page to filter SMS templates that are bound to tag key-value pairs, or click <b>Details</b> in the Actions column to view the tags that are bound to the current template.</para>
        /// <h3>QPS limit</h3>
        /// <para>The per-user QPS limit of this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Call this operation properly.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags are markers that you add to templates. Each tag consists of a key-value pair (Key-Value). You can query the template codes bound to a tag key-value pair, or query all tags bound to a specific template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can log on to the Short Message Service (SMS) console and go to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page to filter SMS templates that are bound to tag key-value pairs, or click <b>Details</b> in the Actions column to view the tags that are bound to the current template.</para>
        /// <h3>QPS limit</h3>
        /// <para>The per-user QPS limit of this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Call this operation properly.</para>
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
        /// <para>Tags are markers that you add to templates. Each tag consists of a key-value pair (Key-Value). You can query the template codes bound to a tag key-value pair, or query all tags bound to a specific template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can log on to the Short Message Service (SMS) console and go to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page to filter SMS templates that are bound to tag key-value pairs, or click <b>Details</b> in the Actions column to view the tags that are bound to the current template.</para>
        /// <h3>QPS limit</h3>
        /// <para>The per-user QPS limit of this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Call this operation properly.</para>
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
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. To improve the review efficiency and approval rate of your signatures, use the new <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign - Update SMS signature</a> API operation.</description></item>
        /// <item><description>You can only modify signatures that have failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After you invoke this API operation to modify a signature, an autocommit is triggered to commit the signature for review, and the signature enters the pending review state.</description></item>
        /// <item><description>Signature modifications made by invoking this API operation undergo synchronization to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsSignResponse
        /// </returns>
        public ModifySmsSignResponse ModifySmsSignWithOptions(ModifySmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignFileList))
            {
                body["SignFileList"] = request.SignFileList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifySmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifySmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. To improve the review efficiency and approval rate of your signatures, use the new <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign - Update SMS signature</a> API operation.</description></item>
        /// <item><description>You can only modify signatures that have failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After you invoke this API operation to modify a signature, an autocommit is triggered to commit the signature for review, and the signature enters the pending review state.</description></item>
        /// <item><description>Signature modifications made by invoking this API operation undergo synchronization to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsSignResponse
        /// </returns>
        public async Task<ModifySmsSignResponse> ModifySmsSignWithOptionsAsync(ModifySmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignFileList))
            {
                body["SignFileList"] = request.SignFileList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifySmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifySmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. To improve the review efficiency and approval rate of your signatures, use the new <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign - Update SMS signature</a> API operation.</description></item>
        /// <item><description>You can only modify signatures that have failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After you invoke this API operation to modify a signature, an autocommit is triggered to commit the signature for review, and the signature enters the pending review state.</description></item>
        /// <item><description>Signature modifications made by invoking this API operation undergo synchronization to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsSignResponse
        /// </returns>
        public ModifySmsSignResponse ModifySmsSign(ModifySmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifySmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. To improve the review efficiency and approval rate of your signatures, use the new <a href="https://help.aliyun.com/document_detail/2807428.html">UpdateSmsSign - Update SMS signature</a> API operation.</description></item>
        /// <item><description>You can only modify signatures that have failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After you invoke this API operation to modify a signature, an autocommit is triggered to commit the signature for review, and the signature enters the pending review state.</description></item>
        /// <item><description>Signature modifications made by invoking this API operation undergo synchronization to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsSignResponse
        /// </returns>
        public async Task<ModifySmsSignResponse> ModifySmsSignAsync(ModifySmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifySmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of telecom carriers, Alibaba Cloud has upgraded the features of template-related API operations. To improve the review efficiency and approval rate of your templates, use the new <a href="https://help.aliyun.com/document_detail/2807432.html">UpdateSmsTemplate - Modify SMS templates</a> API operation.</description></item>
        /// <item><description>You can only modify templates that failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After modifying the template by calling this API operation, resubmit it for review.</description></item>
        /// <item><description>Template modifications made through API operations are synchronized to the Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.")]
        // Deprecated
        public ModifySmsTemplateResponse ModifySmsTemplateWithOptions(ModifySmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifySmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifySmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of telecom carriers, Alibaba Cloud has upgraded the features of template-related API operations. To improve the review efficiency and approval rate of your templates, use the new <a href="https://help.aliyun.com/document_detail/2807432.html">UpdateSmsTemplate - Modify SMS templates</a> API operation.</description></item>
        /// <item><description>You can only modify templates that failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After modifying the template by calling this API operation, resubmit it for review.</description></item>
        /// <item><description>Template modifications made through API operations are synchronized to the Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.")]
        // Deprecated
        public async Task<ModifySmsTemplateResponse> ModifySmsTemplateWithOptionsAsync(ModifySmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifySmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifySmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of telecom carriers, Alibaba Cloud has upgraded the features of template-related API operations. To improve the review efficiency and approval rate of your templates, use the new <a href="https://help.aliyun.com/document_detail/2807432.html">UpdateSmsTemplate - Modify SMS templates</a> API operation.</description></item>
        /// <item><description>You can only modify templates that failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After modifying the template by calling this API operation, resubmit it for review.</description></item>
        /// <item><description>Template modifications made through API operations are synchronized to the Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.")]
        // Deprecated
        public ModifySmsTemplateResponse ModifySmsTemplate(ModifySmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifySmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of telecom carriers, Alibaba Cloud has upgraded the features of template-related API operations. To improve the review efficiency and approval rate of your templates, use the new <a href="https://help.aliyun.com/document_detail/2807432.html">UpdateSmsTemplate - Modify SMS templates</a> API operation.</description></item>
        /// <item><description>You can only modify templates that failed the review. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. After modifying the template by calling this API operation, resubmit it for review.</description></item>
        /// <item><description>Template modifications made through API operations are synchronized to the Short Message Service console. For related operations on templates in the console, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 1,000 calls per second. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable frequency.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifySmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI ModifySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::UpdateSmsTemplate instead.")]
        // Deprecated
        public async Task<ModifySmsTemplateResponse> ModifySmsTemplateAsync(ModifySmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifySmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a card message template and returns review information from mobile phone manufacturers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>The card message service is currently in an internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>You can also log on to the console and go to the <a href="https://dysms.console.aliyun.com/domestic/card">China Card Messages</a> page to view the review status of card message templates on the Template Management tab.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this API appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateResponse
        /// </returns>
        public QueryCardSmsTemplateResponse QueryCardSmsTemplateWithOptions(QueryCardSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryCardSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryCardSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a card message template and returns review information from mobile phone manufacturers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>The card message service is currently in an internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>You can also log on to the console and go to the <a href="https://dysms.console.aliyun.com/domestic/card">China Card Messages</a> page to view the review status of card message templates on the Template Management tab.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this API appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateResponse
        /// </returns>
        public async Task<QueryCardSmsTemplateResponse> QueryCardSmsTemplateWithOptionsAsync(QueryCardSmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryCardSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryCardSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a card message template and returns review information from mobile phone manufacturers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>The card message service is currently in an internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>You can also log on to the console and go to the <a href="https://dysms.console.aliyun.com/domestic/card">China Card Messages</a> page to view the review status of card message templates on the Template Management tab.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this API appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateResponse
        /// </returns>
        public QueryCardSmsTemplateResponse QueryCardSmsTemplate(QueryCardSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryCardSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a card message template and returns review information from mobile phone manufacturers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card message service cannot call this API.</description></item>
        /// <item><description>The card message service is currently in an internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// <item><description>You can also log on to the console and go to the <a href="https://dysms.console.aliyun.com/domestic/card">China Card Messages</a> page to view the review status of card message templates on the Template Management tab.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this API is 300 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this API appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateResponse
        /// </returns>
        public async Task<QueryCardSmsTemplateResponse> QueryCardSmsTemplateAsync(QueryCardSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryCardSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the parsing data of a specified card SMS template. The parsing data includes the number of successful SMS parsing receipts, the number of message exposures, and the number of message clicks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit on this operation is 300 calls per second per user. If the number of calls per second exceeds the limit, throttling is triggered. This may affect your business. Call this operation at a reasonable pace.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateReportResponse
        /// </returns>
        public QueryCardSmsTemplateReportResponse QueryCardSmsTemplateReportWithOptions(QueryCardSmsTemplateReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["EndDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["StartDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCodes))
            {
                query["TemplateCodes"] = request.TemplateCodes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryCardSmsTemplateReport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryCardSmsTemplateReportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the parsing data of a specified card SMS template. The parsing data includes the number of successful SMS parsing receipts, the number of message exposures, and the number of message clicks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit on this operation is 300 calls per second per user. If the number of calls per second exceeds the limit, throttling is triggered. This may affect your business. Call this operation at a reasonable pace.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateReportResponse
        /// </returns>
        public async Task<QueryCardSmsTemplateReportResponse> QueryCardSmsTemplateReportWithOptionsAsync(QueryCardSmsTemplateReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["EndDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["StartDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCodes))
            {
                query["TemplateCodes"] = request.TemplateCodes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryCardSmsTemplateReport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryCardSmsTemplateReportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the parsing data of a specified card SMS template. The parsing data includes the number of successful SMS parsing receipts, the number of message exposures, and the number of message clicks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit on this operation is 300 calls per second per user. If the number of calls per second exceeds the limit, throttling is triggered. This may affect your business. Call this operation at a reasonable pace.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateReportRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateReportResponse
        /// </returns>
        public QueryCardSmsTemplateReportResponse QueryCardSmsTemplateReport(QueryCardSmsTemplateReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryCardSmsTemplateReportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the parsing data of a specified card SMS template. The parsing data includes the number of successful SMS parsing receipts, the number of message exposures, and the number of message clicks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit on this operation is 300 calls per second per user. If the number of calls per second exceeds the limit, throttling is triggered. This may affect your business. Call this operation at a reasonable pace.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryCardSmsTemplateReportRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryCardSmsTemplateReportResponse
        /// </returns>
        public async Task<QueryCardSmsTemplateReportResponse> QueryCardSmsTemplateReportAsync(QueryCardSmsTemplateReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryCardSmsTemplateReportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the name of an approved digital SMS signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Query scope: Only digital SMS signatures applied for under the current Alibaba Cloud account can be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDigitalSignByNameRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDigitalSignByNameResponse
        /// </returns>
        public QueryDigitalSignByNameResponse QueryDigitalSignByNameWithOptions(QueryDigitalSignByNameRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDigitalSignByName",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDigitalSignByNameResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the name of an approved digital SMS signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Query scope: Only digital SMS signatures applied for under the current Alibaba Cloud account can be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDigitalSignByNameRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDigitalSignByNameResponse
        /// </returns>
        public async Task<QueryDigitalSignByNameResponse> QueryDigitalSignByNameWithOptionsAsync(QueryDigitalSignByNameRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDigitalSignByName",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDigitalSignByNameResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the name of an approved digital SMS signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Query scope: Only digital SMS signatures applied for under the current Alibaba Cloud account can be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDigitalSignByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDigitalSignByNameResponse
        /// </returns>
        public QueryDigitalSignByNameResponse QueryDigitalSignByName(QueryDigitalSignByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDigitalSignByNameWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the name of an approved digital SMS signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Query scope: Only digital SMS signatures applied for under the current Alibaba Cloud account can be queried.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDigitalSignByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDigitalSignByNameResponse
        /// </returns>
        public async Task<QueryDigitalSignByNameResponse> QueryDigitalSignByNameAsync(QueryDigitalSignByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDigitalSignByNameWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryExtCodeSignResponse
        /// </returns>
        public QueryExtCodeSignResponse QueryExtCodeSignWithOptions(QueryExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryExtCodeSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryExtCodeSignResponse
        /// </returns>
        public async Task<QueryExtCodeSignResponse> QueryExtCodeSignWithOptionsAsync(QueryExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtCode))
            {
                query["ExtCode"] = request.ExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryExtCodeSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryExtCodeSignResponse
        /// </returns>
        public QueryExtCodeSignResponse QueryExtCodeSign(QueryExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryExtCodeSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryExtCodeSignResponse
        /// </returns>
        public async Task<QueryExtCodeSignResponse> QueryExtCodeSignAsync(QueryExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryExtCodeSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether phone numbers support card SMS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card SMS service cannot call this API operation.</description></item>
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QueryMobilesCardSupportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryMobilesCardSupportResponse
        /// </returns>
        public QueryMobilesCardSupportResponse QueryMobilesCardSupportWithOptions(QueryMobilesCardSupportRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QueryMobilesCardSupportShrinkRequest request = new QueryMobilesCardSupportShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Mobiles))
            {
                request.MobilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Mobiles, "Mobiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EncryptType))
            {
                query["EncryptType"] = request.EncryptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MobilesShrink))
            {
                query["Mobiles"] = request.MobilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryMobilesCardSupport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryMobilesCardSupportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether phone numbers support card SMS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card SMS service cannot call this API operation.</description></item>
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QueryMobilesCardSupportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryMobilesCardSupportResponse
        /// </returns>
        public async Task<QueryMobilesCardSupportResponse> QueryMobilesCardSupportWithOptionsAsync(QueryMobilesCardSupportRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QueryMobilesCardSupportShrinkRequest request = new QueryMobilesCardSupportShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Mobiles))
            {
                request.MobilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Mobiles, "Mobiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EncryptType))
            {
                query["EncryptType"] = request.EncryptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MobilesShrink))
            {
                query["Mobiles"] = request.MobilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryMobilesCardSupport",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryMobilesCardSupportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether phone numbers support card SMS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card SMS service cannot call this API operation.</description></item>
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMobilesCardSupportRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryMobilesCardSupportResponse
        /// </returns>
        public QueryMobilesCardSupportResponse QueryMobilesCardSupport(QueryMobilesCardSupportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryMobilesCardSupportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries whether phone numbers support card SMS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Alibaba Cloud accounts that have not activated the card SMS service cannot call this API operation.</description></item>
        /// <item><description>Card SMS is currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or <a href="https://help.aliyun.com/document_detail/464625.html">contact Alibaba Cloud pre-sales consulting</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryMobilesCardSupportRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryMobilesCardSupportResponse
        /// </returns>
        public async Task<QueryMobilesCardSupportResponse> QueryMobilesCardSupportAsync(QueryMobilesCardSupportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryMobilesCardSupportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>点击明细查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPageSmartShortUrlLogRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPageSmartShortUrlLogResponse
        /// </returns>
        public QueryPageSmartShortUrlLogResponse QueryPageSmartShortUrlLogWithOptions(QueryPageSmartShortUrlLogRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateDateEnd))
            {
                query["CreateDateEnd"] = request.CreateDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateDateStart))
            {
                query["CreateDateStart"] = request.CreateDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrl))
            {
                query["ShortUrl"] = request.ShortUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPageSmartShortUrlLog",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPageSmartShortUrlLogResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>点击明细查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPageSmartShortUrlLogRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPageSmartShortUrlLogResponse
        /// </returns>
        public async Task<QueryPageSmartShortUrlLogResponse> QueryPageSmartShortUrlLogWithOptionsAsync(QueryPageSmartShortUrlLogRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateDateEnd))
            {
                query["CreateDateEnd"] = request.CreateDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateDateStart))
            {
                query["CreateDateStart"] = request.CreateDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrl))
            {
                query["ShortUrl"] = request.ShortUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPageSmartShortUrlLog",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPageSmartShortUrlLogResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>点击明细查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPageSmartShortUrlLogRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPageSmartShortUrlLogResponse
        /// </returns>
        public QueryPageSmartShortUrlLogResponse QueryPageSmartShortUrlLog(QueryPageSmartShortUrlLogRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryPageSmartShortUrlLogWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>点击明细查询</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPageSmartShortUrlLogRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPageSmartShortUrlLogResponse
        /// </returns>
        public async Task<QueryPageSmartShortUrlLogResponse> QueryPageSmartShortUrlLogAsync(QueryPageSmartShortUrlLogRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryPageSmartShortUrlLogWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>Returns basic asset information, including the file type, file size, download URL, and expiration status. The file size is in kB.</description></item>
        /// <item><description>Returns a list of review statuses aggregated by carrier and product type. Review failure information is returned only when the review fails.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails include signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it changes to the expired status. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invocation fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The specific validation error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetDetailResponse
        /// </returns>
        public QueryRCSAssetDetailResponse QueryRCSAssetDetailWithOptions(QueryRCSAssetDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSAssetDetail",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSAssetDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>Returns basic asset information, including the file type, file size, download URL, and expiration status. The file size is in kB.</description></item>
        /// <item><description>Returns a list of review statuses aggregated by carrier and product type. Review failure information is returned only when the review fails.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails include signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it changes to the expired status. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invocation fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The specific validation error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetDetailResponse
        /// </returns>
        public async Task<QueryRCSAssetDetailResponse> QueryRCSAssetDetailWithOptionsAsync(QueryRCSAssetDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSAssetDetail",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSAssetDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>Returns basic asset information, including the file type, file size, download URL, and expiration status. The file size is in kB.</description></item>
        /// <item><description>Returns a list of review statuses aggregated by carrier and product type. Review failure information is returned only when the review fails.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails include signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it changes to the expired status. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invocation fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The specific validation error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetDetailResponse
        /// </returns>
        public QueryRCSAssetDetailResponse QueryRCSAssetDetail(QueryRCSAssetDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRCSAssetDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single 5G message asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded a 5G message asset by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>Returns basic asset information, including the file type, file size, download URL, and expiration status. The file size is in kB.</description></item>
        /// <item><description>Returns a list of review statuses aggregated by carrier and product type. Review failure information is returned only when the review fails.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails include signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>If an asset is not used for more than one month, it changes to the expired status. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invocation fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The specific validation error message is returned in Message.</description></item>
        /// <item><description><b>ASSET_NOT_FOUND</b>: The asset does not exist.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system error occurred.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetDetailResponse
        /// </returns>
        public async Task<QueryRCSAssetDetailResponse> QueryRCSAssetDetailAsync(QueryRCSAssetDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRCSAssetDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of 5G message assets in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded 5G message assets by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>This operation performs a paged query of the asset list by signature with paging. It returns the total number of assets, total size, and the review status of each asset with aggregation by carrier and product type. The file size in the list items is in kB.</description></item>
        /// <item><description>You can filter assets by expiration status. If you do not specify ExpireStatus, all assets are returned.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails contain signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>An asset that has not been used for more than one month becomes expired. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invoke fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The Message field returns the specific validation error message.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system fault occurred.</description></item>
        /// </list>
        /// <h3>Rate limit</h3>
        /// <para>The single-user queries per second (QPS) limit for this operation is 50. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetListResponse
        /// </returns>
        public QueryRCSAssetListResponse QueryRCSAssetListWithOptions(QueryRCSAssetListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireStatus))
            {
                query["ExpireStatus"] = request.ExpireStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSAssetList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSAssetListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of 5G message assets in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded 5G message assets by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>This operation performs a paged query of the asset list by signature with paging. It returns the total number of assets, total size, and the review status of each asset with aggregation by carrier and product type. The file size in the list items is in kB.</description></item>
        /// <item><description>You can filter assets by expiration status. If you do not specify ExpireStatus, all assets are returned.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails contain signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>An asset that has not been used for more than one month becomes expired. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invoke fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The Message field returns the specific validation error message.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system fault occurred.</description></item>
        /// </list>
        /// <h3>Rate limit</h3>
        /// <para>The single-user queries per second (QPS) limit for this operation is 50. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetListResponse
        /// </returns>
        public async Task<QueryRCSAssetListResponse> QueryRCSAssetListWithOptionsAsync(QueryRCSAssetListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssetCode))
            {
                query["AssetCode"] = request.AssetCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireStatus))
            {
                query["ExpireStatus"] = request.ExpireStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSAssetList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSAssetListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of 5G message assets in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded 5G message assets by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>This operation performs a paged query of the asset list by signature with paging. It returns the total number of assets, total size, and the review status of each asset with aggregation by carrier and product type. The file size in the list items is in kB.</description></item>
        /// <item><description>You can filter assets by expiration status. If you do not specify ExpireStatus, all assets are returned.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails contain signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>An asset that has not been used for more than one month becomes expired. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invoke fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The Message field returns the specific validation error message.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system fault occurred.</description></item>
        /// </list>
        /// <h3>Rate limit</h3>
        /// <para>The single-user queries per second (QPS) limit for this operation is 50. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetListRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetListResponse
        /// </returns>
        public QueryRCSAssetListResponse QueryRCSAssetList(QueryRCSAssetListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRCSAssetListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of 5G message assets in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>You have uploaded 5G message assets by calling the <a href="~~CreateRCSAsset~~">CreateRCSAsset</a> operation.</para>
        /// <h3>Operation description</h3>
        /// <list type="bullet">
        /// <item><description>This operation performs a paged query of the asset list by signature with paging. It returns the total number of assets, total size, and the review status of each asset with aggregation by carrier and product type. The file size in the list items is in kB.</description></item>
        /// <item><description>You can filter assets by expiration status. If you do not specify ExpireStatus, all assets are returned.</description></item>
        /// <item><description>The download URLs for asset files and thumbnails contain signatures and expiration times. Use them promptly.</description></item>
        /// </list>
        /// <h3>Asset validity period and limits</h3>
        /// <list type="bullet">
        /// <item><description>An asset that has not been used for more than one month becomes expired. Expired assets do not count toward the asset quantity or storage capacity quota.</description></item>
        /// <item><description>Assets under a single signature are subject to the following limits:<list type="bullet">
        /// <item><description>The total number of assets cannot exceed 100.</description></item>
        /// <item><description>The total size of assets cannot exceed 450 MB.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <h3>Error codes</h3>
        /// <para>If the invoke fails, Success returns false and Code returns the corresponding error code:</para>
        /// <list type="bullet">
        /// <item><description><b>ILLEGAL_PARAM</b>: Parameter validation failed. The Message field returns the specific validation error message.</description></item>
        /// <item><description><b>SYSTEM_ERROR</b>: A system fault occurred.</description></item>
        /// </list>
        /// <h3>Rate limit</h3>
        /// <para>The single-user queries per second (QPS) limit for this operation is 50. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSAssetListRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSAssetListResponse
        /// </returns>
        public async Task<QueryRCSAssetListResponse> QueryRCSAssetListAsync(QueryRCSAssetListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRCSAssetListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously queries the 5G message compatibility of terminals in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>The query results are returned synchronously in the API response.</description></item>
        /// <item><description>You can query up to 100 mobile phone numbers at a time. Separate multiple mobile phone numbers with commas (,).</description></item>
        /// <item><description>The response includes four lists of mobile phone numbers: supported, not supported, unknown, and invalid.</description></item>
        /// </list>
        /// <h2>QPS limits</h2>
        /// <para>The queries per second (QPS) limit per user for this API operation is 5. If the limit is exceeded, API calls are throttled. This may affect your business. Call the operation at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableResponse
        /// </returns>
        public QueryRCSMobileCapableResponse QueryRCSMobileCapableWithOptions(QueryRCSMobileCapableRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSMobileCapable",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSMobileCapableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously queries the 5G message compatibility of terminals in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>The query results are returned synchronously in the API response.</description></item>
        /// <item><description>You can query up to 100 mobile phone numbers at a time. Separate multiple mobile phone numbers with commas (,).</description></item>
        /// <item><description>The response includes four lists of mobile phone numbers: supported, not supported, unknown, and invalid.</description></item>
        /// </list>
        /// <h2>QPS limits</h2>
        /// <para>The queries per second (QPS) limit per user for this API operation is 5. If the limit is exceeded, API calls are throttled. This may affect your business. Call the operation at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableResponse
        /// </returns>
        public async Task<QueryRCSMobileCapableResponse> QueryRCSMobileCapableWithOptionsAsync(QueryRCSMobileCapableRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSMobileCapable",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSMobileCapableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously queries the 5G message compatibility of terminals in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>The query results are returned synchronously in the API response.</description></item>
        /// <item><description>You can query up to 100 mobile phone numbers at a time. Separate multiple mobile phone numbers with commas (,).</description></item>
        /// <item><description>The response includes four lists of mobile phone numbers: supported, not supported, unknown, and invalid.</description></item>
        /// </list>
        /// <h2>QPS limits</h2>
        /// <para>The queries per second (QPS) limit per user for this API operation is 5. If the limit is exceeded, API calls are throttled. This may affect your business. Call the operation at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableResponse
        /// </returns>
        public QueryRCSMobileCapableResponse QueryRCSMobileCapable(QueryRCSMobileCapableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRCSMobileCapableWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously queries the 5G message compatibility of terminals in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>The query results are returned synchronously in the API response.</description></item>
        /// <item><description>You can query up to 100 mobile phone numbers at a time. Separate multiple mobile phone numbers with commas (,).</description></item>
        /// <item><description>The response includes four lists of mobile phone numbers: supported, not supported, unknown, and invalid.</description></item>
        /// </list>
        /// <h2>QPS limits</h2>
        /// <para>The queries per second (QPS) limit per user for this API operation is 5. If the limit is exceeded, API calls are throttled. This may affect your business. Call the operation at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableResponse
        /// </returns>
        public async Task<QueryRCSMobileCapableResponse> QueryRCSMobileCapableAsync(QueryRCSMobileCapableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRCSMobileCapableWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the result of the terminal 5G compatibility check task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call the QueryRCSMobileCapableTaskResult operation to query the execution result of an asynchronous task.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you create a task by calling the CreateRCSMobileCapableTask operation, use this operation to poll the result.</description></item>
        /// <item><description>When Finished is set to true, it indicates that the task is completed, and the result is returned as a Base64-encoded TXT file.</description></item>
        /// <item><description>The task takes up to 1 hour to complete.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableTaskResultResponse
        /// </returns>
        public QueryRCSMobileCapableTaskResultResponse QueryRCSMobileCapableTaskResultWithOptions(QueryRCSMobileCapableTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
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
                Action = "QueryRCSMobileCapableTaskResult",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSMobileCapableTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the result of the terminal 5G compatibility check task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call the QueryRCSMobileCapableTaskResult operation to query the execution result of an asynchronous task.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you create a task by calling the CreateRCSMobileCapableTask operation, use this operation to poll the result.</description></item>
        /// <item><description>When Finished is set to true, it indicates that the task is completed, and the result is returned as a Base64-encoded TXT file.</description></item>
        /// <item><description>The task takes up to 1 hour to complete.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableTaskResultResponse
        /// </returns>
        public async Task<QueryRCSMobileCapableTaskResultResponse> QueryRCSMobileCapableTaskResultWithOptionsAsync(QueryRCSMobileCapableTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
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
                Action = "QueryRCSMobileCapableTaskResult",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSMobileCapableTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the result of the terminal 5G compatibility check task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call the QueryRCSMobileCapableTaskResult operation to query the execution result of an asynchronous task.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you create a task by calling the CreateRCSMobileCapableTask operation, use this operation to poll the result.</description></item>
        /// <item><description>When Finished is set to true, it indicates that the task is completed, and the result is returned as a Base64-encoded TXT file.</description></item>
        /// <item><description>The task takes up to 1 hour to complete.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableTaskResultResponse
        /// </returns>
        public QueryRCSMobileCapableTaskResultResponse QueryRCSMobileCapableTaskResult(QueryRCSMobileCapableTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRCSMobileCapableTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the result of the terminal 5G compatibility check task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call the QueryRCSMobileCapableTaskResult operation to query the execution result of an asynchronous task.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>After you create a task by calling the CreateRCSMobileCapableTask operation, use this operation to poll the result.</description></item>
        /// <item><description>When Finished is set to true, it indicates that the task is completed, and the result is returned as a Base64-encoded TXT file.</description></item>
        /// <item><description>The task takes up to 1 hour to complete.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 50 calls per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSMobileCapableTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSMobileCapableTaskResultResponse
        /// </returns>
        public async Task<QueryRCSMobileCapableTaskResultResponse> QueryRCSMobileCapableTaskResultAsync(QueryRCSMobileCapableTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRCSMobileCapableTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>A 5G message template has been created by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</para>
        /// <h3>Description</h3>
        /// <para>You can query the complete information of a template by template code, including the template content, variable rules, floating menu, review status, and validity status.</para>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSTemplateResponse
        /// </returns>
        public QueryRCSTemplateResponse QueryRCSTemplateWithOptions(QueryRCSTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>A 5G message template has been created by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</para>
        /// <h3>Description</h3>
        /// <para>You can query the complete information of a template by template code, including the template content, variable rules, floating menu, review status, and validity status.</para>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSTemplateResponse
        /// </returns>
        public async Task<QueryRCSTemplateResponse> QueryRCSTemplateWithOptionsAsync(QueryRCSTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRCSTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRCSTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>A 5G message template has been created by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</para>
        /// <h3>Description</h3>
        /// <para>You can query the complete information of a template by template code, including the template content, variable rules, floating menu, review status, and validity status.</para>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSTemplateResponse
        /// </returns>
        public QueryRCSTemplateResponse QueryRCSTemplate(QueryRCSTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRCSTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message template.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <para>A 5G message template has been created by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation.</para>
        /// <h3>Description</h3>
        /// <para>You can query the complete information of a template by template code, including the template content, variable rules, floating menu, review status, and validity status.</para>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation as needed.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRCSTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRCSTemplateResponse
        /// </returns>
        public async Task<QueryRCSTemplateResponse> QueryRCSTemplateAsync(QueryRCSTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRCSTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message fixed menu for a specified version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation, and created a fixed menu by calling the <a href="~~AddRcsSignMenu~~">AddRcsSignMenu</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>You can only query the most recently submitted version, as well as versions that are partially or fully effective.</para>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit for a single user calling this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRcsSignMenuByVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRcsSignMenuByVersionResponse
        /// </returns>
        public QueryRcsSignMenuByVersionResponse QueryRcsSignMenuByVersionWithOptions(QueryRcsSignMenuByVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RcsMenuVersion))
            {
                query["RcsMenuVersion"] = request.RcsMenuVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRcsSignMenuByVersion",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRcsSignMenuByVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message fixed menu for a specified version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation, and created a fixed menu by calling the <a href="~~AddRcsSignMenu~~">AddRcsSignMenu</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>You can only query the most recently submitted version, as well as versions that are partially or fully effective.</para>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit for a single user calling this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRcsSignMenuByVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryRcsSignMenuByVersionResponse
        /// </returns>
        public async Task<QueryRcsSignMenuByVersionResponse> QueryRcsSignMenuByVersionWithOptionsAsync(QueryRcsSignMenuByVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RcsMenuVersion))
            {
                query["RcsMenuVersion"] = request.RcsMenuVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryRcsSignMenuByVersion",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryRcsSignMenuByVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message fixed menu for a specified version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation, and created a fixed menu by calling the <a href="~~AddRcsSignMenu~~">AddRcsSignMenu</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>You can only query the most recently submitted version, as well as versions that are partially or fully effective.</para>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit for a single user calling this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRcsSignMenuByVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRcsSignMenuByVersionResponse
        /// </returns>
        public QueryRcsSignMenuByVersionResponse QueryRcsSignMenuByVersion(QueryRcsSignMenuByVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryRcsSignMenuByVersionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a 5G message fixed menu for a specified version.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation, and created a fixed menu by calling the <a href="~~AddRcsSignMenu~~">AddRcsSignMenu</a> operation.</para>
        /// <h2>Usage notes</h2>
        /// <para>You can only query the most recently submitted version, as well as versions that are partially or fully effective.</para>
        /// <h2>QPS limit</h2>
        /// <para>The queries per second (QPS) limit for a single user calling this operation is 50. If the limit is exceeded, API calls are throttled, which may affect your services. Make API calls at a reasonable rate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryRcsSignMenuByVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryRcsSignMenuByVersionResponse
        /// </returns>
        public async Task<QueryRcsSignMenuByVersionResponse> QueryRcsSignMenuByVersionAsync(QueryRcsSignMenuByVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryRcsSignMenuByVersionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS sending records and sending status of a single phone number.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of SMS messages sent to a specific phone number on a specified date. You can also specify the sending serial number (BizId) to query a specific sending record for the phone number.</description></item>
        /// <item><description>This operation only supports querying the sending details of a single phone number. To view the sending details of SMS messages in batches, call the <a href="https://help.aliyun.com/document_detail/419276.html">QuerySendStatistics</a> operation to query the statistical details of SMS sending, or log on to the <a href="https://dysms.console.aliyun.com/record">Sending Record Query</a> page in the console.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 5,000 requests per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendDetailsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySendDetailsResponse
        /// </returns>
        public QuerySendDetailsResponse QuerySendDetailsWithOptions(QuerySendDetailsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizId))
            {
                query["BizId"] = request.BizId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SendDate))
            {
                query["SendDate"] = request.SendDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySendDetails",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySendDetailsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS sending records and sending status of a single phone number.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of SMS messages sent to a specific phone number on a specified date. You can also specify the sending serial number (BizId) to query a specific sending record for the phone number.</description></item>
        /// <item><description>This operation only supports querying the sending details of a single phone number. To view the sending details of SMS messages in batches, call the <a href="https://help.aliyun.com/document_detail/419276.html">QuerySendStatistics</a> operation to query the statistical details of SMS sending, or log on to the <a href="https://dysms.console.aliyun.com/record">Sending Record Query</a> page in the console.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 5,000 requests per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendDetailsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySendDetailsResponse
        /// </returns>
        public async Task<QuerySendDetailsResponse> QuerySendDetailsWithOptionsAsync(QuerySendDetailsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizId))
            {
                query["BizId"] = request.BizId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                query["PhoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SendDate))
            {
                query["SendDate"] = request.SendDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySendDetails",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySendDetailsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS sending records and sending status of a single phone number.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of SMS messages sent to a specific phone number on a specified date. You can also specify the sending serial number (BizId) to query a specific sending record for the phone number.</description></item>
        /// <item><description>This operation only supports querying the sending details of a single phone number. To view the sending details of SMS messages in batches, call the <a href="https://help.aliyun.com/document_detail/419276.html">QuerySendStatistics</a> operation to query the statistical details of SMS sending, or log on to the <a href="https://dysms.console.aliyun.com/record">Sending Record Query</a> page in the console.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 5,000 requests per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySendDetailsResponse
        /// </returns>
        public QuerySendDetailsResponse QuerySendDetails(QuerySendDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySendDetailsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the SMS sending records and sending status of a single phone number.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of SMS messages sent to a specific phone number on a specified date. You can also specify the sending serial number (BizId) to query a specific sending record for the phone number.</description></item>
        /// <item><description>This operation only supports querying the sending details of a single phone number. To view the sending details of SMS messages in batches, call the <a href="https://help.aliyun.com/document_detail/419276.html">QuerySendStatistics</a> operation to query the statistical details of SMS sending, or log on to the <a href="https://dysms.console.aliyun.com/record">Sending Record Query</a> page in the console.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for a single user is 5,000 requests per second. If the limit is exceeded, API calls are throttled. Use the API properly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySendDetailsResponse
        /// </returns>
        public async Task<QuerySendDetailsResponse> QuerySendDetailsAsync(QuerySendDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySendDetailsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of SMS sending statistics, including the sending time, the number of successfully sent messages, and the number of received receipts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>If the selected time range is long, you can view the records by page. Specify the number of SMS details to display on each page and the page number to view the sending records by page.</description></item>
        /// <item><description>You can log on to the <a href="https://dysms.console.aliyun.com/dysms.htm#/overview">Short Message Service console</a> and choose <b>Business Statistics</b> &gt; <b>Sending Records</b> to query the sending details.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySendStatisticsResponse
        /// </returns>
        public QuerySendStatisticsResponse QuerySendStatisticsWithOptions(QuerySendStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["EndDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsGlobe))
            {
                query["IsGlobe"] = request.IsGlobe;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkuCode))
            {
                query["SkuCode"] = request.SkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["StartDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySendStatistics",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySendStatisticsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of SMS sending statistics, including the sending time, the number of successfully sent messages, and the number of received receipts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>If the selected time range is long, you can view the records by page. Specify the number of SMS details to display on each page and the page number to view the sending records by page.</description></item>
        /// <item><description>You can log on to the <a href="https://dysms.console.aliyun.com/dysms.htm#/overview">Short Message Service console</a> and choose <b>Business Statistics</b> &gt; <b>Sending Records</b> to query the sending details.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySendStatisticsResponse
        /// </returns>
        public async Task<QuerySendStatisticsResponse> QuerySendStatisticsWithOptionsAsync(QuerySendStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["EndDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsGlobe))
            {
                query["IsGlobe"] = request.IsGlobe;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkuCode))
            {
                query["SkuCode"] = request.SkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["StartDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySendStatistics",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySendStatisticsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of SMS sending statistics, including the sending time, the number of successfully sent messages, and the number of received receipts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>If the selected time range is long, you can view the records by page. Specify the number of SMS details to display on each page and the page number to view the sending records by page.</description></item>
        /// <item><description>You can log on to the <a href="https://dysms.console.aliyun.com/dysms.htm#/overview">Short Message Service console</a> and choose <b>Business Statistics</b> &gt; <b>Sending Records</b> to query the sending details.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySendStatisticsResponse
        /// </returns>
        public QuerySendStatisticsResponse QuerySendStatistics(QuerySendStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySendStatisticsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of SMS sending statistics, including the sending time, the number of successfully sent messages, and the number of received receipts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>If the selected time range is long, you can view the records by page. Specify the number of SMS details to display on each page and the page number to view the sending records by page.</description></item>
        /// <item><description>You can log on to the <a href="https://dysms.console.aliyun.com/dysms.htm#/overview">Short Message Service console</a> and choose <b>Business Statistics</b> &gt; <b>Sending Records</b> to query the sending details.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySendStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySendStatisticsResponse
        /// </returns>
        public async Task<QuerySendStatisticsResponse> QuerySendStatisticsAsync(QuerySendStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySendStatisticsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a short URL to determine whether the short URL is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 20 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryShortUrlResponse
        /// </returns>
        public QueryShortUrlResponse QueryShortUrlWithOptions(QueryShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrl))
            {
                body["ShortUrl"] = request.ShortUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryShortUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a short URL to determine whether the short URL is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 20 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryShortUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryShortUrlResponse
        /// </returns>
        public async Task<QueryShortUrlResponse> QueryShortUrlWithOptionsAsync(QueryShortUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShortUrl))
            {
                body["ShortUrl"] = request.ShortUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryShortUrl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryShortUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a short URL to determine whether the short URL is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 20 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryShortUrlResponse
        /// </returns>
        public QueryShortUrlResponse QueryShortUrl(QueryShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryShortUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a short URL to determine whether the short URL is available.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not support this operation.</para>
        /// </remarks>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 20 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryShortUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryShortUrlResponse
        /// </returns>
        public async Task<QueryShortUrlResponse> QueryShortUrlAsync(QueryShortUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryShortUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single SMS qualification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of a single qualification, including enterprise information, legal representative information, and administrator information.</description></item>
        /// <item><description>To query all qualifications under your current account or to query review details, call <a href="~~QuerySmsQualificationRecord~~">Query qualification list</a>.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the volume of qualification review tickets is growing rapidly, and the review time may be extended. Please be patient. The review is expected to be completed within 2 business days (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays). In special cases, the review time may be further extended. Please be patient.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySingleSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySingleSmsQualificationResponse
        /// </returns>
        public QuerySingleSmsQualificationResponse QuerySingleSmsQualificationWithOptions(QuerySingleSmsQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySingleSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySingleSmsQualificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single SMS qualification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of a single qualification, including enterprise information, legal representative information, and administrator information.</description></item>
        /// <item><description>To query all qualifications under your current account or to query review details, call <a href="~~QuerySmsQualificationRecord~~">Query qualification list</a>.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the volume of qualification review tickets is growing rapidly, and the review time may be extended. Please be patient. The review is expected to be completed within 2 business days (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays). In special cases, the review time may be further extended. Please be patient.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySingleSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySingleSmsQualificationResponse
        /// </returns>
        public async Task<QuerySingleSmsQualificationResponse> QuerySingleSmsQualificationWithOptionsAsync(QuerySingleSmsQualificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySingleSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySingleSmsQualificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single SMS qualification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of a single qualification, including enterprise information, legal representative information, and administrator information.</description></item>
        /// <item><description>To query all qualifications under your current account or to query review details, call <a href="~~QuerySmsQualificationRecord~~">Query qualification list</a>.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the volume of qualification review tickets is growing rapidly, and the review time may be extended. Please be patient. The review is expected to be completed within 2 business days (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays). In special cases, the review time may be further extended. Please be patient.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySingleSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySingleSmsQualificationResponse
        /// </returns>
        public QuerySingleSmsQualificationResponse QuerySingleSmsQualification(QuerySingleSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySingleSmsQualificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single SMS qualification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of a single qualification, including enterprise information, legal representative information, and administrator information.</description></item>
        /// <item><description>To query all qualifications under your current account or to query review details, call <a href="~~QuerySmsQualificationRecord~~">Query qualification list</a>.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the volume of qualification review tickets is growing rapidly, and the review time may be extended. Please be patient. The review is expected to be completed within 2 business days (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays). In special cases, the review time may be further extended. Please be patient.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySingleSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySingleSmsQualificationResponse
        /// </returns>
        public async Task<QuerySingleSmsQualificationResponse> QuerySingleSmsQualificationAsync(QuerySingleSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySingleSmsQualificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of ICP filings.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of ICP filings based on a list of ICP filing IDs. For example, you can obtain ICP filing IDs by calling signature query operations such as QuerySmsSignList or GetSmsSign, and then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsAppIcpRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAppIcpRecordResponse
        /// </returns>
        public QuerySmsAppIcpRecordResponse QuerySmsAppIcpRecordWithOptions(QuerySmsAppIcpRecordRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsAppIcpRecordShrinkRequest request = new QuerySmsAppIcpRecordShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AppIcpRecordIdList))
            {
                request.AppIcpRecordIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AppIcpRecordIdList, "AppIcpRecordIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordIdListShrink))
            {
                query["AppIcpRecordIdList"] = request.AppIcpRecordIdListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsAppIcpRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsAppIcpRecordResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of ICP filings.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of ICP filings based on a list of ICP filing IDs. For example, you can obtain ICP filing IDs by calling signature query operations such as QuerySmsSignList or GetSmsSign, and then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsAppIcpRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAppIcpRecordResponse
        /// </returns>
        public async Task<QuerySmsAppIcpRecordResponse> QuerySmsAppIcpRecordWithOptionsAsync(QuerySmsAppIcpRecordRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsAppIcpRecordShrinkRequest request = new QuerySmsAppIcpRecordShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AppIcpRecordIdList))
            {
                request.AppIcpRecordIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AppIcpRecordIdList, "AppIcpRecordIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordIdListShrink))
            {
                query["AppIcpRecordIdList"] = request.AppIcpRecordIdListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsAppIcpRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsAppIcpRecordResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of ICP filings.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of ICP filings based on a list of ICP filing IDs. For example, you can obtain ICP filing IDs by calling signature query operations such as QuerySmsSignList or GetSmsSign, and then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsAppIcpRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAppIcpRecordResponse
        /// </returns>
        public QuerySmsAppIcpRecordResponse QuerySmsAppIcpRecord(QuerySmsAppIcpRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsAppIcpRecordWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of ICP filings.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of ICP filings based on a list of ICP filing IDs. For example, you can obtain ICP filing IDs by calling signature query operations such as QuerySmsSignList or GetSmsSign, and then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsAppIcpRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAppIcpRecordResponse
        /// </returns>
        public async Task<QuerySmsAppIcpRecordResponse> QuerySmsAppIcpRecordAsync(QuerySmsAppIcpRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsAppIcpRecordWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries created authorization letters to view the review status and authorized signature scope.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full query or conditional query:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all authorization letters under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Supports querying by authorization letter ID, signature name, and authorization letter review status. Specify the parameters that you want to use for filtering.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Review time: Due to the real-name registration requirements for SMS signatures, the volume of qualification verification tickets is increasing rapidly, which may extend the review time. The review is expected to be completed within two business days. SMS signatures and templates are expected to be reviewed within 2 hours after submission. If government or enterprise entities are involved, the review is generally completed within two business days. In case of upgraded verification, a large number of review tasks, or non-working hours, the review time may be extended (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsAuthorizationLetterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAuthorizationLetterResponse
        /// </returns>
        public QuerySmsAuthorizationLetterResponse QuerySmsAuthorizationLetterWithOptions(QuerySmsAuthorizationLetterRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsAuthorizationLetterShrinkRequest request = new QuerySmsAuthorizationLetterShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AuthorizationLetterIdList))
            {
                request.AuthorizationLetterIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AuthorizationLetterIdList, "AuthorizationLetterIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterIdListShrink))
            {
                query["AuthorizationLetterIdList"] = request.AuthorizationLetterIdListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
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
                Action = "QuerySmsAuthorizationLetter",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsAuthorizationLetterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries created authorization letters to view the review status and authorized signature scope.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full query or conditional query:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all authorization letters under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Supports querying by authorization letter ID, signature name, and authorization letter review status. Specify the parameters that you want to use for filtering.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Review time: Due to the real-name registration requirements for SMS signatures, the volume of qualification verification tickets is increasing rapidly, which may extend the review time. The review is expected to be completed within two business days. SMS signatures and templates are expected to be reviewed within 2 hours after submission. If government or enterprise entities are involved, the review is generally completed within two business days. In case of upgraded verification, a large number of review tasks, or non-working hours, the review time may be extended (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsAuthorizationLetterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAuthorizationLetterResponse
        /// </returns>
        public async Task<QuerySmsAuthorizationLetterResponse> QuerySmsAuthorizationLetterWithOptionsAsync(QuerySmsAuthorizationLetterRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsAuthorizationLetterShrinkRequest request = new QuerySmsAuthorizationLetterShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AuthorizationLetterIdList))
            {
                request.AuthorizationLetterIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AuthorizationLetterIdList, "AuthorizationLetterIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterIdListShrink))
            {
                query["AuthorizationLetterIdList"] = request.AuthorizationLetterIdListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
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
                Action = "QuerySmsAuthorizationLetter",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsAuthorizationLetterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries created authorization letters to view the review status and authorized signature scope.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full query or conditional query:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all authorization letters under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Supports querying by authorization letter ID, signature name, and authorization letter review status. Specify the parameters that you want to use for filtering.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Review time: Due to the real-name registration requirements for SMS signatures, the volume of qualification verification tickets is increasing rapidly, which may extend the review time. The review is expected to be completed within two business days. SMS signatures and templates are expected to be reviewed within 2 hours after submission. If government or enterprise entities are involved, the review is generally completed within two business days. In case of upgraded verification, a large number of review tasks, or non-working hours, the review time may be extended (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsAuthorizationLetterRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAuthorizationLetterResponse
        /// </returns>
        public QuerySmsAuthorizationLetterResponse QuerySmsAuthorizationLetter(QuerySmsAuthorizationLetterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsAuthorizationLetterWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries created authorization letters to view the review status and authorized signature scope.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full query or conditional query:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all authorization letters under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Supports querying by authorization letter ID, signature name, and authorization letter review status. Specify the parameters that you want to use for filtering.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Review time: Due to the real-name registration requirements for SMS signatures, the volume of qualification verification tickets is increasing rapidly, which may extend the review time. The review is expected to be completed within two business days. SMS signatures and templates are expected to be reviewed within 2 hours after submission. If government or enterprise entities are involved, the review is generally completed within two business days. In case of upgraded verification, a large number of review tasks, or non-working hours, the review time may be extended (review working hours: Monday to Sunday, 09:00 to 19:00, postponed on statutory holidays).</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsAuthorizationLetterRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsAuthorizationLetterResponse
        /// </returns>
        public async Task<QuerySmsAuthorizationLetterResponse> QuerySmsAuthorizationLetterAsync(QuerySmsAuthorizationLetterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsAuthorizationLetterWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMS qualifications and their qualification verification details, and supports conditional filtered queries.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full or conditional queries:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all SMS qualifications under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Queries SMS qualifications based on the qualification name, enterprise name, legal representative name, review status, review ticket ID, or qualification purpose. Specify the parameters you want to filter by.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>This operation is used to query qualifications and their review information. To query the specific information of a single qualification, such as enterprise information, legal representative information, and administrator information, call the <a href="~~QuerySingleSmsQualification~~">Query the details of a single SMS qualification</a> operation.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the number of qualification verification tickets is growing rapidly, and the qualification verification time may be extended. Please wait patiently. The qualification verification is expected to be completed within 2 business days (qualification verification business hours: Monday to Sunday, 09:00 to 19:00, extended on statutory holidays). In special cases, the qualification verification time may be further extended. Please wait patiently.</description></item>
        /// <item><description>If a qualification fails the qualification verification, the qualification verification remark <c>AuditRemark</c> returns the reason for the failure. Refer to <a href="~~2384377#a96cc318b94x1~~">Suggestions for handling qualification verification failures</a>, call the <a href="~~UpdateSmsQualification~~">Update an SMS qualification</a> operation, or modify the qualification information on the <a href="https://dysms.console.aliyun.com/domestic/text/qualification">Qualification Management</a> page in the console, and then resubmit the qualification for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsQualificationRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsQualificationRecordResponse
        /// </returns>
        public QuerySmsQualificationRecordResponse QuerySmsQualificationRecordWithOptions(QuerySmsQualificationRecordRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupName))
            {
                query["QualificationGroupName"] = request.QualificationGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseBySelf))
            {
                query["UseBySelf"] = request.UseBySelf;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkOrderId))
            {
                query["WorkOrderId"] = request.WorkOrderId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsQualificationRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsQualificationRecordResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMS qualifications and their qualification verification details, and supports conditional filtered queries.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full or conditional queries:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all SMS qualifications under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Queries SMS qualifications based on the qualification name, enterprise name, legal representative name, review status, review ticket ID, or qualification purpose. Specify the parameters you want to filter by.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>This operation is used to query qualifications and their review information. To query the specific information of a single qualification, such as enterprise information, legal representative information, and administrator information, call the <a href="~~QuerySingleSmsQualification~~">Query the details of a single SMS qualification</a> operation.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the number of qualification verification tickets is growing rapidly, and the qualification verification time may be extended. Please wait patiently. The qualification verification is expected to be completed within 2 business days (qualification verification business hours: Monday to Sunday, 09:00 to 19:00, extended on statutory holidays). In special cases, the qualification verification time may be further extended. Please wait patiently.</description></item>
        /// <item><description>If a qualification fails the qualification verification, the qualification verification remark <c>AuditRemark</c> returns the reason for the failure. Refer to <a href="~~2384377#a96cc318b94x1~~">Suggestions for handling qualification verification failures</a>, call the <a href="~~UpdateSmsQualification~~">Update an SMS qualification</a> operation, or modify the qualification information on the <a href="https://dysms.console.aliyun.com/domestic/text/qualification">Qualification Management</a> page in the console, and then resubmit the qualification for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsQualificationRecordRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsQualificationRecordResponse
        /// </returns>
        public async Task<QuerySmsQualificationRecordResponse> QuerySmsQualificationRecordWithOptionsAsync(QuerySmsQualificationRecordRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupName))
            {
                query["QualificationGroupName"] = request.QualificationGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseBySelf))
            {
                query["UseBySelf"] = request.UseBySelf;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkOrderId))
            {
                query["WorkOrderId"] = request.WorkOrderId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsQualificationRecord",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsQualificationRecordResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMS qualifications and their qualification verification details, and supports conditional filtered queries.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full or conditional queries:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all SMS qualifications under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Queries SMS qualifications based on the qualification name, enterprise name, legal representative name, review status, review ticket ID, or qualification purpose. Specify the parameters you want to filter by.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>This operation is used to query qualifications and their review information. To query the specific information of a single qualification, such as enterprise information, legal representative information, and administrator information, call the <a href="~~QuerySingleSmsQualification~~">Query the details of a single SMS qualification</a> operation.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the number of qualification verification tickets is growing rapidly, and the qualification verification time may be extended. Please wait patiently. The qualification verification is expected to be completed within 2 business days (qualification verification business hours: Monday to Sunday, 09:00 to 19:00, extended on statutory holidays). In special cases, the qualification verification time may be further extended. Please wait patiently.</description></item>
        /// <item><description>If a qualification fails the qualification verification, the qualification verification remark <c>AuditRemark</c> returns the reason for the failure. Refer to <a href="~~2384377#a96cc318b94x1~~">Suggestions for handling qualification verification failures</a>, call the <a href="~~UpdateSmsQualification~~">Update an SMS qualification</a> operation, or modify the qualification information on the <a href="https://dysms.console.aliyun.com/domestic/text/qualification">Qualification Management</a> page in the console, and then resubmit the qualification for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsQualificationRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsQualificationRecordResponse
        /// </returns>
        public QuerySmsQualificationRecordResponse QuerySmsQualificationRecord(QuerySmsQualificationRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsQualificationRecordWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of SMS qualifications and their qualification verification details, and supports conditional filtered queries.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Supports full or conditional queries:<list type="bullet">
        /// <item><description><b>Full query</b>: Queries all SMS qualifications under your current account. No parameters are required. This is the default query mode.</description></item>
        /// <item><description><b>Conditional query</b>: Queries SMS qualifications based on the qualification name, enterprise name, legal representative name, review status, review ticket ID, or qualification purpose. Specify the parameters you want to filter by.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>This operation is used to query qualifications and their review information. To query the specific information of a single qualification, such as enterprise information, legal representative information, and administrator information, call the <a href="~~QuerySingleSmsQualification~~">Query the details of a single SMS qualification</a> operation.</description></item>
        /// <item><description>Due to the real-name registration requirements for SMS signatures, the number of qualification verification tickets is growing rapidly, and the qualification verification time may be extended. Please wait patiently. The qualification verification is expected to be completed within 2 business days (qualification verification business hours: Monday to Sunday, 09:00 to 19:00, extended on statutory holidays). In special cases, the qualification verification time may be further extended. Please wait patiently.</description></item>
        /// <item><description>If a qualification fails the qualification verification, the qualification verification remark <c>AuditRemark</c> returns the reason for the failure. Refer to <a href="~~2384377#a96cc318b94x1~~">Suggestions for handling qualification verification failures</a>, call the <a href="~~UpdateSmsQualification~~">Update an SMS qualification</a> operation, or modify the qualification information on the <a href="https://dysms.console.aliyun.com/domestic/text/qualification">Qualification Management</a> page in the console, and then resubmit the qualification for verification.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsQualificationRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsQualificationRecordResponse
        /// </returns>
        public async Task<QuerySmsQualificationRecordResponse> QuerySmsQualificationRecordAsync(QuerySmsQualificationRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsQualificationRecordWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign - Query signature details</a> operation. The response parameters of the new operation return more signature details than the original operation.</description></item>
        /// <item><description>Review time: Generally, Alibaba Cloud completes the review within 2 hours after a signature is submitted. The review working hours are from 09:00 to 19:00 (UTC+8) Monday to Sunday, excluding public holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> operation, or modify the SMS signature on the <a href="https://dysms.console.aliyun.com/domestic/text">Signature Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single signature by signature name. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsSignList</a> operation to query the details of all signatures under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignResponse
        /// </returns>
        public QuerySmsSignResponse QuerySmsSignWithOptions(QuerySmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign - Query signature details</a> operation. The response parameters of the new operation return more signature details than the original operation.</description></item>
        /// <item><description>Review time: Generally, Alibaba Cloud completes the review within 2 hours after a signature is submitted. The review working hours are from 09:00 to 19:00 (UTC+8) Monday to Sunday, excluding public holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> operation, or modify the SMS signature on the <a href="https://dysms.console.aliyun.com/domestic/text">Signature Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single signature by signature name. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsSignList</a> operation to query the details of all signatures under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignResponse
        /// </returns>
        public async Task<QuerySmsSignResponse> QuerySmsSignWithOptionsAsync(QuerySmsSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign - Query signature details</a> operation. The response parameters of the new operation return more signature details than the original operation.</description></item>
        /// <item><description>Review time: Generally, Alibaba Cloud completes the review within 2 hours after a signature is submitted. The review working hours are from 09:00 to 19:00 (UTC+8) Monday to Sunday, excluding public holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> operation, or modify the SMS signature on the <a href="https://dysms.console.aliyun.com/domestic/text">Signature Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single signature by signature name. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsSignList</a> operation to query the details of all signatures under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignResponse
        /// </returns>
        public QuerySmsSignResponse QuerySmsSign(QuerySmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the review status of a signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of signature-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807429.html">GetSmsSign - Query signature details</a> operation. The response parameters of the new operation return more signature details than the original operation.</description></item>
        /// <item><description>Review time: Generally, Alibaba Cloud completes the review within 2 hours after a signature is submitted. The review working hours are from 09:00 to 19:00 (UTC+8) Monday to Sunday, excluding public holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a signature fails the review, the reason for the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> operation, or modify the SMS signature on the <a href="https://dysms.console.aliyun.com/domestic/text">Signature Management</a> page.</description></item>
        /// <item><description>This operation queries the review details of a single signature by signature name. You can call the <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsSignList</a> operation to query the details of all signatures under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignResponse
        /// </returns>
        public async Task<QuerySmsSignResponse> QuerySmsSignAsync(QuerySmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all signatures under your account, allowing you to view signature details, including the signature approval status, signature type, and signature name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the signature details that were <b>initially created</b> or <b>most recently approved</b> under your current account. To query additional information such as common scenarios content or file materials uploaded during the application, invoke the <a href="~~GetSmsSign~~">GetSmsSign</a> operation to query the approval details of a single signature by signature name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignListResponse
        /// </returns>
        public QuerySmsSignListResponse QuerySmsSignListWithOptions(QuerySmsSignListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsSignList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsSignListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all signatures under your account, allowing you to view signature details, including the signature approval status, signature type, and signature name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the signature details that were <b>initially created</b> or <b>most recently approved</b> under your current account. To query additional information such as common scenarios content or file materials uploaded during the application, invoke the <a href="~~GetSmsSign~~">GetSmsSign</a> operation to query the approval details of a single signature by signature name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignListResponse
        /// </returns>
        public async Task<QuerySmsSignListResponse> QuerySmsSignListWithOptionsAsync(QuerySmsSignListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsSignList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsSignListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all signatures under your account, allowing you to view signature details, including the signature approval status, signature type, and signature name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the signature details that were <b>initially created</b> or <b>most recently approved</b> under your current account. To query additional information such as common scenarios content or file materials uploaded during the application, invoke the <a href="~~GetSmsSign~~">GetSmsSign</a> operation to query the approval details of a single signature by signature name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignListRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignListResponse
        /// </returns>
        public QuerySmsSignListResponse QuerySmsSignList(QuerySmsSignListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsSignListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all signatures under your account, allowing you to view signature details, including the signature approval status, signature type, and signature name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the signature details that were <b>initially created</b> or <b>most recently approved</b> under your current account. To query additional information such as common scenarios content or file materials uploaded during the application, invoke the <a href="~~GetSmsSign~~">GetSmsSign</a> operation to query the approval details of a single signature by signature name.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsSignListRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsSignListResponse
        /// </returns>
        public async Task<QuerySmsSignListResponse> QuerySmsSignListAsync(QuerySmsSignListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsSignListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of template-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate - Query template review details</a> API operation. The new API operation returns more template details in the response parameters than the original API operation.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after a template is submitted. The review working hours are from 09:00 to 19:00 from Monday to Sunday, and the time is extended for statutory holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a template fails the review, the cause of the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> API operation, or modify the SMS template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>The QuerySmsTemplate API operation queries the review details of a single template by template code. The <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> API operation queries the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.")]
        // Deprecated
        public QuerySmsTemplateResponse QuerySmsTemplateWithOptions(QuerySmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of template-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate - Query template review details</a> API operation. The new API operation returns more template details in the response parameters than the original API operation.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after a template is submitted. The review working hours are from 09:00 to 19:00 from Monday to Sunday, and the time is extended for statutory holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a template fails the review, the cause of the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> API operation, or modify the SMS template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>The QuerySmsTemplate API operation queries the review details of a single template by template code. The <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> API operation queries the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.")]
        // Deprecated
        public async Task<QuerySmsTemplateResponse> QuerySmsTemplateWithOptionsAsync(QuerySmsTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of template-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate - Query template review details</a> API operation. The new API operation returns more template details in the response parameters than the original API operation.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after a template is submitted. The review working hours are from 09:00 to 19:00 from Monday to Sunday, and the time is extended for statutory holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a template fails the review, the cause of the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> API operation, or modify the SMS template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>The QuerySmsTemplate API operation queries the review details of a single template by template code. The <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> API operation queries the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.")]
        // Deprecated
        public QuerySmsTemplateResponse QuerySmsTemplate(QuerySmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This API operation is offline.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>In accordance with the regulations of the Ministry of Industry and Information Technology (MIIT) and the <a href="https://help.aliyun.com/document_detail/2806975.html">relevant requirements</a> of carriers, Alibaba Cloud has upgraded the features of template-related API operations. Use the new <a href="https://help.aliyun.com/document_detail/2807433.html">GetSmsTemplate - Query template review details</a> API operation. The new API operation returns more template details in the response parameters than the original API operation.</description></item>
        /// <item><description>Review time: In most cases, Alibaba Cloud completes the review within 2 hours after a template is submitted. The review working hours are from 09:00 to 19:00 from Monday to Sunday, and the time is extended for statutory holidays. Submit your application before 18:00.</description></item>
        /// <item><description>If a template fails the review, the cause of the failure is returned. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, call the <a href="https://help.aliyun.com/document_detail/419287.html">ModifySmsTemplate</a> API operation, or modify the SMS template on the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page.</description></item>
        /// <item><description>The QuerySmsTemplate API operation queries the review details of a single template by template code. The <a href="https://help.aliyun.com/document_detail/419288.html">QuerySmsTemplateList</a> API operation queries the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateResponse
        /// </returns>
        [Obsolete("OpenAPI QuerySmsTemplate is deprecated, please use Dysmsapi::2017-05-25::GetSmsTemplate instead.")]
        // Deprecated
        public async Task<QuerySmsTemplateResponse> QuerySmsTemplateAsync(QuerySmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all templates under your account to facilitate viewing template details, including the review status, templatetype, and template content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of all templates under your current account. If you need to query more information such as the template variable content and the file materials uploaded during the application, you can call the <a href="~~GetSmsTemplate~~">GetSmsTemplate</a> operation to query the review details of a single template by template code.</description></item>
        /// <item><description>You can also log on to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page in the Short Message Service console to view the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateListResponse
        /// </returns>
        public QuerySmsTemplateListResponse QuerySmsTemplateListWithOptions(QuerySmsTemplateListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkuCode))
            {
                query["SkuCode"] = request.SkuCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTemplateList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTemplateListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all templates under your account to facilitate viewing template details, including the review status, templatetype, and template content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of all templates under your current account. If you need to query more information such as the template variable content and the file materials uploaded during the application, you can call the <a href="~~GetSmsTemplate~~">GetSmsTemplate</a> operation to query the review details of a single template by template code.</description></item>
        /// <item><description>You can also log on to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page in the Short Message Service console to view the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateListResponse
        /// </returns>
        public async Task<QuerySmsTemplateListResponse> QuerySmsTemplateListWithOptionsAsync(QuerySmsTemplateListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["PageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SkuCode))
            {
                query["SkuCode"] = request.SkuCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTemplateList",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTemplateListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all templates under your account to facilitate viewing template details, including the review status, templatetype, and template content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of all templates under your current account. If you need to query more information such as the template variable content and the file materials uploaded during the application, you can call the <a href="~~GetSmsTemplate~~">GetSmsTemplate</a> operation to query the review details of a single template by template code.</description></item>
        /// <item><description>You can also log on to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page in the Short Message Service console to view the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateListRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateListResponse
        /// </returns>
        public QuerySmsTemplateListResponse QuerySmsTemplateList(QuerySmsTemplateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsTemplateListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries all templates under your account to facilitate viewing template details, including the review status, templatetype, and template content.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>This operation queries the details of all templates under your current account. If you need to query more information such as the template variable content and the file materials uploaded during the application, you can call the <a href="~~GetSmsTemplate~~">GetSmsTemplate</a> operation to query the review details of a single template by template code.</description></item>
        /// <item><description>You can also log on to the <a href="https://dysms.console.aliyun.com/domestic/text/template">Template Management</a> page in the Short Message Service console to view the details of all templates under your current account.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTemplateListRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTemplateListResponse
        /// </returns>
        public async Task<QuerySmsTemplateListResponse> QuerySmsTemplateListAsync(QuerySmsTemplateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsTemplateListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of trademark entities.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pass in a list of trademark IDs to retrieve trademark details.
        /// If you call a signature query operation (QuerySmsSignList/GetSmsSign), the response returns trademark IDs. You can then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsTrademarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTrademarkResponse
        /// </returns>
        public QuerySmsTrademarkResponse QuerySmsTrademarkWithOptions(QuerySmsTrademarkRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsTrademarkShrinkRequest request = new QuerySmsTrademarkShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TrademarkIdList))
            {
                request.TrademarkIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TrademarkIdList, "TrademarkIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkIdListShrink))
            {
                query["TrademarkIdList"] = request.TrademarkIdListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTrademark",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTrademarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of trademark entities.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pass in a list of trademark IDs to retrieve trademark details.
        /// If you call a signature query operation (QuerySmsSignList/GetSmsSign), the response returns trademark IDs. You can then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// QuerySmsTrademarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTrademarkResponse
        /// </returns>
        public async Task<QuerySmsTrademarkResponse> QuerySmsTrademarkWithOptionsAsync(QuerySmsTrademarkRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QuerySmsTrademarkShrinkRequest request = new QuerySmsTrademarkShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TrademarkIdList))
            {
                request.TrademarkIdListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TrademarkIdList, "TrademarkIdList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkIdListShrink))
            {
                query["TrademarkIdList"] = request.TrademarkIdListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QuerySmsTrademark",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QuerySmsTrademarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of trademark entities.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pass in a list of trademark IDs to retrieve trademark details.
        /// If you call a signature query operation (QuerySmsSignList/GetSmsSign), the response returns trademark IDs. You can then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTrademarkRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTrademarkResponse
        /// </returns>
        public QuerySmsTrademarkResponse QuerySmsTrademark(QuerySmsTrademarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QuerySmsTrademarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of trademark entities.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pass in a list of trademark IDs to retrieve trademark details.
        /// If you call a signature query operation (QuerySmsSignList/GetSmsSign), the response returns trademark IDs. You can then use this operation to query the details.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QuerySmsTrademarkRequest
        /// </param>
        /// 
        /// <returns>
        /// QuerySmsTrademarkResponse
        /// </returns>
        public async Task<QuerySmsTrademarkResponse> QuerySmsTrademarkAsync(QuerySmsTrademarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QuerySmsTrademarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains an SMS verification code for verifying the administrator phone number when applying for SMS qualifications.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>After receiving the phone verification code, pass it to the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualifications</a> or <a href="~~UpdateSmsQualification~~">Update SMS qualifications</a> operation.</description></item>
        /// <item><description>You can call the <a href="~~ValidPhoneCode~~">ValidPhoneCode</a> operation to check whether the SMS verification code is correct.</description></item>
        /// <item><description>This operation has <a href="~~44335#section-0wh-xn6-0t7~~">rate limits</a> for obtaining SMS verification codes. Do not call this operation frequently. A maximum of 1 message per minute, 5 messages per hour, and 10 messages per day can be sent to the same phone number.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RequiredPhoneCodeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RequiredPhoneCodeResponse
        /// </returns>
        public RequiredPhoneCodeResponse RequiredPhoneCodeWithOptions(RequiredPhoneCodeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNo))
            {
                query["PhoneNo"] = request.PhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RequiredPhoneCode",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RequiredPhoneCodeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains an SMS verification code for verifying the administrator phone number when applying for SMS qualifications.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>After receiving the phone verification code, pass it to the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualifications</a> or <a href="~~UpdateSmsQualification~~">Update SMS qualifications</a> operation.</description></item>
        /// <item><description>You can call the <a href="~~ValidPhoneCode~~">ValidPhoneCode</a> operation to check whether the SMS verification code is correct.</description></item>
        /// <item><description>This operation has <a href="~~44335#section-0wh-xn6-0t7~~">rate limits</a> for obtaining SMS verification codes. Do not call this operation frequently. A maximum of 1 message per minute, 5 messages per hour, and 10 messages per day can be sent to the same phone number.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RequiredPhoneCodeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RequiredPhoneCodeResponse
        /// </returns>
        public async Task<RequiredPhoneCodeResponse> RequiredPhoneCodeWithOptionsAsync(RequiredPhoneCodeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNo))
            {
                query["PhoneNo"] = request.PhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RequiredPhoneCode",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RequiredPhoneCodeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains an SMS verification code for verifying the administrator phone number when applying for SMS qualifications.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>After receiving the phone verification code, pass it to the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualifications</a> or <a href="~~UpdateSmsQualification~~">Update SMS qualifications</a> operation.</description></item>
        /// <item><description>You can call the <a href="~~ValidPhoneCode~~">ValidPhoneCode</a> operation to check whether the SMS verification code is correct.</description></item>
        /// <item><description>This operation has <a href="~~44335#section-0wh-xn6-0t7~~">rate limits</a> for obtaining SMS verification codes. Do not call this operation frequently. A maximum of 1 message per minute, 5 messages per hour, and 10 messages per day can be sent to the same phone number.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RequiredPhoneCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// RequiredPhoneCodeResponse
        /// </returns>
        public RequiredPhoneCodeResponse RequiredPhoneCode(RequiredPhoneCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RequiredPhoneCodeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains an SMS verification code for verifying the administrator phone number when applying for SMS qualifications.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>After receiving the phone verification code, pass it to the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualifications</a> or <a href="~~UpdateSmsQualification~~">Update SMS qualifications</a> operation.</description></item>
        /// <item><description>You can call the <a href="~~ValidPhoneCode~~">ValidPhoneCode</a> operation to check whether the SMS verification code is correct.</description></item>
        /// <item><description>This operation has <a href="~~44335#section-0wh-xn6-0t7~~">rate limits</a> for obtaining SMS verification codes. Do not call this operation frequently. A maximum of 1 message per minute, 5 messages per hour, and 10 messages per day can be sent to the same phone number.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RequiredPhoneCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// RequiredPhoneCodeResponse
        /// </returns>
        public async Task<RequiredPhoneCodeResponse> RequiredPhoneCodeAsync(RequiredPhoneCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RequiredPhoneCodeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends card messages to multiple recipients in a batch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card messages is a billable operation. You are not charged if the card message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending card messages, add a card message template and ensure it passes the review. This operation verifies whether the phone number supports card messages. If the phone number does not support card messages, you can configure fallback to digital messages or text messages to improve the delivery rate.</description></item>
        /// <item><description>When sending card messages in a batch, each phone number can use a different signature and a different fallback. You can send card messages to up to 100 phone numbers in a single request.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchCardSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendBatchCardSmsResponse
        /// </returns>
        public SendBatchCardSmsResponse SendBatchCardSmsWithOptions(SendBatchCardSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateParamJson))
            {
                query["CardTemplateParamJson"] = request.CardTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateCode))
            {
                query["DigitalTemplateCode"] = request.DigitalTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateParamJson))
            {
                query["DigitalTemplateParamJson"] = request.DigitalTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackType))
            {
                query["FallbackType"] = request.FallbackType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                query["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                query["SignNameJson"] = request.SignNameJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateCode))
            {
                query["SmsTemplateCode"] = request.SmsTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateParamJson))
            {
                query["SmsTemplateParamJson"] = request.SmsTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCodeJson))
            {
                query["SmsUpExtendCodeJson"] = request.SmsUpExtendCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParamJson))
            {
                query["TemplateParamJson"] = request.TemplateParamJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendBatchCardSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendBatchCardSmsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends card messages to multiple recipients in a batch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card messages is a billable operation. You are not charged if the card message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending card messages, add a card message template and ensure it passes the review. This operation verifies whether the phone number supports card messages. If the phone number does not support card messages, you can configure fallback to digital messages or text messages to improve the delivery rate.</description></item>
        /// <item><description>When sending card messages in a batch, each phone number can use a different signature and a different fallback. You can send card messages to up to 100 phone numbers in a single request.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchCardSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendBatchCardSmsResponse
        /// </returns>
        public async Task<SendBatchCardSmsResponse> SendBatchCardSmsWithOptionsAsync(SendBatchCardSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateParamJson))
            {
                query["CardTemplateParamJson"] = request.CardTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateCode))
            {
                query["DigitalTemplateCode"] = request.DigitalTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateParamJson))
            {
                query["DigitalTemplateParamJson"] = request.DigitalTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackType))
            {
                query["FallbackType"] = request.FallbackType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                query["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                query["SignNameJson"] = request.SignNameJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateCode))
            {
                query["SmsTemplateCode"] = request.SmsTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateParamJson))
            {
                query["SmsTemplateParamJson"] = request.SmsTemplateParamJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCodeJson))
            {
                query["SmsUpExtendCodeJson"] = request.SmsUpExtendCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParamJson))
            {
                query["TemplateParamJson"] = request.TemplateParamJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendBatchCardSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendBatchCardSmsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends card messages to multiple recipients in a batch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card messages is a billable operation. You are not charged if the card message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending card messages, add a card message template and ensure it passes the review. This operation verifies whether the phone number supports card messages. If the phone number does not support card messages, you can configure fallback to digital messages or text messages to improve the delivery rate.</description></item>
        /// <item><description>When sending card messages in a batch, each phone number can use a different signature and a different fallback. You can send card messages to up to 100 phone numbers in a single request.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchCardSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendBatchCardSmsResponse
        /// </returns>
        public SendBatchCardSmsResponse SendBatchCardSms(SendBatchCardSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendBatchCardSmsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends card messages to multiple recipients in a batch.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card messages is a billable operation. You are not charged if the card message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending card messages, add a card message template and ensure it passes the review. This operation verifies whether the phone number supports card messages. If the phone number does not support card messages, you can configure fallback to digital messages or text messages to improve the delivery rate.</description></item>
        /// <item><description>When sending card messages in a batch, each phone number can use a different signature and a different fallback. You can send card messages to up to 100 phone numbers in a single request.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchCardSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendBatchCardSmsResponse
        /// </returns>
        public async Task<SendBatchCardSmsResponse> SendBatchCardSmsAsync(SendBatchCardSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendBatchCardSmsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation sends messages to different phone numbers using a single template, with different signatures and template variables for each recipient.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Basic information</h3>
        /// <list type="bullet">
        /// <item><description>You can send messages to a maximum of 100 phone numbers in a single call.</description></item>
        /// <item><description>The global <a href="https://help.aliyun.com/document_detail/419270.html">endpoint</a> is <c>dysmsapi.aliyuncs.com</c>. For a list of region-specific endpoints, see <a href="https://help.aliyun.com/document_detail/419270.html">Endpoints</a>.</description></item>
        /// </list>
        /// <h3>API calls</h3>
        /// <list type="bullet">
        /// <item><description>We recommend calling this operation using an SDK. For more information, see <a href="https://help.aliyun.com/document_detail/2841024.html">Make your first API call</a>.</description></item>
        /// <item><description>To send messages from the console, see <a href="https://help.aliyun.com/document_detail/108266.html">Send group messages</a>.</description></item>
        /// <item><description>To build your own API requests, see <a href="https://help.aliyun.com/document_detail/2593177.html">V3 request body and signature mechanism</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For domestic SMS, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before you retry the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">retry mechanism</a>.</description></item>
        /// <item><description>This operation does not support idempotence for domestic SMS, international SMS, or Multimedia Messaging Service (MMS) messages. You must implement your own idempotence controls to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>This is a billable operation. For domestic SMS, you are charged based on the delivery receipt status from the carrier. You are not charged for messages that are successfully submitted but fail carrier delivery. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing overview</a>.<remarks>
        /// <para>Warning: 
        /// Batch message delivery may be delayed due to system capacity limits. For time-sensitive messages, such as verification codes or alert notifications, use the SendSms operation to send messages individually.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The Queries Per Second (QPS) limit for a single user is 5,000. Calls that exceed this limit are throttled. Plan your usage accordingly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendBatchSmsResponse
        /// </returns>
        public SendBatchSmsResponse SendBatchSmsWithOptions(SendBatchSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                body["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                body["SignNameJson"] = request.SignNameJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCodeJson))
            {
                body["SmsUpExtendCodeJson"] = request.SmsUpExtendCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParamJson))
            {
                body["TemplateParamJson"] = request.TemplateParamJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendBatchSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendBatchSmsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation sends messages to different phone numbers using a single template, with different signatures and template variables for each recipient.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Basic information</h3>
        /// <list type="bullet">
        /// <item><description>You can send messages to a maximum of 100 phone numbers in a single call.</description></item>
        /// <item><description>The global <a href="https://help.aliyun.com/document_detail/419270.html">endpoint</a> is <c>dysmsapi.aliyuncs.com</c>. For a list of region-specific endpoints, see <a href="https://help.aliyun.com/document_detail/419270.html">Endpoints</a>.</description></item>
        /// </list>
        /// <h3>API calls</h3>
        /// <list type="bullet">
        /// <item><description>We recommend calling this operation using an SDK. For more information, see <a href="https://help.aliyun.com/document_detail/2841024.html">Make your first API call</a>.</description></item>
        /// <item><description>To send messages from the console, see <a href="https://help.aliyun.com/document_detail/108266.html">Send group messages</a>.</description></item>
        /// <item><description>To build your own API requests, see <a href="https://help.aliyun.com/document_detail/2593177.html">V3 request body and signature mechanism</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For domestic SMS, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before you retry the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">retry mechanism</a>.</description></item>
        /// <item><description>This operation does not support idempotence for domestic SMS, international SMS, or Multimedia Messaging Service (MMS) messages. You must implement your own idempotence controls to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>This is a billable operation. For domestic SMS, you are charged based on the delivery receipt status from the carrier. You are not charged for messages that are successfully submitted but fail carrier delivery. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing overview</a>.<remarks>
        /// <para>Warning: 
        /// Batch message delivery may be delayed due to system capacity limits. For time-sensitive messages, such as verification codes or alert notifications, use the SendSms operation to send messages individually.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The Queries Per Second (QPS) limit for a single user is 5,000. Calls that exceed this limit are throttled. Plan your usage accordingly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendBatchSmsResponse
        /// </returns>
        public async Task<SendBatchSmsResponse> SendBatchSmsWithOptionsAsync(SendBatchSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberJson))
            {
                body["PhoneNumberJson"] = request.PhoneNumberJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignNameJson))
            {
                body["SignNameJson"] = request.SignNameJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsUpExtendCodeJson))
            {
                body["SmsUpExtendCodeJson"] = request.SmsUpExtendCodeJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParamJson))
            {
                body["TemplateParamJson"] = request.TemplateParamJson;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendBatchSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendBatchSmsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation sends messages to different phone numbers using a single template, with different signatures and template variables for each recipient.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Basic information</h3>
        /// <list type="bullet">
        /// <item><description>You can send messages to a maximum of 100 phone numbers in a single call.</description></item>
        /// <item><description>The global <a href="https://help.aliyun.com/document_detail/419270.html">endpoint</a> is <c>dysmsapi.aliyuncs.com</c>. For a list of region-specific endpoints, see <a href="https://help.aliyun.com/document_detail/419270.html">Endpoints</a>.</description></item>
        /// </list>
        /// <h3>API calls</h3>
        /// <list type="bullet">
        /// <item><description>We recommend calling this operation using an SDK. For more information, see <a href="https://help.aliyun.com/document_detail/2841024.html">Make your first API call</a>.</description></item>
        /// <item><description>To send messages from the console, see <a href="https://help.aliyun.com/document_detail/108266.html">Send group messages</a>.</description></item>
        /// <item><description>To build your own API requests, see <a href="https://help.aliyun.com/document_detail/2593177.html">V3 request body and signature mechanism</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For domestic SMS, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before you retry the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">retry mechanism</a>.</description></item>
        /// <item><description>This operation does not support idempotence for domestic SMS, international SMS, or Multimedia Messaging Service (MMS) messages. You must implement your own idempotence controls to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>This is a billable operation. For domestic SMS, you are charged based on the delivery receipt status from the carrier. You are not charged for messages that are successfully submitted but fail carrier delivery. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing overview</a>.<remarks>
        /// <para>Warning: 
        /// Batch message delivery may be delayed due to system capacity limits. For time-sensitive messages, such as verification codes or alert notifications, use the SendSms operation to send messages individually.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The Queries Per Second (QPS) limit for a single user is 5,000. Calls that exceed this limit are throttled. Plan your usage accordingly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendBatchSmsResponse
        /// </returns>
        public SendBatchSmsResponse SendBatchSms(SendBatchSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendBatchSmsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>This operation sends messages to different phone numbers using a single template, with different signatures and template variables for each recipient.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Basic information</h3>
        /// <list type="bullet">
        /// <item><description>You can send messages to a maximum of 100 phone numbers in a single call.</description></item>
        /// <item><description>The global <a href="https://help.aliyun.com/document_detail/419270.html">endpoint</a> is <c>dysmsapi.aliyuncs.com</c>. For a list of region-specific endpoints, see <a href="https://help.aliyun.com/document_detail/419270.html">Endpoints</a>.</description></item>
        /// </list>
        /// <h3>API calls</h3>
        /// <list type="bullet">
        /// <item><description>We recommend calling this operation using an SDK. For more information, see <a href="https://help.aliyun.com/document_detail/2841024.html">Make your first API call</a>.</description></item>
        /// <item><description>To send messages from the console, see <a href="https://help.aliyun.com/document_detail/108266.html">Send group messages</a>.</description></item>
        /// <item><description>To build your own API requests, see <a href="https://help.aliyun.com/document_detail/2593177.html">V3 request body and signature mechanism</a>.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For domestic SMS, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before you retry the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">retry mechanism</a>.</description></item>
        /// <item><description>This operation does not support idempotence for domestic SMS, international SMS, or Multimedia Messaging Service (MMS) messages. You must implement your own idempotence controls to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>This is a billable operation. For domestic SMS, you are charged based on the delivery receipt status from the carrier. You are not charged for messages that are successfully submitted but fail carrier delivery. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing overview</a>.<remarks>
        /// <para>Warning: 
        /// Batch message delivery may be delayed due to system capacity limits. For time-sensitive messages, such as verification codes or alert notifications, use the SendSms operation to send messages individually.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The Queries Per Second (QPS) limit for a single user is 5,000. Calls that exceed this limit are throttled. Plan your usage accordingly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendBatchSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendBatchSmsResponse
        /// </returns>
        public async Task<SendBatchSmsResponse> SendBatchSmsAsync(SendBatchSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendBatchSmsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a card short message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card short messages is a billable operation. You are not charged if the card short message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card short messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card short messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending a card short message, add a card short message template and ensure that the template passes the review. This operation verifies whether the phone number supports card short messages. If the phone number does not support card short messages, you can specify whether to fall back to a digital short message or a text short message to improve the delivery rate.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendCardSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendCardSmsResponse
        /// </returns>
        public SendCardSmsResponse SendCardSmsWithOptions(SendCardSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardObjects))
            {
                query["CardObjects"] = request.CardObjects;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateCode))
            {
                query["DigitalTemplateCode"] = request.DigitalTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateParam))
            {
                query["DigitalTemplateParam"] = request.DigitalTemplateParam;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackType))
            {
                query["FallbackType"] = request.FallbackType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateCode))
            {
                query["SmsTemplateCode"] = request.SmsTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateParam))
            {
                query["SmsTemplateParam"] = request.SmsTemplateParam;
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendCardSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendCardSmsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a card short message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card short messages is a billable operation. You are not charged if the card short message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card short messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card short messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending a card short message, add a card short message template and ensure that the template passes the review. This operation verifies whether the phone number supports card short messages. If the phone number does not support card short messages, you can specify whether to fall back to a digital short message or a text short message to improve the delivery rate.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendCardSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendCardSmsResponse
        /// </returns>
        public async Task<SendCardSmsResponse> SendCardSmsWithOptionsAsync(SendCardSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardObjects))
            {
                query["CardObjects"] = request.CardObjects;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CardTemplateCode))
            {
                query["CardTemplateCode"] = request.CardTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateCode))
            {
                query["DigitalTemplateCode"] = request.DigitalTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DigitalTemplateParam))
            {
                query["DigitalTemplateParam"] = request.DigitalTemplateParam;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackType))
            {
                query["FallbackType"] = request.FallbackType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateCode))
            {
                query["SmsTemplateCode"] = request.SmsTemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SmsTemplateParam))
            {
                query["SmsTemplateParam"] = request.SmsTemplateParam;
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendCardSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendCardSmsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a card short message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card short messages is a billable operation. You are not charged if the card short message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card short messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card short messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending a card short message, add a card short message template and ensure that the template passes the review. This operation verifies whether the phone number supports card short messages. If the phone number does not support card short messages, you can specify whether to fall back to a digital short message or a text short message to improve the delivery rate.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendCardSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendCardSmsResponse
        /// </returns>
        public SendCardSmsResponse SendCardSms(SendCardSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendCardSmsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a card short message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Sending card short messages is a billable operation. You are not charged if the card short message fails to be sent or rendered. For more information, see <a href="https://help.aliyun.com/document_detail/437951.html">Multimedia message pricing</a>.</description></item>
        /// <item><description>Card short messages are currently in the internal invitation phase. Contact your Alibaba Cloud account manager to apply for activation or contact <a href="https://help.aliyun.com/document_detail/464625.html?spm=a2c4g.11186623.0.0.213219fcSn2Ykj#section-81n-72q-ybm">Alibaba Cloud pre-sales consultation</a>.</description></item>
        /// <item><description>Set the timeout period for card short messages to 3 seconds or more. If a timeout failure occurs, check the receipt status before deciding whether to retry. Do not enable the SDK retry logic when calling this operation. Otherwise, the message may be sent multiple times. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>Domestic messages, international messages, and multimedia messages do not support idempotence. Implement idempotence control to prevent duplicate operations caused by multiple retries.</description></item>
        /// <item><description>Before sending a card short message, add a card short message template and ensure that the template passes the review. This operation verifies whether the phone number supports card short messages. If the phone number does not support card short messages, you can specify whether to fall back to a digital short message or a text short message to improve the delivery rate.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation appropriately.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendCardSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendCardSmsResponse
        /// </returns>
        public async Task<SendCardSmsResponse> SendCardSmsAsync(SendCardSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendCardSmsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发送物流短信</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendLogisticsSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendLogisticsSmsResponse
        /// </returns>
        public SendLogisticsSmsResponse SendLogisticsSmsWithOptions(SendLogisticsSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressCompanyCode))
            {
                query["ExpressCompanyCode"] = request.ExpressCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MailNo))
            {
                query["MailNo"] = request.MailNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlatformCompanyCode))
            {
                query["PlatformCompanyCode"] = request.PlatformCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendLogisticsSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendLogisticsSmsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发送物流短信</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendLogisticsSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendLogisticsSmsResponse
        /// </returns>
        public async Task<SendLogisticsSmsResponse> SendLogisticsSmsWithOptionsAsync(SendLogisticsSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressCompanyCode))
            {
                query["ExpressCompanyCode"] = request.ExpressCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MailNo))
            {
                query["MailNo"] = request.MailNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlatformCompanyCode))
            {
                query["PlatformCompanyCode"] = request.PlatformCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendLogisticsSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendLogisticsSmsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发送物流短信</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendLogisticsSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendLogisticsSmsResponse
        /// </returns>
        public SendLogisticsSmsResponse SendLogisticsSms(SendLogisticsSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendLogisticsSmsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发送物流短信</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendLogisticsSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendLogisticsSmsResponse
        /// </returns>
        public async Task<SendLogisticsSmsResponse> SendLogisticsSmsAsync(SendLogisticsSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendLogisticsSmsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends the first downstream 5G message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Supports sending 5G message templates such as plain text and rich media cards.</description></item>
        /// <item><description>The first downstream message does not need to be associated with an upstream message ID.</description></item>
        /// <item><description>If the terminal does not support 5G messages, the message automatically falls back to a text message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message, which carries the BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported terminals: The terminal operating system or messaging app must support 5G messages, and the corresponding switches must be turned on. Supported terminal operating systems and messaging apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15, with Messaging app version 12.3.2.7.</description></item>
        /// <item><description>Honor MagicOS or Magic UI 4.0 or later, with Smart SMS plugin version 8.0.1.300 or later.</description></item>
        /// <item><description>vivo with Android 7.0 or later, FuntouchOS or OriginOS, Quick App framework version 1.09.40900 or later, and Messaging app version 6.0.0 or later.</description></item>
        /// <item><description>OPPO with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App version 5.7 or later, and Messaging app version 5.17 or later.</description></item>
        /// <item><description>Samsung with One UI 4.1 or later, and Messages app version 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Mobile terminals must also turn on switches for 5G, RCS messaging, smart SMS recognition, rich text SMS, smart information service, and information card display based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit for a single user is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. Messages that exceed the maximum sending rate are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRCSResponse
        /// </returns>
        public SendRCSResponse SendRCSWithOptions(SendRCSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackStrategy))
            {
                query["FallbackStrategy"] = request.FallbackStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRCS",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRCSResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends the first downstream 5G message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Supports sending 5G message templates such as plain text and rich media cards.</description></item>
        /// <item><description>The first downstream message does not need to be associated with an upstream message ID.</description></item>
        /// <item><description>If the terminal does not support 5G messages, the message automatically falls back to a text message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message, which carries the BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported terminals: The terminal operating system or messaging app must support 5G messages, and the corresponding switches must be turned on. Supported terminal operating systems and messaging apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15, with Messaging app version 12.3.2.7.</description></item>
        /// <item><description>Honor MagicOS or Magic UI 4.0 or later, with Smart SMS plugin version 8.0.1.300 or later.</description></item>
        /// <item><description>vivo with Android 7.0 or later, FuntouchOS or OriginOS, Quick App framework version 1.09.40900 or later, and Messaging app version 6.0.0 or later.</description></item>
        /// <item><description>OPPO with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App version 5.7 or later, and Messaging app version 5.17 or later.</description></item>
        /// <item><description>Samsung with One UI 4.1 or later, and Messages app version 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Mobile terminals must also turn on switches for 5G, RCS messaging, smart SMS recognition, rich text SMS, smart information service, and information card display based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit for a single user is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. Messages that exceed the maximum sending rate are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRCSResponse
        /// </returns>
        public async Task<SendRCSResponse> SendRCSWithOptionsAsync(SendRCSRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FallbackStrategy))
            {
                query["FallbackStrategy"] = request.FallbackStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRCS",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRCSResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends the first downstream 5G message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Supports sending 5G message templates such as plain text and rich media cards.</description></item>
        /// <item><description>The first downstream message does not need to be associated with an upstream message ID.</description></item>
        /// <item><description>If the terminal does not support 5G messages, the message automatically falls back to a text message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message, which carries the BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported terminals: The terminal operating system or messaging app must support 5G messages, and the corresponding switches must be turned on. Supported terminal operating systems and messaging apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15, with Messaging app version 12.3.2.7.</description></item>
        /// <item><description>Honor MagicOS or Magic UI 4.0 or later, with Smart SMS plugin version 8.0.1.300 or later.</description></item>
        /// <item><description>vivo with Android 7.0 or later, FuntouchOS or OriginOS, Quick App framework version 1.09.40900 or later, and Messaging app version 6.0.0 or later.</description></item>
        /// <item><description>OPPO with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App version 5.7 or later, and Messaging app version 5.17 or later.</description></item>
        /// <item><description>Samsung with One UI 4.1 or later, and Messages app version 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Mobile terminals must also turn on switches for 5G, RCS messaging, smart SMS recognition, rich text SMS, smart information service, and information card display based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit for a single user is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. Messages that exceed the maximum sending rate are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRCSResponse
        /// </returns>
        public SendRCSResponse SendRCS(SendRCSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendRCSWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends the first downstream 5G message.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Supports sending 5G message templates such as plain text and rich media cards.</description></item>
        /// <item><description>The first downstream message does not need to be associated with an upstream message ID.</description></item>
        /// <item><description>If the terminal does not support 5G messages, the message automatically falls back to a text message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message, which carries the BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported terminals: The terminal operating system or messaging app must support 5G messages, and the corresponding switches must be turned on. Supported terminal operating systems and messaging apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15, with Messaging app version 12.3.2.7.</description></item>
        /// <item><description>Honor MagicOS or Magic UI 4.0 or later, with Smart SMS plugin version 8.0.1.300 or later.</description></item>
        /// <item><description>vivo with Android 7.0 or later, FuntouchOS or OriginOS, Quick App framework version 1.09.40900 or later, and Messaging app version 6.0.0 or later.</description></item>
        /// <item><description>OPPO with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App version 5.7 or later, and Messaging app version 5.17 or later.</description></item>
        /// <item><description>Samsung with One UI 4.1 or later, and Messages app version 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Mobile terminals must also turn on switches for 5G, RCS messaging, smart SMS recognition, rich text SMS, smart information service, and information card display based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit for a single user is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. Messages that exceed the maximum sending rate are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRCSResponse
        /// </returns>
        public async Task<SendRCSResponse> SendRCSAsync(SendRCSRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendRCSWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an interactive downstream 5G message to reply to an upstream message from a user.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// <item><description>You have received the upstream message receipt from the user and obtained the rcs_id from the receipt.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>An interactive downstream message must be associated with the RcsID of the user\&quot;s upstream message.</description></item>
        /// <item><description>You can only specify the rcs_id of the user\&quot;s upstream message for InReplyToRcsID. Do not specify the ID of a downstream message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message. The receipt contains BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported devices: The device operating system or SMS app must support 5G messages, and the corresponding switches must be turned on. Supported operating systems and SMS apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15 with SMS app version 12.3.2.7.</description></item>
        /// <item><description>Honor Magic OS or Magic UI 4.0 or later with Smart SMS plugin 8.0.1.300 or later.</description></item>
        /// <item><description>vivo devices with Android 7.0 or later, running FuntouchOS or OriginOS, with Quick App framework version 1.09.40900 or later and SMS app 6.0.0 or later.</description></item>
        /// <item><description>OPPO devices with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App 5.7 or later, and SMS app 5.17 or later.</description></item>
        /// <item><description>Samsung devices with One UI 4.1 or later and SMS app 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>You must also turn on switches for 5G, RCS messages, smart SMS recognition, rich media SMS, smart information services, and information card display on the mobile device based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit per user for this operation is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. If the maximum rate is exceeded, messages are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSReplyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRCSReplyResponse
        /// </returns>
        public SendRCSReplyResponse SendRCSReplyWithOptions(SendRCSReplyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InReplyToRcsID))
            {
                query["InReplyToRcsID"] = request.InReplyToRcsID;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRCSReply",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRCSReplyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an interactive downstream 5G message to reply to an upstream message from a user.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// <item><description>You have received the upstream message receipt from the user and obtained the rcs_id from the receipt.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>An interactive downstream message must be associated with the RcsID of the user\&quot;s upstream message.</description></item>
        /// <item><description>You can only specify the rcs_id of the user\&quot;s upstream message for InReplyToRcsID. Do not specify the ID of a downstream message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message. The receipt contains BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported devices: The device operating system or SMS app must support 5G messages, and the corresponding switches must be turned on. Supported operating systems and SMS apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15 with SMS app version 12.3.2.7.</description></item>
        /// <item><description>Honor Magic OS or Magic UI 4.0 or later with Smart SMS plugin 8.0.1.300 or later.</description></item>
        /// <item><description>vivo devices with Android 7.0 or later, running FuntouchOS or OriginOS, with Quick App framework version 1.09.40900 or later and SMS app 6.0.0 or later.</description></item>
        /// <item><description>OPPO devices with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App 5.7 or later, and SMS app 5.17 or later.</description></item>
        /// <item><description>Samsung devices with One UI 4.1 or later and SMS app 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>You must also turn on switches for 5G, RCS messages, smart SMS recognition, rich media SMS, smart information services, and information card display on the mobile device based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit per user for this operation is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. If the maximum rate is exceeded, messages are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSReplyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendRCSReplyResponse
        /// </returns>
        public async Task<SendRCSReplyResponse> SendRCSReplyWithOptionsAsync(SendRCSReplyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InReplyToRcsID))
            {
                query["InReplyToRcsID"] = request.InReplyToRcsID;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateParam))
            {
                query["TemplateParam"] = request.TemplateParam;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendRCSReply",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendRCSReplyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an interactive downstream 5G message to reply to an upstream message from a user.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// <item><description>You have received the upstream message receipt from the user and obtained the rcs_id from the receipt.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>An interactive downstream message must be associated with the RcsID of the user\&quot;s upstream message.</description></item>
        /// <item><description>You can only specify the rcs_id of the user\&quot;s upstream message for InReplyToRcsID. Do not specify the ID of a downstream message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message. The receipt contains BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported devices: The device operating system or SMS app must support 5G messages, and the corresponding switches must be turned on. Supported operating systems and SMS apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15 with SMS app version 12.3.2.7.</description></item>
        /// <item><description>Honor Magic OS or Magic UI 4.0 or later with Smart SMS plugin 8.0.1.300 or later.</description></item>
        /// <item><description>vivo devices with Android 7.0 or later, running FuntouchOS or OriginOS, with Quick App framework version 1.09.40900 or later and SMS app 6.0.0 or later.</description></item>
        /// <item><description>OPPO devices with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App 5.7 or later, and SMS app 5.17 or later.</description></item>
        /// <item><description>Samsung devices with One UI 4.1 or later and SMS app 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>You must also turn on switches for 5G, RCS messages, smart SMS recognition, rich media SMS, smart information services, and information card display on the mobile device based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit per user for this operation is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. If the maximum rate is exceeded, messages are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSReplyRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRCSReplyResponse
        /// </returns>
        public SendRCSReplyResponse SendRCSReply(SendRCSReplyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendRCSReplyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an interactive downstream 5G message to reply to an upstream message from a user.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>Before you begin</h3>
        /// <list type="bullet">
        /// <item><description>You have upgraded a text message signature to a 5G message signature by calling the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation.</description></item>
        /// <item><description>You have created a 5G message template by calling the <a href="~~CreateRCSTemplate~~">CreateRCSTemplate</a> operation, and the template has been approved.</description></item>
        /// <item><description>You have received the upstream message receipt from the user and obtained the rcs_id from the receipt.</description></item>
        /// </list>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>An interactive downstream message must be associated with the RcsID of the user\&quot;s upstream message.</description></item>
        /// <item><description>You can only specify the rcs_id of the user\&quot;s upstream message for InReplyToRcsID. Do not specify the ID of a downstream message.</description></item>
        /// <item><description>The sending result is pushed through a receipt message. The receipt contains BizId and OutId.</description></item>
        /// </list>
        /// <h3>Supported scope</h3>
        /// <list type="bullet">
        /// <item><description>Supported carriers: China Mobile, China Unicom, and China Telecom.</description></item>
        /// <item><description>Supported devices: The device operating system or SMS app must support 5G messages, and the corresponding switches must be turned on. Supported operating systems and SMS apps include:<list type="bullet">
        /// <item><description>iPhone 11 or later with iOS 18.1 or later.</description></item>
        /// <item><description>Huawei HarmonyOS 2.0, or EMUI 9.0 to 11.0, with Messages app version 11.1.0.551 or later.</description></item>
        /// <item><description>Xiaomi 2 to 15 with SMS app version 12.3.2.7.</description></item>
        /// <item><description>Honor Magic OS or Magic UI 4.0 or later with Smart SMS plugin 8.0.1.300 or later.</description></item>
        /// <item><description>vivo devices with Android 7.0 or later, running FuntouchOS or OriginOS, with Quick App framework version 1.09.40900 or later and SMS app 6.0.0 or later.</description></item>
        /// <item><description>OPPO devices with ColorOS 11 or later, or ColorOS 7.0 or later with Android 10 to 11, Quick App 5.7 or later, and SMS app 5.17 or later.</description></item>
        /// <item><description>Samsung devices with One UI 4.1 or later and SMS app 13.2.20.13.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>You must also turn on switches for 5G, RCS messages, smart SMS recognition, rich media SMS, smart information services, and information card display on the mobile device based on the device model.</description></item>
        /// </list>
        /// <h3>QPS limits</h3>
        /// <list type="bullet">
        /// <item><description>The queries per second (QPS) limit per user for this operation is 1,000. If the limit is exceeded, API calls are throttled, which may affect your business. Make API calls at a reasonable rate.</description></item>
        /// <item><description>The maximum message sending rate is 300 messages per second. If the maximum rate is exceeded, messages are queued and sent one by one.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SendRCSReplyRequest
        /// </param>
        /// 
        /// <returns>
        /// SendRCSReplyResponse
        /// </returns>
        public async Task<SendRCSReplyResponse> SendRCSReplyAsync(SendRCSReplyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendRCSReplyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an SMS message to one or more specified mobile numbers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use this API to send an SMS message to a single mobile number. This API also supports sending messages with the same signature and template variables to multiple mobile numbers, up to 1,000 per request. Note that bulk sending may experience some latency. If you need to send messages with different signatures or template variables to multiple recipients, use the <a href="https://help.aliyun.com/document_detail/419274.html">SendBatchSms</a> API, which supports up to 100 mobile numbers per request.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For SMS messages sent to the Chinese mainland, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before retrying the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>This API does not support idempotence for domestic, international, or multimedia SMS messages. You must implement your own idempotence controls to prevent sending duplicate messages during retries.</description></item>
        /// <item><description>This is a billable API. For messages sent to the Chinese mainland, billing is based on the delivery receipt status from the carrier. You are not charged if the API call is successful but the carrier fails to deliver the message. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>This API has a queries per second (QPS) limit of 5,000 for each user. The system throttles calls that exceed this limit. To avoid throttling, use this API within the specified limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendSmsResponse
        /// </returns>
        public SendSmsResponse SendSmsWithOptions(SendSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendSmsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an SMS message to one or more specified mobile numbers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use this API to send an SMS message to a single mobile number. This API also supports sending messages with the same signature and template variables to multiple mobile numbers, up to 1,000 per request. Note that bulk sending may experience some latency. If you need to send messages with different signatures or template variables to multiple recipients, use the <a href="https://help.aliyun.com/document_detail/419274.html">SendBatchSms</a> API, which supports up to 100 mobile numbers per request.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For SMS messages sent to the Chinese mainland, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before retrying the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>This API does not support idempotence for domestic, international, or multimedia SMS messages. You must implement your own idempotence controls to prevent sending duplicate messages during retries.</description></item>
        /// <item><description>This is a billable API. For messages sent to the Chinese mainland, billing is based on the delivery receipt status from the carrier. You are not charged if the API call is successful but the carrier fails to deliver the message. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>This API has a queries per second (QPS) limit of 5,000 for each user. The system throttles calls that exceed this limit. To avoid throttling, use this API within the specified limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendSmsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendSmsResponse
        /// </returns>
        public async Task<SendSmsResponse> SendSmsWithOptionsAsync(SendSmsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutId))
            {
                query["OutId"] = request.OutId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumbers))
            {
                query["PhoneNumbers"] = request.PhoneNumbers;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendSms",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendSmsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an SMS message to one or more specified mobile numbers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use this API to send an SMS message to a single mobile number. This API also supports sending messages with the same signature and template variables to multiple mobile numbers, up to 1,000 per request. Note that bulk sending may experience some latency. If you need to send messages with different signatures or template variables to multiple recipients, use the <a href="https://help.aliyun.com/document_detail/419274.html">SendBatchSms</a> API, which supports up to 100 mobile numbers per request.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For SMS messages sent to the Chinese mainland, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before retrying the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>This API does not support idempotence for domestic, international, or multimedia SMS messages. You must implement your own idempotence controls to prevent sending duplicate messages during retries.</description></item>
        /// <item><description>This is a billable API. For messages sent to the Chinese mainland, billing is based on the delivery receipt status from the carrier. You are not charged if the API call is successful but the carrier fails to deliver the message. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>This API has a queries per second (QPS) limit of 5,000 for each user. The system throttles calls that exceed this limit. To avoid throttling, use this API within the specified limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendSmsResponse
        /// </returns>
        public SendSmsResponse SendSms(SendSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendSmsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends an SMS message to one or more specified mobile numbers.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use this API to send an SMS message to a single mobile number. This API also supports sending messages with the same signature and template variables to multiple mobile numbers, up to 1,000 per request. Note that bulk sending may experience some latency. If you need to send messages with different signatures or template variables to multiple recipients, use the <a href="https://help.aliyun.com/document_detail/419274.html">SendBatchSms</a> API, which supports up to 100 mobile numbers per request.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>For SMS messages sent to the Chinese mainland, we recommend setting the timeout period to 1 second or longer. If a timeout occurs, check the delivery receipt status before retrying the request. For more information about timeout and retry settings, see <a href="https://help.aliyun.com/document_detail/262079.html">Timeout mechanism</a> and <a href="https://help.aliyun.com/document_detail/262080.html">Retry mechanism</a>.</description></item>
        /// <item><description>This API does not support idempotence for domestic, international, or multimedia SMS messages. You must implement your own idempotence controls to prevent sending duplicate messages during retries.</description></item>
        /// <item><description>This is a billable API. For messages sent to the Chinese mainland, billing is based on the delivery receipt status from the carrier. You are not charged if the API call is successful but the carrier fails to deliver the message. For more information, see <a href="https://help.aliyun.com/document_detail/44340.html">Billing</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>This API has a queries per second (QPS) limit of 5,000 for each user. The system throttles calls that exceed this limit. To avoid throttling, use this API within the specified limit.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SendSmsRequest
        /// </param>
        /// 
        /// <returns>
        /// SendSmsResponse
        /// </returns>
        public async Task<SendSmsResponse> SendSmsAsync(SendSmsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendSmsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a test verification code SMS message.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendTestVerificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendTestVerificationResponse
        /// </returns>
        public SendTestVerificationResponse SendTestVerificationWithOptions(SendTestVerificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Phone))
            {
                query["Phone"] = request.Phone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendTestVerification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendTestVerificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a test verification code SMS message.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendTestVerificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SendTestVerificationResponse
        /// </returns>
        public async Task<SendTestVerificationResponse> SendTestVerificationWithOptionsAsync(SendTestVerificationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Phone))
            {
                query["Phone"] = request.Phone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SendTestVerification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SendTestVerificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a test verification code SMS message.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendTestVerificationRequest
        /// </param>
        /// 
        /// <returns>
        /// SendTestVerificationResponse
        /// </returns>
        public SendTestVerificationResponse SendTestVerification(SendTestVerificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SendTestVerificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends a test verification code SMS message.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SendTestVerificationRequest
        /// </param>
        /// 
        /// <returns>
        /// SendTestVerificationResponse
        /// </returns>
        public async Task<SendTestVerificationResponse> SendTestVerificationAsync(SendTestVerificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SendTestVerificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of each message (by MessageId) to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP send volume: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversion volume: The number of verification codes converted. (The user successfully receives the verification code and reports it back.)
        /// Conversion rate = OTP conversion volume / OTP send volume.<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter in conversion rate API calls from affecting your business logic, consider the following:  - Use an asynchronous mode (such as a queue or event-driven approach) to call the API.  - Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionIntlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionIntlResponse
        /// </returns>
        public SmsConversionIntlResponse SmsConversionIntlWithOptions(SmsConversionIntlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SmsConversionIntl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SmsConversionIntlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of each message (by MessageId) to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP send volume: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversion volume: The number of verification codes converted. (The user successfully receives the verification code and reports it back.)
        /// Conversion rate = OTP conversion volume / OTP send volume.<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter in conversion rate API calls from affecting your business logic, consider the following:  - Use an asynchronous mode (such as a queue or event-driven approach) to call the API.  - Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionIntlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionIntlResponse
        /// </returns>
        public async Task<SmsConversionIntlResponse> SmsConversionIntlWithOptionsAsync(SmsConversionIntlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SmsConversionIntl",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SmsConversionIntlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of each message (by MessageId) to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP send volume: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversion volume: The number of verification codes converted. (The user successfully receives the verification code and reports it back.)
        /// Conversion rate = OTP conversion volume / OTP send volume.<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter in conversion rate API calls from affecting your business logic, consider the following:  - Use an asynchronous mode (such as a queue or event-driven approach) to call the API.  - Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionIntlRequest
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionIntlResponse
        /// </returns>
        public SmsConversionIntlResponse SmsConversionIntl(SmsConversionIntlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SmsConversionIntlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reports the delivery status of each message (by MessageId) to the Alibaba Cloud international SMS platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Metric description:</para>
        /// <list type="bullet">
        /// <item><description>OTP send volume: The number of verification codes sent.</description></item>
        /// <item><description>OTP conversion volume: The number of verification codes converted. (The user successfully receives the verification code and reports it back.)
        /// Conversion rate = OTP conversion volume / OTP send volume.<remarks>
        /// <para>The conversion rate feedback feature is somewhat intrusive to your business system. To prevent jitter in conversion rate API calls from affecting your business logic, consider the following:  - Use an asynchronous mode (such as a queue or event-driven approach) to call the API.  - Add a degradable solution to protect your business logic (such as manual degradation or automatic degradation using a circuit breaker).</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SmsConversionIntlRequest
        /// </param>
        /// 
        /// <returns>
        /// SmsConversionIntlResponse
        /// </returns>
        public async Task<SmsConversionIntlResponse> SmsConversionIntlAsync(SmsConversionIntlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SmsConversionIntlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Applies for an SMS qualification. According to the real-name registration requirements of the Ministry of Industry and Information Technology (MIIT) and carriers, qualification certificate information of the signature owner is required for domestic SMS messages. Apply for an SMS qualification before applying for signatures and templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before submitting an application, read the <a href="https://help.aliyun.com/document_detail/2384377.html">Qualification material instructions</a> and prepare the relevant qualification materials.</description></item>
        /// <item><description>Currently, only users who have completed <b>verify your identity - Enterprise account</b> can use the API to apply for SMS qualifications. If your current Alibaba Cloud account has completed <b>verify your identity - Individual account</b>, apply for qualifications through the SMS Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification/add">console</a>, or <a href="https://help.aliyun.com/document_detail/37178.html">upgrade to verify your identity - Enterprise account</a>. <a href="https://myaccount.console.aliyun.com/cert-info">View my account verification type</a></description></item>
        /// <item><description>Batch applications for SMS qualifications are not supported. Leave an interval of at least 5 seconds between applications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSmsQualificationResponse
        /// </returns>
        public SubmitSmsQualificationResponse SubmitSmsQualificationWithOptions(SubmitSmsQualificationRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitSmsQualificationShrinkRequest request = new SubmitSmsQualificationShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BusinessLicensePics))
            {
                request.BusinessLicensePicsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BusinessLicensePics, "BusinessLicensePics", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OtherFiles))
            {
                request.OtherFilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OtherFiles, "OtherFiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardExpDate))
            {
                query["AdminIDCardExpDate"] = request.AdminIDCardExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardFrontFace))
            {
                query["AdminIDCardFrontFace"] = request.AdminIDCardFrontFace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardNo))
            {
                query["AdminIDCardNo"] = request.AdminIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardPic))
            {
                query["AdminIDCardPic"] = request.AdminIDCardPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardType))
            {
                query["AdminIDCardType"] = request.AdminIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminName))
            {
                query["AdminName"] = request.AdminName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminPhoneNo))
            {
                query["AdminPhoneNo"] = request.AdminPhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessLicensePicsShrink))
            {
                query["BusinessLicensePics"] = request.BusinessLicensePicsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BussinessLicenseExpDate))
            {
                query["BussinessLicenseExpDate"] = request.BussinessLicenseExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyType))
            {
                query["CompanyType"] = request.CompanyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardNo))
            {
                query["LegalPersonIDCardNo"] = request.LegalPersonIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardType))
            {
                query["LegalPersonIDCardType"] = request.LegalPersonIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardBackSide))
            {
                query["LegalPersonIdCardBackSide"] = request.LegalPersonIdCardBackSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardEffTime))
            {
                query["LegalPersonIdCardEffTime"] = request.LegalPersonIdCardEffTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardFrontSide))
            {
                query["LegalPersonIdCardFrontSide"] = request.LegalPersonIdCardFrontSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OtherFilesShrink))
            {
                query["OtherFiles"] = request.OtherFilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationName))
            {
                query["QualificationName"] = request.QualificationName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseBySelf))
            {
                query["UseBySelf"] = request.UseBySelf;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WhetherShare))
            {
                query["WhetherShare"] = request.WhetherShare;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSmsQualificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Applies for an SMS qualification. According to the real-name registration requirements of the Ministry of Industry and Information Technology (MIIT) and carriers, qualification certificate information of the signature owner is required for domestic SMS messages. Apply for an SMS qualification before applying for signatures and templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before submitting an application, read the <a href="https://help.aliyun.com/document_detail/2384377.html">Qualification material instructions</a> and prepare the relevant qualification materials.</description></item>
        /// <item><description>Currently, only users who have completed <b>verify your identity - Enterprise account</b> can use the API to apply for SMS qualifications. If your current Alibaba Cloud account has completed <b>verify your identity - Individual account</b>, apply for qualifications through the SMS Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification/add">console</a>, or <a href="https://help.aliyun.com/document_detail/37178.html">upgrade to verify your identity - Enterprise account</a>. <a href="https://myaccount.console.aliyun.com/cert-info">View my account verification type</a></description></item>
        /// <item><description>Batch applications for SMS qualifications are not supported. Leave an interval of at least 5 seconds between applications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSmsQualificationResponse
        /// </returns>
        public async Task<SubmitSmsQualificationResponse> SubmitSmsQualificationWithOptionsAsync(SubmitSmsQualificationRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitSmsQualificationShrinkRequest request = new SubmitSmsQualificationShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BusinessLicensePics))
            {
                request.BusinessLicensePicsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BusinessLicensePics, "BusinessLicensePics", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OtherFiles))
            {
                request.OtherFilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OtherFiles, "OtherFiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardExpDate))
            {
                query["AdminIDCardExpDate"] = request.AdminIDCardExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardFrontFace))
            {
                query["AdminIDCardFrontFace"] = request.AdminIDCardFrontFace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardNo))
            {
                query["AdminIDCardNo"] = request.AdminIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardPic))
            {
                query["AdminIDCardPic"] = request.AdminIDCardPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardType))
            {
                query["AdminIDCardType"] = request.AdminIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminName))
            {
                query["AdminName"] = request.AdminName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminPhoneNo))
            {
                query["AdminPhoneNo"] = request.AdminPhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessLicensePicsShrink))
            {
                query["BusinessLicensePics"] = request.BusinessLicensePicsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BussinessLicenseExpDate))
            {
                query["BussinessLicenseExpDate"] = request.BussinessLicenseExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyType))
            {
                query["CompanyType"] = request.CompanyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardNo))
            {
                query["LegalPersonIDCardNo"] = request.LegalPersonIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardType))
            {
                query["LegalPersonIDCardType"] = request.LegalPersonIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardBackSide))
            {
                query["LegalPersonIdCardBackSide"] = request.LegalPersonIdCardBackSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardEffTime))
            {
                query["LegalPersonIdCardEffTime"] = request.LegalPersonIdCardEffTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardFrontSide))
            {
                query["LegalPersonIdCardFrontSide"] = request.LegalPersonIdCardFrontSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationCode))
            {
                query["OrganizationCode"] = request.OrganizationCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OtherFilesShrink))
            {
                query["OtherFiles"] = request.OtherFilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationName))
            {
                query["QualificationName"] = request.QualificationName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseBySelf))
            {
                query["UseBySelf"] = request.UseBySelf;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WhetherShare))
            {
                query["WhetherShare"] = request.WhetherShare;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSmsQualificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Applies for an SMS qualification. According to the real-name registration requirements of the Ministry of Industry and Information Technology (MIIT) and carriers, qualification certificate information of the signature owner is required for domestic SMS messages. Apply for an SMS qualification before applying for signatures and templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before submitting an application, read the <a href="https://help.aliyun.com/document_detail/2384377.html">Qualification material instructions</a> and prepare the relevant qualification materials.</description></item>
        /// <item><description>Currently, only users who have completed <b>verify your identity - Enterprise account</b> can use the API to apply for SMS qualifications. If your current Alibaba Cloud account has completed <b>verify your identity - Individual account</b>, apply for qualifications through the SMS Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification/add">console</a>, or <a href="https://help.aliyun.com/document_detail/37178.html">upgrade to verify your identity - Enterprise account</a>. <a href="https://myaccount.console.aliyun.com/cert-info">View my account verification type</a></description></item>
        /// <item><description>Batch applications for SMS qualifications are not supported. Leave an interval of at least 5 seconds between applications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSmsQualificationResponse
        /// </returns>
        public SubmitSmsQualificationResponse SubmitSmsQualification(SubmitSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitSmsQualificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Applies for an SMS qualification. According to the real-name registration requirements of the Ministry of Industry and Information Technology (MIIT) and carriers, qualification certificate information of the signature owner is required for domestic SMS messages. Apply for an SMS qualification before applying for signatures and templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Before submitting an application, read the <a href="https://help.aliyun.com/document_detail/2384377.html">Qualification material instructions</a> and prepare the relevant qualification materials.</description></item>
        /// <item><description>Currently, only users who have completed <b>verify your identity - Enterprise account</b> can use the API to apply for SMS qualifications. If your current Alibaba Cloud account has completed <b>verify your identity - Individual account</b>, apply for qualifications through the SMS Service <a href="https://dysms.console.aliyun.com/domestic/text/qualification/add">console</a>, or <a href="https://help.aliyun.com/document_detail/37178.html">upgrade to verify your identity - Enterprise account</a>. <a href="https://myaccount.console.aliyun.com/cert-info">View my account verification type</a></description></item>
        /// <item><description>Batch applications for SMS qualifications are not supported. Leave an interval of at least 5 seconds between applications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSmsQualificationResponse
        /// </returns>
        public async Task<SubmitSmsQualificationResponse> SubmitSmsQualificationAsync(SubmitSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitSmsQualificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. Calls this operation to attach tags to SMS templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Each template can have up to 20 tags attached.</description></item>
        /// <item><description>Tag keys must be unique for the same template. If two tags with the same key but different values are set for a template, the new value overwrites the old value.</description></item>
        /// <item><description>This feature applies only to China site domestic text messages of Short Message Service.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. Calls this operation to attach tags to SMS templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Each template can have up to 20 tags attached.</description></item>
        /// <item><description>Tag keys must be unique for the same template. If two tags with the same key but different values are set for a template, the new value overwrites the old value.</description></item>
        /// <item><description>This feature applies only to China site domestic text messages of Short Message Service.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. Calls this operation to attach tags to SMS templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Each template can have up to 20 tags attached.</description></item>
        /// <item><description>Tag keys must be unique for the same template. If two tags with the same key but different values are set for a template, the new value overwrites the old value.</description></item>
        /// <item><description>This feature applies only to China site domestic text messages of Short Message Service.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. Calls this operation to attach tags to SMS templates.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Each template can have up to 20 tags attached.</description></item>
        /// <item><description>Tag keys must be unique for the same template. If two tags with the same key but different values are set for a template, the new value overwrites the old value.</description></item>
        /// <item><description>This feature applies only to China site domestic text messages of Short Message Service.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 50 calls per second. If this limit is exceeded, the API call is throttled, which may affect your business. Call this operation appropriately.</para>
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. If a template is no longer applicable to its currently bound tags, you can unbind the tags from the template. You can delete a single tag or delete tags in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Please call the operation reasonably.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. If a template is no longer applicable to its currently bound tags, you can unbind the tags from the template. You can delete a single tag or delete tags in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Please call the operation reasonably.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProdCode))
            {
                query["ProdCode"] = request.ProdCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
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
                Version = "2017-05-25",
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. If a template is no longer applicable to its currently bound tags, you can unbind the tags from the template. You can delete a single tag or delete tags in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Please call the operation reasonably.</para>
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
        /// <para>Tags can mark resources, allowing enterprises or individuals to categorize templates of the same type for easier search and resource aggregation. If a template is no longer applicable to its currently bound tags, you can unbind the tags from the template. You can delete a single tag or delete tags in batches.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit per user for this operation is 50 calls per second. If the limit is exceeded, API calls will be throttled, which may affect your business. Please call the operation reasonably.</para>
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
        /// <para>修改验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExtCodeSignResponse
        /// </returns>
        public UpdateExtCodeSignResponse UpdateExtCodeSignWithOptions(UpdateExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExistExtCode))
            {
                query["ExistExtCode"] = request.ExistExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewExtCode))
            {
                query["NewExtCode"] = request.NewExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExtCodeSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>修改验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateExtCodeSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateExtCodeSignResponse
        /// </returns>
        public async Task<UpdateExtCodeSignResponse> UpdateExtCodeSignWithOptionsAsync(UpdateExtCodeSignRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExistExtCode))
            {
                query["ExistExtCode"] = request.ExistExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewExtCode))
            {
                query["NewExtCode"] = request.NewExtCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateExtCodeSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateExtCodeSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>修改验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExtCodeSignResponse
        /// </returns>
        public UpdateExtCodeSignResponse UpdateExtCodeSign(UpdateExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateExtCodeSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>修改验证码签名</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateExtCodeSignRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateExtCodeSignResponse
        /// </returns>
        public async Task<UpdateExtCodeSignResponse> UpdateExtCodeSignAsync(UpdateExtCodeSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateExtCodeSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the signature information of an existing 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>Use the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation to upgrade a text SMS signature to a 5G message signature.</para>
        /// <h2>Instructions</h2>
        /// <list type="bullet">
        /// <item><description>The edited signature information is resubmitted for review and takes effect after approval.</description></item>
        /// <item><description>The signature name SignName cannot be modified. It is used only to locate the 5G signature to edit.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for this operation is 50 calls per second per user. Requests that exceed this limit are throttled. Use this operation responsibly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateRCSSignatureResponse
        /// </returns>
        public UpdateRCSSignatureResponse UpdateRCSSignatureWithOptions(UpdateRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Latitude))
            {
                query["Latitude"] = request.Latitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Logo))
            {
                query["Logo"] = request.Logo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Longitude))
            {
                query["Longitude"] = request.Longitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfficeAddress))
            {
                query["OfficeAddress"] = request.OfficeAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceEmail))
            {
                query["ServiceEmail"] = request.ServiceEmail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServicePhone))
            {
                query["ServicePhone"] = request.ServicePhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceTerms))
            {
                query["ServiceTerms"] = request.ServiceTerms;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceWebsite))
            {
                query["ServiceWebsite"] = request.ServiceWebsite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateRCSSignatureResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the signature information of an existing 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>Use the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation to upgrade a text SMS signature to a 5G message signature.</para>
        /// <h2>Instructions</h2>
        /// <list type="bullet">
        /// <item><description>The edited signature information is resubmitted for review and takes effect after approval.</description></item>
        /// <item><description>The signature name SignName cannot be modified. It is used only to locate the 5G signature to edit.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for this operation is 50 calls per second per user. Requests that exceed this limit are throttled. Use this operation responsibly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateRCSSignatureResponse
        /// </returns>
        public async Task<UpdateRCSSignatureResponse> UpdateRCSSignatureWithOptionsAsync(UpdateRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Latitude))
            {
                query["Latitude"] = request.Latitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Logo))
            {
                query["Logo"] = request.Logo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Longitude))
            {
                query["Longitude"] = request.Longitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfficeAddress))
            {
                query["OfficeAddress"] = request.OfficeAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceEmail))
            {
                query["ServiceEmail"] = request.ServiceEmail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServicePhone))
            {
                query["ServicePhone"] = request.ServicePhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceTerms))
            {
                query["ServiceTerms"] = request.ServiceTerms;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceWebsite))
            {
                query["ServiceWebsite"] = request.ServiceWebsite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateRCSSignatureResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the signature information of an existing 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>Use the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation to upgrade a text SMS signature to a 5G message signature.</para>
        /// <h2>Instructions</h2>
        /// <list type="bullet">
        /// <item><description>The edited signature information is resubmitted for review and takes effect after approval.</description></item>
        /// <item><description>The signature name SignName cannot be modified. It is used only to locate the 5G signature to edit.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for this operation is 50 calls per second per user. Requests that exceed this limit are throttled. Use this operation responsibly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateRCSSignatureResponse
        /// </returns>
        public UpdateRCSSignatureResponse UpdateRCSSignature(UpdateRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateRCSSignatureWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the signature information of an existing 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Before you begin</h2>
        /// <para>Use the <a href="~~UpgradeToRCSSignature~~">UpgradeToRCSSignature</a> operation to upgrade a text SMS signature to a 5G message signature.</para>
        /// <h2>Instructions</h2>
        /// <list type="bullet">
        /// <item><description>The edited signature information is resubmitted for review and takes effect after approval.</description></item>
        /// <item><description>The signature name SignName cannot be modified. It is used only to locate the 5G signature to edit.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The QPS limit for this operation is 50 calls per second per user. Requests that exceed this limit are throttled. Use this operation responsibly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateRCSSignatureResponse
        /// </returns>
        public async Task<UpdateRCSSignatureResponse> UpdateRCSSignatureAsync(UpdateRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateRCSSignatureWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a modification request to update SMS qualification information. The qualification re-enters the review process after submission.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified. Wait for the review process to finish or <a href="https://dysms.console.aliyun.com/domestic/text/qualification">withdraw the application</a> in the Short Message Service console before making modifications.</description></item>
        /// <item><description>Modified SMS qualifications <b>must be reviewed again</b> (including approved qualifications). Upload materials that meet the specifications according to the <a href="https://help.aliyun.com/document_detail/2384377.html">qualification material instructions</a>.</description></item>
        /// <item><description>You <b>cannot modify</b> the qualification name, application purpose, or unified social credit code.</description></item>
        /// <item><description>Batch modification of SMS qualifications is not supported. Leave an interval of at least 5 seconds between modifications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsQualificationResponse
        /// </returns>
        public UpdateSmsQualificationResponse UpdateSmsQualificationWithOptions(UpdateSmsQualificationRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsQualificationShrinkRequest request = new UpdateSmsQualificationShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BusinessLicensePics))
            {
                request.BusinessLicensePicsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BusinessLicensePics, "BusinessLicensePics", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OtherFiles))
            {
                request.OtherFilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OtherFiles, "OtherFiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardExpDate))
            {
                query["AdminIDCardExpDate"] = request.AdminIDCardExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardFrontFace))
            {
                query["AdminIDCardFrontFace"] = request.AdminIDCardFrontFace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardNo))
            {
                query["AdminIDCardNo"] = request.AdminIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardPic))
            {
                query["AdminIDCardPic"] = request.AdminIDCardPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardType))
            {
                query["AdminIDCardType"] = request.AdminIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminName))
            {
                query["AdminName"] = request.AdminName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminPhoneNo))
            {
                query["AdminPhoneNo"] = request.AdminPhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessLicensePicsShrink))
            {
                query["BusinessLicensePics"] = request.BusinessLicensePicsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BussinessLicenseExpDate))
            {
                query["BussinessLicenseExpDate"] = request.BussinessLicenseExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardNo))
            {
                query["LegalPersonIDCardNo"] = request.LegalPersonIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardType))
            {
                query["LegalPersonIDCardType"] = request.LegalPersonIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardBackSide))
            {
                query["LegalPersonIdCardBackSide"] = request.LegalPersonIdCardBackSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardEffTime))
            {
                query["LegalPersonIdCardEffTime"] = request.LegalPersonIdCardEffTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardFrontSide))
            {
                query["LegalPersonIdCardFrontSide"] = request.LegalPersonIdCardFrontSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OtherFilesShrink))
            {
                query["OtherFiles"] = request.OtherFilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsQualificationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a modification request to update SMS qualification information. The qualification re-enters the review process after submission.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified. Wait for the review process to finish or <a href="https://dysms.console.aliyun.com/domestic/text/qualification">withdraw the application</a> in the Short Message Service console before making modifications.</description></item>
        /// <item><description>Modified SMS qualifications <b>must be reviewed again</b> (including approved qualifications). Upload materials that meet the specifications according to the <a href="https://help.aliyun.com/document_detail/2384377.html">qualification material instructions</a>.</description></item>
        /// <item><description>You <b>cannot modify</b> the qualification name, application purpose, or unified social credit code.</description></item>
        /// <item><description>Batch modification of SMS qualifications is not supported. Leave an interval of at least 5 seconds between modifications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsQualificationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsQualificationResponse
        /// </returns>
        public async Task<UpdateSmsQualificationResponse> UpdateSmsQualificationWithOptionsAsync(UpdateSmsQualificationRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsQualificationShrinkRequest request = new UpdateSmsQualificationShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.BusinessLicensePics))
            {
                request.BusinessLicensePicsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.BusinessLicensePics, "BusinessLicensePics", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OtherFiles))
            {
                request.OtherFilesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OtherFiles, "OtherFiles", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardExpDate))
            {
                query["AdminIDCardExpDate"] = request.AdminIDCardExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardFrontFace))
            {
                query["AdminIDCardFrontFace"] = request.AdminIDCardFrontFace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardNo))
            {
                query["AdminIDCardNo"] = request.AdminIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardPic))
            {
                query["AdminIDCardPic"] = request.AdminIDCardPic;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminIDCardType))
            {
                query["AdminIDCardType"] = request.AdminIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminName))
            {
                query["AdminName"] = request.AdminName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AdminPhoneNo))
            {
                query["AdminPhoneNo"] = request.AdminPhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessLicensePicsShrink))
            {
                query["BusinessLicensePics"] = request.BusinessLicensePicsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BussinessLicenseExpDate))
            {
                query["BussinessLicenseExpDate"] = request.BussinessLicenseExpDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CompanyName))
            {
                query["CompanyName"] = request.CompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardNo))
            {
                query["LegalPersonIDCardNo"] = request.LegalPersonIDCardNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIDCardType))
            {
                query["LegalPersonIDCardType"] = request.LegalPersonIDCardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardBackSide))
            {
                query["LegalPersonIdCardBackSide"] = request.LegalPersonIdCardBackSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardEffTime))
            {
                query["LegalPersonIdCardEffTime"] = request.LegalPersonIdCardEffTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonIdCardFrontSide))
            {
                query["LegalPersonIdCardFrontSide"] = request.LegalPersonIdCardFrontSide;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LegalPersonName))
            {
                query["LegalPersonName"] = request.LegalPersonName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OtherFilesShrink))
            {
                query["OtherFiles"] = request.OtherFilesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationGroupId))
            {
                query["QualificationGroupId"] = request.QualificationGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsQualification",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsQualificationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a modification request to update SMS qualification information. The qualification re-enters the review process after submission.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified. Wait for the review process to finish or <a href="https://dysms.console.aliyun.com/domestic/text/qualification">withdraw the application</a> in the Short Message Service console before making modifications.</description></item>
        /// <item><description>Modified SMS qualifications <b>must be reviewed again</b> (including approved qualifications). Upload materials that meet the specifications according to the <a href="https://help.aliyun.com/document_detail/2384377.html">qualification material instructions</a>.</description></item>
        /// <item><description>You <b>cannot modify</b> the qualification name, application purpose, or unified social credit code.</description></item>
        /// <item><description>Batch modification of SMS qualifications is not supported. Leave an interval of at least 5 seconds between modifications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsQualificationResponse
        /// </returns>
        public UpdateSmsQualificationResponse UpdateSmsQualification(UpdateSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSmsQualificationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a modification request to update SMS qualification information. The qualification re-enters the review process after submission.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Qualifications under review cannot be modified. Wait for the review process to finish or <a href="https://dysms.console.aliyun.com/domestic/text/qualification">withdraw the application</a> in the Short Message Service console before making modifications.</description></item>
        /// <item><description>Modified SMS qualifications <b>must be reviewed again</b> (including approved qualifications). Upload materials that meet the specifications according to the <a href="https://help.aliyun.com/document_detail/2384377.html">qualification material instructions</a>.</description></item>
        /// <item><description>You <b>cannot modify</b> the qualification name, application purpose, or unified social credit code.</description></item>
        /// <item><description>Batch modification of SMS qualifications is not supported. Leave an interval of at least 5 seconds between modifications.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsQualificationRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsQualificationResponse
        /// </returns>
        public async Task<UpdateSmsQualificationResponse> UpdateSmsQualificationAsync(UpdateSmsQualificationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSmsQualificationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies SMS signatures that have failed the review or have been approved. After the modification, an autocommit is performed to commit the signature for review, and the signature enters the pending review state.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>You can modify signatures that <b>failed the review</b> or <b>have been approved</b>. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. Call this API operation to modify the signature and resubmit it for review.</description></item>
        /// <item><description>This API operation does not support editing the name of a signature that <b>failed the review</b>. To edit the name, go to the console. <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service signature console</a>.</description></item>
        /// <item><description>Signature information applied for through API operations is synchronized to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsSignResponse
        /// </returns>
        public UpdateSmsSignResponse UpdateSmsSignWithOptions(UpdateSmsSignRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsSignShrinkRequest request = new UpdateSmsSignShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordId))
            {
                query["AppIcpRecordId"] = request.AppIcpRecordId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThirdParty))
            {
                query["ThirdParty"] = request.ThirdParty;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkId))
            {
                query["TrademarkId"] = request.TrademarkId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsSignResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies SMS signatures that have failed the review or have been approved. After the modification, an autocommit is performed to commit the signature for review, and the signature enters the pending review state.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>You can modify signatures that <b>failed the review</b> or <b>have been approved</b>. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. Call this API operation to modify the signature and resubmit it for review.</description></item>
        /// <item><description>This API operation does not support editing the name of a signature that <b>failed the review</b>. To edit the name, go to the console. <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service signature console</a>.</description></item>
        /// <item><description>Signature information applied for through API operations is synchronized to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsSignRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsSignResponse
        /// </returns>
        public async Task<UpdateSmsSignResponse> UpdateSmsSignWithOptionsAsync(UpdateSmsSignRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsSignShrinkRequest request = new UpdateSmsSignShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIcpRecordId))
            {
                query["AppIcpRecordId"] = request.AppIcpRecordId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationLetterId))
            {
                query["AuthorizationLetterId"] = request.AuthorizationLetterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QualificationId))
            {
                query["QualificationId"] = request.QualificationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignSource))
            {
                query["SignSource"] = request.SignSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignType))
            {
                query["SignType"] = request.SignType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThirdParty))
            {
                query["ThirdParty"] = request.ThirdParty;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrademarkId))
            {
                query["TrademarkId"] = request.TrademarkId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsSign",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsSignResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies SMS signatures that have failed the review or have been approved. After the modification, an autocommit is performed to commit the signature for review, and the signature enters the pending review state.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>You can modify signatures that <b>failed the review</b> or <b>have been approved</b>. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. Call this API operation to modify the signature and resubmit it for review.</description></item>
        /// <item><description>This API operation does not support editing the name of a signature that <b>failed the review</b>. To edit the name, go to the console. <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service signature console</a>.</description></item>
        /// <item><description>Signature information applied for through API operations is synchronized to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsSignResponse
        /// </returns>
        public UpdateSmsSignResponse UpdateSmsSign(UpdateSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSmsSignWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies SMS signatures that have failed the review or have been approved. After the modification, an autocommit is performed to commit the signature for review, and the signature enters the pending review state.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original API operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating the signature and template API operations of Short Message Service</a>.</description></item>
        /// <item><description>You can modify signatures that <b>failed the review</b> or <b>have been approved</b>. For more information, see <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>. Call this API operation to modify the signature and resubmit it for review.</description></item>
        /// <item><description>This API operation does not support editing the name of a signature that <b>failed the review</b>. To edit the name, go to the console. <a href="https://dysms.console.aliyun.com/domestic/text/sign">Short Message Service signature console</a>.</description></item>
        /// <item><description>Signature information applied for through API operations is synchronized to the Short Message Service console. For related operations on signatures in the console, see <a href="https://help.aliyun.com/document_detail/108073.html">SMS signatures</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsSignRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsSignResponse
        /// </returns>
        public async Task<UpdateSmsSignResponse> UpdateSmsSignAsync(UpdateSmsSignRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSmsSignWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an SMS template that failed the review. The modified template is automatically submitted for review after this operation is called.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and Related operations for Short Message Service</a>.</description></item>
        /// <item><description>Only templates that failed the review can be modified. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, modify the template by calling this operation, and resubmit it for review.</description></item>
        /// <item><description>Template modifications made through this operation are synchronized to the Short Message Service console. For console-based Related operations, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsTemplateResponse
        /// </returns>
        public UpdateSmsTemplateResponse UpdateSmsTemplateWithOptions(UpdateSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsTemplateShrinkRequest request = new UpdateSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntlType))
            {
                query["IntlType"] = request.IntlType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignName))
            {
                query["RelatedSignName"] = request.RelatedSignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleSkuCode))
            {
                query["SaleSkuCode"] = request.SaleSkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrafficDriving))
            {
                query["TrafficDriving"] = request.TrafficDriving;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an SMS template that failed the review. The modified template is automatically submitted for review after this operation is called.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and Related operations for Short Message Service</a>.</description></item>
        /// <item><description>Only templates that failed the review can be modified. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, modify the template by calling this operation, and resubmit it for review.</description></item>
        /// <item><description>Template modifications made through this operation are synchronized to the Short Message Service console. For console-based Related operations, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// UpdateSmsTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsTemplateResponse
        /// </returns>
        public async Task<UpdateSmsTemplateResponse> UpdateSmsTemplateWithOptionsAsync(UpdateSmsTemplateRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateSmsTemplateShrinkRequest request = new UpdateSmsTemplateShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MoreData))
            {
                request.MoreDataShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MoreData, "MoreData", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplySceneContent))
            {
                query["ApplySceneContent"] = request.ApplySceneContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntlType))
            {
                query["IntlType"] = request.IntlType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MoreDataShrink))
            {
                query["MoreData"] = request.MoreDataShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelatedSignName))
            {
                query["RelatedSignName"] = request.RelatedSignName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remark))
            {
                query["Remark"] = request.Remark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleSkuCode))
            {
                query["SaleSkuCode"] = request.SaleSkuCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateCode))
            {
                query["TemplateCode"] = request.TemplateCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateContent))
            {
                query["TemplateContent"] = request.TemplateContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateName))
            {
                query["TemplateName"] = request.TemplateName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateRule))
            {
                query["TemplateRule"] = request.TemplateRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TemplateType))
            {
                query["TemplateType"] = request.TemplateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TrafficDriving))
            {
                query["TrafficDriving"] = request.TrafficDriving;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSmsTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an SMS template that failed the review. The modified template is automatically submitted for review after this operation is called.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and Related operations for Short Message Service</a>.</description></item>
        /// <item><description>Only templates that failed the review can be modified. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, modify the template by calling this operation, and resubmit it for review.</description></item>
        /// <item><description>Template modifications made through this operation are synchronized to the Short Message Service console. For console-based Related operations, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsTemplateResponse
        /// </returns>
        public UpdateSmsTemplateResponse UpdateSmsTemplate(UpdateSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSmsTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an SMS template that failed the review. The modified template is automatically submitted for review after this operation is called.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>For details about the changes between the new and original operations, see <a href="https://help.aliyun.com/document_detail/2806975.html">Announcement on updating signature and Related operations for Short Message Service</a>.</description></item>
        /// <item><description>Only templates that failed the review can be modified. Refer to <a href="https://help.aliyun.com/document_detail/65990.html">Suggestions for handling SMS review failures</a>, modify the template by calling this operation, and resubmit it for review.</description></item>
        /// <item><description>Template modifications made through this operation are synchronized to the Short Message Service console. For console-based Related operations, see <a href="https://help.aliyun.com/document_detail/108085.html">SMS templates</a>.</description></item>
        /// </list>
        /// <h3>QPS limit</h3>
        /// <para>The single-user QPS limit for this operation is 1,000 calls per second. If this limit is exceeded, the API calls are throttled, which may affect your business. Call this operation as appropriate.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSmsTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSmsTemplateResponse
        /// </returns>
        public async Task<UpdateSmsTemplateResponse> UpdateSmsTemplateAsync(UpdateSmsTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSmsTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades an approved SMS signature to a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Upgrades an approved SMS signature to a 5G message signature. After a successful upgrade, the system assigns a unique SignId and ChatbotCode to the signature for use in subsequent 5G message sending.</para>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have created an SMS signature in the SMS console, and the signature approval status is <b>Approved</b>.</description></item>
        /// <item><description>You have activated the 5G message service.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>After you submit a signature upgrade, the carrier must review it.</description></item>
        /// <item><description>The fileKey for the Logo and BackgroundImage parameters must be obtained by uploading files through the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeToRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeToRCSSignatureResponse
        /// </returns>
        public UpgradeToRCSSignatureResponse UpgradeToRCSSignatureWithOptions(UpgradeToRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Latitude))
            {
                query["Latitude"] = request.Latitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Logo))
            {
                query["Logo"] = request.Logo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Longitude))
            {
                query["Longitude"] = request.Longitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfficeAddress))
            {
                query["OfficeAddress"] = request.OfficeAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceEmail))
            {
                query["ServiceEmail"] = request.ServiceEmail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServicePhone))
            {
                query["ServicePhone"] = request.ServicePhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceTerms))
            {
                query["ServiceTerms"] = request.ServiceTerms;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceWebsite))
            {
                query["ServiceWebsite"] = request.ServiceWebsite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeToRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeToRCSSignatureResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades an approved SMS signature to a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Upgrades an approved SMS signature to a 5G message signature. After a successful upgrade, the system assigns a unique SignId and ChatbotCode to the signature for use in subsequent 5G message sending.</para>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have created an SMS signature in the SMS console, and the signature approval status is <b>Approved</b>.</description></item>
        /// <item><description>You have activated the 5G message service.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>After you submit a signature upgrade, the carrier must review it.</description></item>
        /// <item><description>The fileKey for the Logo and BackgroundImage parameters must be obtained by uploading files through the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeToRCSSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeToRCSSignatureResponse
        /// </returns>
        public async Task<UpgradeToRCSSignatureResponse> UpgradeToRCSSignatureWithOptionsAsync(UpgradeToRCSSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Latitude))
            {
                query["Latitude"] = request.Latitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Logo))
            {
                query["Logo"] = request.Logo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Longitude))
            {
                query["Longitude"] = request.Longitude;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OfficeAddress))
            {
                query["OfficeAddress"] = request.OfficeAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceEmail))
            {
                query["ServiceEmail"] = request.ServiceEmail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServicePhone))
            {
                query["ServicePhone"] = request.ServicePhone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceTerms))
            {
                query["ServiceTerms"] = request.ServiceTerms;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceWebsite))
            {
                query["ServiceWebsite"] = request.ServiceWebsite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignName))
            {
                query["SignName"] = request.SignName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeToRCSSignature",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeToRCSSignatureResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades an approved SMS signature to a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Upgrades an approved SMS signature to a 5G message signature. After a successful upgrade, the system assigns a unique SignId and ChatbotCode to the signature for use in subsequent 5G message sending.</para>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have created an SMS signature in the SMS console, and the signature approval status is <b>Approved</b>.</description></item>
        /// <item><description>You have activated the 5G message service.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>After you submit a signature upgrade, the carrier must review it.</description></item>
        /// <item><description>The fileKey for the Logo and BackgroundImage parameters must be obtained by uploading files through the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeToRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeToRCSSignatureResponse
        /// </returns>
        public UpgradeToRCSSignatureResponse UpgradeToRCSSignature(UpgradeToRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpgradeToRCSSignatureWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades an approved SMS signature to a 5G message signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Upgrades an approved SMS signature to a 5G message signature. After a successful upgrade, the system assigns a unique SignId and ChatbotCode to the signature for use in subsequent 5G message sending.</para>
        /// <h2>Before you begin</h2>
        /// <list type="bullet">
        /// <item><description>You have created an SMS signature in the SMS console, and the signature approval status is <b>Approved</b>.</description></item>
        /// <item><description>You have activated the 5G message service.</description></item>
        /// </list>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>After you submit a signature upgrade, the carrier must review it.</description></item>
        /// <item><description>The fileKey for the Logo and BackgroundImage parameters must be obtained by uploading files through the <a href="~~GetOSSInfoForUploadFile~~">GetOSSInfoForUploadFile</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UpgradeToRCSSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeToRCSSignatureResponse
        /// </returns>
        public async Task<UpgradeToRCSSignatureResponse> UpgradeToRCSSignatureAsync(UpgradeToRCSSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpgradeToRCSSignatureWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the phone number and the verification code received when applying for SMS qualifications, which requires administrator phone number verification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Call the <a href="~~RequiredPhoneCode~~">Get phone verification code</a> operation first. Alibaba Cloud will send an SMS verification code to the phone number you provided.</description></item>
        /// <item><description>This operation does not affect the SMS qualification application process and is only used to verify the SMS verification code. When actually applying, pass the verification code in the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualification</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidPhoneCodeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidPhoneCodeResponse
        /// </returns>
        public ValidPhoneCodeResponse ValidPhoneCodeWithOptions(ValidPhoneCodeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNo))
            {
                query["PhoneNo"] = request.PhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidPhoneCode",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidPhoneCodeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the phone number and the verification code received when applying for SMS qualifications, which requires administrator phone number verification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Call the <a href="~~RequiredPhoneCode~~">Get phone verification code</a> operation first. Alibaba Cloud will send an SMS verification code to the phone number you provided.</description></item>
        /// <item><description>This operation does not affect the SMS qualification application process and is only used to verify the SMS verification code. When actually applying, pass the verification code in the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualification</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidPhoneCodeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidPhoneCodeResponse
        /// </returns>
        public async Task<ValidPhoneCodeResponse> ValidPhoneCodeWithOptionsAsync(ValidPhoneCodeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CertifyCode))
            {
                query["CertifyCode"] = request.CertifyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNo))
            {
                query["PhoneNo"] = request.PhoneNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidPhoneCode",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidPhoneCodeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the phone number and the verification code received when applying for SMS qualifications, which requires administrator phone number verification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Call the <a href="~~RequiredPhoneCode~~">Get phone verification code</a> operation first. Alibaba Cloud will send an SMS verification code to the phone number you provided.</description></item>
        /// <item><description>This operation does not affect the SMS qualification application process and is only used to verify the SMS verification code. When actually applying, pass the verification code in the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualification</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidPhoneCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidPhoneCodeResponse
        /// </returns>
        public ValidPhoneCodeResponse ValidPhoneCode(ValidPhoneCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ValidPhoneCodeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the phone number and the verification code received when applying for SMS qualifications, which requires administrator phone number verification.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Call the <a href="~~RequiredPhoneCode~~">Get phone verification code</a> operation first. Alibaba Cloud will send an SMS verification code to the phone number you provided.</description></item>
        /// <item><description>This operation does not affect the SMS qualification application process and is only used to verify the SMS verification code. When actually applying, pass the verification code in the <c>CertifyCode</c> parameter of the <a href="~~SubmitSmsQualification~~">Apply for SMS qualification</a> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidPhoneCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidPhoneCodeResponse
        /// </returns>
        public async Task<ValidPhoneCodeResponse> ValidPhoneCodeAsync(ValidPhoneCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ValidPhoneCodeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>物流短信运单号校验</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VerifyLogisticsSmsMailNoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VerifyLogisticsSmsMailNoResponse
        /// </returns>
        public VerifyLogisticsSmsMailNoResponse VerifyLogisticsSmsMailNoWithOptions(VerifyLogisticsSmsMailNoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressCompanyCode))
            {
                query["ExpressCompanyCode"] = request.ExpressCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MailNo))
            {
                query["MailNo"] = request.MailNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlatformCompanyCode))
            {
                query["PlatformCompanyCode"] = request.PlatformCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VerifyLogisticsSmsMailNo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VerifyLogisticsSmsMailNoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>物流短信运单号校验</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VerifyLogisticsSmsMailNoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VerifyLogisticsSmsMailNoResponse
        /// </returns>
        public async Task<VerifyLogisticsSmsMailNoResponse> VerifyLogisticsSmsMailNoWithOptionsAsync(VerifyLogisticsSmsMailNoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpressCompanyCode))
            {
                query["ExpressCompanyCode"] = request.ExpressCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MailNo))
            {
                query["MailNo"] = request.MailNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OwnerId))
            {
                query["OwnerId"] = request.OwnerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlatformCompanyCode))
            {
                query["PlatformCompanyCode"] = request.PlatformCompanyCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerAccount))
            {
                query["ResourceOwnerAccount"] = request.ResourceOwnerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceOwnerId))
            {
                query["ResourceOwnerId"] = request.ResourceOwnerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VerifyLogisticsSmsMailNo",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VerifyLogisticsSmsMailNoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>物流短信运单号校验</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VerifyLogisticsSmsMailNoRequest
        /// </param>
        /// 
        /// <returns>
        /// VerifyLogisticsSmsMailNoResponse
        /// </returns>
        public VerifyLogisticsSmsMailNoResponse VerifyLogisticsSmsMailNo(VerifyLogisticsSmsMailNoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return VerifyLogisticsSmsMailNoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>物流短信运单号校验</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VerifyLogisticsSmsMailNoRequest
        /// </param>
        /// 
        /// <returns>
        /// VerifyLogisticsSmsMailNoResponse
        /// </returns>
        public async Task<VerifyLogisticsSmsMailNoResponse> VerifyLogisticsSmsMailNoAsync(VerifyLogisticsSmsMailNoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await VerifyLogisticsSmsMailNoWithOptionsAsync(request, runtime);
        }

    }
}
