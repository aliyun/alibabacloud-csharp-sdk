// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Qwen2BScan20261109.Models;

namespace AlibabaCloud.SDK.Qwen2BScan20261109
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Qwen2BScan";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwen2bscan", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Qwen2BScan 服务开通：按签名主账号免开通实例，返回实例与订单信息，不执行识别</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenQwenScanServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenQwenScanServiceResponse
        /// </returns>
        public OpenQwenScanServiceResponse OpenQwenScanServiceWithOptions(OpenQwenScanServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenQwenScanService",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/open",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenQwenScanServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Qwen2BScan 服务开通：按签名主账号免开通实例，返回实例与订单信息，不执行识别</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenQwenScanServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenQwenScanServiceResponse
        /// </returns>
        public async Task<OpenQwenScanServiceResponse> OpenQwenScanServiceWithOptionsAsync(OpenQwenScanServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenQwenScanService",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/open",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenQwenScanServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Qwen2BScan 服务开通：按签名主账号免开通实例，返回实例与订单信息，不执行识别</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenQwenScanServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenQwenScanServiceResponse
        /// </returns>
        public OpenQwenScanServiceResponse OpenQwenScanService(OpenQwenScanServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return OpenQwenScanServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Qwen2BScan 服务开通：按签名主账号免开通实例，返回实例与订单信息，不执行识别</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenQwenScanServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenQwenScanServiceResponse
        /// </returns>
        public async Task<OpenQwenScanServiceResponse> OpenQwenScanServiceAsync(OpenQwenScanServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await OpenQwenScanServiceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问文档大模型</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanDocRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QwenScanDocResponse
        /// </returns>
        public QwenScanDocResponse QwenScanDocWithOptions(QwenScanDocRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataBase64))
            {
                body["dataBase64"] = request.DataBase64;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataUrl))
            {
                body["dataUrl"] = request.DataUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputConfigs))
            {
                body["inputConfigs"] = request.InputConfigs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceOption))
            {
                body["serviceOption"] = request.ServiceOption;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QwenScanDoc",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/doc",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QwenScanDocResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问文档大模型</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanDocRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QwenScanDocResponse
        /// </returns>
        public async Task<QwenScanDocResponse> QwenScanDocWithOptionsAsync(QwenScanDocRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataBase64))
            {
                body["dataBase64"] = request.DataBase64;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataUrl))
            {
                body["dataUrl"] = request.DataUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputConfigs))
            {
                body["inputConfigs"] = request.InputConfigs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceOption))
            {
                body["serviceOption"] = request.ServiceOption;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QwenScanDoc",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/doc",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QwenScanDocResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问文档大模型</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanDocRequest
        /// </param>
        /// 
        /// <returns>
        /// QwenScanDocResponse
        /// </returns>
        public QwenScanDocResponse QwenScanDoc(QwenScanDocRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QwenScanDocWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问文档大模型</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanDocRequest
        /// </param>
        /// 
        /// <returns>
        /// QwenScanDocResponse
        /// </returns>
        public async Task<QwenScanDocResponse> QwenScanDocAsync(QwenScanDocRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QwenScanDocWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问AI套件智能扫描</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanOcrRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QwenScanOcrResponse
        /// </returns>
        public QwenScanOcrResponse QwenScanOcrWithOptions(QwenScanOcrRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataBase64))
            {
                body["dataBase64"] = request.DataBase64;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataUrl))
            {
                body["dataUrl"] = request.DataUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputConfigs))
            {
                body["inputConfigs"] = request.InputConfigs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceOption))
            {
                body["serviceOption"] = request.ServiceOption;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QwenScanOcr",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/ocr",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QwenScanOcrResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问AI套件智能扫描</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanOcrRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QwenScanOcrResponse
        /// </returns>
        public async Task<QwenScanOcrResponse> QwenScanOcrWithOptionsAsync(QwenScanOcrRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataBase64))
            {
                body["dataBase64"] = request.DataBase64;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataType))
            {
                body["dataType"] = request.DataType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DataUrl))
            {
                body["dataUrl"] = request.DataUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputConfigs))
            {
                body["inputConfigs"] = request.InputConfigs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceOption))
            {
                body["serviceOption"] = request.ServiceOption;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QwenScanOcr",
                Version = "2026-11-09",
                Protocol = "HTTPS",
                Pathname = "/qwenscan/ocr",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QwenScanOcrResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问AI套件智能扫描</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanOcrRequest
        /// </param>
        /// 
        /// <returns>
        /// QwenScanOcrResponse
        /// </returns>
        public QwenScanOcrResponse QwenScanOcr(QwenScanOcrRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QwenScanOcrWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>千问AI套件智能扫描</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QwenScanOcrRequest
        /// </param>
        /// 
        /// <returns>
        /// QwenScanOcrResponse
        /// </returns>
        public async Task<QwenScanOcrResponse> QwenScanOcrAsync(QwenScanOcrRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QwenScanOcrWithOptionsAsync(request, headers, runtime);
        }

    }
}
