// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.RealTranslationAgent20260622.Models;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            string uaInitialEndpoint_ = this._endpoint;
            this._productId = "RealTranslationAgent";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"public", "realtranslationagent.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("realtranslationagent", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
            try {
                var uaField_ = typeof(global::AlibabaCloud.OpenApiClient.Client).GetField("_attributeMap",
                    global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic | global::System.Reflection.BindingFlags.Public);
                var uaAttributes_ = uaField_ == null ? null : uaField_.GetValue(this);
                var uaKey_ = uaAttributes_ == null ? null : uaAttributes_.GetType().GetProperty("Key");
                var uaMetadata_ = uaKey_ == null ? null : uaKey_.GetValue(uaAttributes_, null) as global::System.Collections.Generic.IDictionary<string, string>;
                if (uaMetadata_ != null && !uaMetadata_.IsReadOnly)
                {
                    var uaVersion_ = global::System.Attribute.GetCustomAttribute(typeof(Client).Assembly,
                        typeof(global::System.Reflection.AssemblyInformationalVersionAttribute)) as global::System.Reflection.AssemblyInformationalVersionAttribute;
                    uaMetadata_["productVersion"] = uaVersion_ == null || string.IsNullOrEmpty(uaVersion_.InformationalVersion) ? "u" : uaVersion_.InformationalVersion;
                    if (string.IsNullOrEmpty(this._endpoint))
                    {
                        uaMetadata_["endpointSource"] = "u";
                    }
                    else
                    {
                        uaMetadata_["endpointSource"] = this._endpoint != uaInitialEndpoint_ ? "l" : "p";
                    }
                }
            }
            catch (global::System.MemberAccessException) { }
            catch (global::System.Security.SecurityException) { }
            catch (global::System.Reflection.TargetInvocationException) { }
        }

        public Dictionary<string, object> _postOSSObject(string bucketName, Dictionary<string, object> data, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, object> runtime_ = new Dictionary<string, object>
            {
                {"timeouted", "retry"},
                {"key", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Key, _key)},
                {"cert", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Cert, _cert)},
                {"ca", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Ca, _ca)},
                {"readTimeout", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.ReadTimeout, _readTimeout)},
                {"connectTimeout", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.ConnectTimeout, _connectTimeout)},
                {"httpProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.HttpProxy, _httpProxy)},
                {"httpsProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.HttpsProxy, _httpsProxy)},
                {"noProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.NoProxy, _noProxy)},
                {"socks5Proxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Socks5Proxy, _socks5Proxy)},
                {"socks5NetWork", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Socks5NetWork, _socks5NetWork)},
                {"maxIdleConns", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.MaxIdleConns, _maxIdleConns)},
                {"retry", new Dictionary<string, object>
                {
                    {"retryable", runtime.Autoretry},
                    {"maxAttempts", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.MaxAttempts, 3)},
                }},
                {"backoff", new Dictionary<string, object>
                {
                    {"policy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.BackoffPolicy, "no")},
                    {"period", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.BackoffPeriod, 1)},
                }},
                {"ignoreSSL", AlibabaCloud.OpenApiClient.Client.DefaultAny(runtime.IgnoreSSL, false)},
                {"tlsMinVersion", _tlsMinVersion},
            };

            TeaRequest _lastRequest = null;
            Exception _lastException = null;
            long _now = System.DateTime.Now.Millisecond;
            int _retryTimes = 0;
            while (TeaCore.AllowRetry((IDictionary) runtime_["retry"], _retryTimes, _now))
            {
                if (_retryTimes > 0)
                {
                    int backoffTime = TeaCore.GetBackoffTime((IDictionary)runtime_["backoff"], _retryTimes);
                    if (backoffTime > 0)
                    {
                        TeaCore.Sleep(backoffTime);
                    }
                }
                _retryTimes = _retryTimes + 1;
                try
                {
                    TeaRequest request_ = new TeaRequest();
                    Dictionary<string, object> form = AlibabaCloud.TeaUtil.Common.AssertAsMap(data);
                    string boundary = AlibabaCloud.SDK.TeaFileform.Client.GetBoundary();
                    string tmp = AlibabaCloud.TeaUtil.Common.AssertAsString(form.Get("host"));
                    string host = "" + bucketName + "." + tmp;
                    request_.Protocol = "HTTPS";
                    request_.Method = "POST";
                    request_.Pathname = "/";
                    request_.Headers = new Dictionary<string, string>
                    {
                        {"host", host},
                        {"date", AlibabaCloud.TeaUtil.Common.GetDateUTCString()},
                        {"user-agent", AlibabaCloud.TeaUtil.Common.GetUserAgent("")},
                    };
                    request_.Headers["content-type"] = "multipart/form-data; boundary=" + boundary;
                    request_.Body = AlibabaCloud.SDK.TeaFileform.Client.ToFileForm(form, boundary);
                    _lastRequest = request_;
                    TeaResponse response_ = TeaCore.DoAction(request_, runtime_);

                    Dictionary<string, object> respMap = null;
                    string bodyStr = AlibabaCloud.TeaUtil.Common.ReadAsString(response_.Body);
                    if (AlibabaCloud.TeaUtil.Common.Is4xx(response_.StatusCode) || AlibabaCloud.TeaUtil.Common.Is5xx(response_.StatusCode))
                    {
                        respMap = AlibabaCloud.TeaXML.Client.ParseXml(bodyStr, null);
                        Dictionary<string, object> err = AlibabaCloud.TeaUtil.Common.AssertAsMap(respMap.Get("Error"));
                        throw new TeaException(new Dictionary<string, object>
                        {
                            {"code", err.Get("Code")},
                            {"message", err.Get("Message")},
                            {"data", new Dictionary<string, object>
                            {
                                {"httpCode", response_.StatusCode},
                                {"requestId", err.Get("RequestId")},
                                {"hostId", err.Get("HostId")},
                            }},
                        });
                    }
                    respMap = AlibabaCloud.TeaXML.Client.ParseXml(bodyStr, null);
                    return TeaConverter.merge<object>
                    (
                        respMap
                    );
                }
                catch (Exception e)
                {
                    if (TeaCore.IsRetryable(e))
                    {
                        _lastException = e;
                        continue;
                    }
                    throw e;
                }
            }

            throw new TeaUnretryableException(_lastRequest, _lastException);
        }

        public async Task<Dictionary<string, object>> _postOSSObjectAsync(string bucketName, Dictionary<string, object> data, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, object> runtime_ = new Dictionary<string, object>
            {
                {"timeouted", "retry"},
                {"key", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Key, _key)},
                {"cert", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Cert, _cert)},
                {"ca", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Ca, _ca)},
                {"readTimeout", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.ReadTimeout, _readTimeout)},
                {"connectTimeout", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.ConnectTimeout, _connectTimeout)},
                {"httpProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.HttpProxy, _httpProxy)},
                {"httpsProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.HttpsProxy, _httpsProxy)},
                {"noProxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.NoProxy, _noProxy)},
                {"socks5Proxy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Socks5Proxy, _socks5Proxy)},
                {"socks5NetWork", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.Socks5NetWork, _socks5NetWork)},
                {"maxIdleConns", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.MaxIdleConns, _maxIdleConns)},
                {"retry", new Dictionary<string, object>
                {
                    {"retryable", runtime.Autoretry},
                    {"maxAttempts", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.MaxAttempts, 3)},
                }},
                {"backoff", new Dictionary<string, object>
                {
                    {"policy", AlibabaCloud.TeaUtil.Common.DefaultString(runtime.BackoffPolicy, "no")},
                    {"period", AlibabaCloud.TeaUtil.Common.DefaultNumber(runtime.BackoffPeriod, 1)},
                }},
                {"ignoreSSL", AlibabaCloud.OpenApiClient.Client.DefaultAny(runtime.IgnoreSSL, false)},
                {"tlsMinVersion", _tlsMinVersion},
            };

            TeaRequest _lastRequest = null;
            Exception _lastException = null;
            long _now = System.DateTime.Now.Millisecond;
            int _retryTimes = 0;
            while (TeaCore.AllowRetry((IDictionary) runtime_["retry"], _retryTimes, _now))
            {
                if (_retryTimes > 0)
                {
                    int backoffTime = TeaCore.GetBackoffTime((IDictionary)runtime_["backoff"], _retryTimes);
                    if (backoffTime > 0)
                    {
                        TeaCore.Sleep(backoffTime);
                    }
                }
                _retryTimes = _retryTimes + 1;
                try
                {
                    TeaRequest request_ = new TeaRequest();
                    Dictionary<string, object> form = AlibabaCloud.TeaUtil.Common.AssertAsMap(data);
                    string boundary = AlibabaCloud.SDK.TeaFileform.Client.GetBoundary();
                    string tmp = AlibabaCloud.TeaUtil.Common.AssertAsString(form.Get("host"));
                    string host = "" + bucketName + "." + tmp;
                    request_.Protocol = "HTTPS";
                    request_.Method = "POST";
                    request_.Pathname = "/";
                    request_.Headers = new Dictionary<string, string>
                    {
                        {"host", host},
                        {"date", AlibabaCloud.TeaUtil.Common.GetDateUTCString()},
                        {"user-agent", AlibabaCloud.TeaUtil.Common.GetUserAgent("")},
                    };
                    request_.Headers["content-type"] = "multipart/form-data; boundary=" + boundary;
                    request_.Body = AlibabaCloud.SDK.TeaFileform.Client.ToFileForm(form, boundary);
                    _lastRequest = request_;
                    TeaResponse response_ = await TeaCore.DoActionAsync(request_, runtime_);

                    Dictionary<string, object> respMap = null;
                    string bodyStr = AlibabaCloud.TeaUtil.Common.ReadAsString(response_.Body);
                    if (AlibabaCloud.TeaUtil.Common.Is4xx(response_.StatusCode) || AlibabaCloud.TeaUtil.Common.Is5xx(response_.StatusCode))
                    {
                        respMap = AlibabaCloud.TeaXML.Client.ParseXml(bodyStr, null);
                        Dictionary<string, object> err = AlibabaCloud.TeaUtil.Common.AssertAsMap(respMap.Get("Error"));
                        throw new TeaException(new Dictionary<string, object>
                        {
                            {"code", err.Get("Code")},
                            {"message", err.Get("Message")},
                            {"data", new Dictionary<string, object>
                            {
                                {"httpCode", response_.StatusCode},
                                {"requestId", err.Get("RequestId")},
                                {"hostId", err.Get("HostId")},
                            }},
                        });
                    }
                    respMap = AlibabaCloud.TeaXML.Client.ParseXml(bodyStr, null);
                    return TeaConverter.merge<object>
                    (
                        respMap
                    );
                }
                catch (Exception e)
                {
                    if (TeaCore.IsRetryable(e))
                    {
                        _lastException = e;
                        continue;
                    }
                    throw e;
                }
            }

            throw new TeaUnretryableException(_lastRequest, _lastException);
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
        /// <para>Cancels a translation task that is currently running.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing description</em>*
        /// After the task is successfully canceled, the Credits frozen for this translation task will be fully refunded to your account.
        /// <b>Before you begin</b></para>
        /// <list type="bullet">
        /// <item><description>This operation only supports canceling translation tasks that are in the processing state. Tasks that are completed or failed cannot be canceled.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelTranslationTaskResponse
        /// </returns>
        public CancelTranslationTaskResponse CancelTranslationTaskWithOptions(CancelTranslationTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelTranslationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a translation task that is currently running.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing description</em>*
        /// After the task is successfully canceled, the Credits frozen for this translation task will be fully refunded to your account.
        /// <b>Before you begin</b></para>
        /// <list type="bullet">
        /// <item><description>This operation only supports canceling translation tasks that are in the processing state. Tasks that are completed or failed cannot be canceled.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelTranslationTaskResponse
        /// </returns>
        public async Task<CancelTranslationTaskResponse> CancelTranslationTaskWithOptionsAsync(CancelTranslationTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelTranslationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a translation task that is currently running.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing description</em>*
        /// After the task is successfully canceled, the Credits frozen for this translation task will be fully refunded to your account.
        /// <b>Before you begin</b></para>
        /// <list type="bullet">
        /// <item><description>This operation only supports canceling translation tasks that are in the processing state. Tasks that are completed or failed cannot be canceled.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelTranslationTaskResponse
        /// </returns>
        public CancelTranslationTaskResponse CancelTranslationTask(CancelTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelTranslationTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a translation task that is currently running.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing description</em>*
        /// After the task is successfully canceled, the Credits frozen for this translation task will be fully refunded to your account.
        /// <b>Before you begin</b></para>
        /// <list type="bullet">
        /// <item><description>This operation only supports canceling translation tasks that are in the processing state. Tasks that are completed or failed cannot be canceled.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelTranslationTaskResponse
        /// </returns>
        public async Task<CancelTranslationTaskResponse> CancelTranslationTaskAsync(CancelTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelTranslationTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the original file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOriginalFileUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOriginalFileUrlResponse
        /// </returns>
        public GetOriginalFileUrlResponse GetOriginalFileUrlWithOptions(GetOriginalFileUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOriginalFileUrl",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOriginalFileUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the original file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOriginalFileUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOriginalFileUrlResponse
        /// </returns>
        public async Task<GetOriginalFileUrlResponse> GetOriginalFileUrlWithOptionsAsync(GetOriginalFileUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOriginalFileUrl",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOriginalFileUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the original file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOriginalFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOriginalFileUrlResponse
        /// </returns>
        public GetOriginalFileUrlResponse GetOriginalFileUrl(GetOriginalFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetOriginalFileUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the original file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOriginalFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOriginalFileUrlResponse
        /// </returns>
        public async Task<GetOriginalFileUrlResponse> GetOriginalFileUrlAsync(GetOriginalFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetOriginalFileUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the upload credentials for user-provided subtitles of a video task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubtitleUploadCredentialRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubtitleUploadCredentialResponse
        /// </returns>
        public GetSubtitleUploadCredentialResponse GetSubtitleUploadCredentialWithOptions(GetSubtitleUploadCredentialRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubtitleUploadCredential",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubtitleUploadCredentialResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the upload credentials for user-provided subtitles of a video task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubtitleUploadCredentialRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubtitleUploadCredentialResponse
        /// </returns>
        public async Task<GetSubtitleUploadCredentialResponse> GetSubtitleUploadCredentialWithOptionsAsync(GetSubtitleUploadCredentialRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubtitleUploadCredential",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubtitleUploadCredentialResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the upload credentials for user-provided subtitles of a video task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubtitleUploadCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubtitleUploadCredentialResponse
        /// </returns>
        public GetSubtitleUploadCredentialResponse GetSubtitleUploadCredential(GetSubtitleUploadCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSubtitleUploadCredentialWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the upload credentials for user-provided subtitles of a video task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubtitleUploadCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubtitleUploadCredentialResponse
        /// </returns>
        public async Task<GetSubtitleUploadCredentialResponse> GetSubtitleUploadCredentialAsync(GetSubtitleUploadCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSubtitleUploadCredentialWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the translated file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslatedFileUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTranslatedFileUrlResponse
        /// </returns>
        public GetTranslatedFileUrlResponse GetTranslatedFileUrlWithOptions(GetTranslatedFileUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTranslatedFileUrl",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTranslatedFileUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the translated file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslatedFileUrlRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTranslatedFileUrlResponse
        /// </returns>
        public async Task<GetTranslatedFileUrlResponse> GetTranslatedFileUrlWithOptionsAsync(GetTranslatedFileUrlRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTranslatedFileUrl",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTranslatedFileUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the translated file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslatedFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTranslatedFileUrlResponse
        /// </returns>
        public GetTranslatedFileUrlResponse GetTranslatedFileUrl(GetTranslatedFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTranslatedFileUrlWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download URL of the translated file for a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslatedFileUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTranslatedFileUrlResponse
        /// </returns>
        public async Task<GetTranslatedFileUrlResponse> GetTranslatedFileUrlAsync(GetTranslatedFileUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTranslatedFileUrlWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTranslationTaskResponse
        /// </returns>
        public GetTranslationTaskResponse GetTranslationTaskWithOptions(GetTranslationTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTranslationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTranslationTaskResponse
        /// </returns>
        public async Task<GetTranslationTaskResponse> GetTranslationTaskWithOptionsAsync(GetTranslationTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTranslationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTranslationTaskResponse
        /// </returns>
        public GetTranslationTaskResponse GetTranslationTask(GetTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTranslationTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a translation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTranslationTaskResponse
        /// </returns>
        public async Task<GetTranslationTaskResponse> GetTranslationTaskAsync(GetTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTranslationTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of translation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTranslationTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTranslationTasksResponse
        /// </returns>
        public ListTranslationTasksResponse ListTranslationTasksWithOptions(ListTranslationTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OriginalFileName))
            {
                query["OriginalFileName"] = request.OriginalFileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceLanguage))
            {
                query["SourceLanguage"] = request.SourceLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetLanguage))
            {
                query["TargetLanguage"] = request.TargetLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseNewCommercialFlow))
            {
                query["UseNewCommercialFlow"] = request.UseNewCommercialFlow;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTranslationTasks",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTranslationTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of translation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTranslationTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTranslationTasksResponse
        /// </returns>
        public async Task<ListTranslationTasksResponse> ListTranslationTasksWithOptionsAsync(ListTranslationTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OriginalFileName))
            {
                query["OriginalFileName"] = request.OriginalFileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceLanguage))
            {
                query["SourceLanguage"] = request.SourceLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetLanguage))
            {
                query["TargetLanguage"] = request.TargetLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseNewCommercialFlow))
            {
                query["UseNewCommercialFlow"] = request.UseNewCommercialFlow;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTranslationTasks",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTranslationTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of translation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTranslationTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTranslationTasksResponse
        /// </returns>
        public ListTranslationTasksResponse ListTranslationTasks(ListTranslationTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTranslationTasksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of translation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTranslationTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTranslationTasksResponse
        /// </returns>
        public async Task<ListTranslationTasksResponse> ListTranslationTasksAsync(ListTranslationTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTranslationTasksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a translation task. You can pass TaskId to submit a new translation task, or pass BaseTaskId to resubmit a historical task for translation. After a successful submission, the translation task ID and the current task status are returned. You can use the task ID to call subsequent operations to query the translation progress and results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing</em>*
        /// This operation consumes credits. Before you submit a translation task, make sure that your account has a sufficient credit balance. After you call <c>UploadTranslationFile</c>, you can check the <c>CreditsAvailable</c> field in the response to confirm whether the current balance meets the requirements of the translation task. For billing details, refer to the <c>CreditBreakdown</c> field.
        /// <b>Task submission</b></para>
        /// <list type="bullet">
        /// <item><description>To submit a new translation task, pass the <c>TaskId</c> returned by the <c>UploadTranslationFile</c> operation.</description></item>
        /// <item><description>To resubmit a historical task for translation, pass the ID of a previously submitted translation task, which is <c>BaseTaskId</c>.</description></item>
        /// <item><description>You must pass either <c>TaskId</c> or <c>BaseTaskId</c>. You cannot pass both at the same time.
        /// <b>Precautions</b></description></item>
        /// <item><description>The <c>Style</c> parameter takes effect only when the file to be translated is a PPT file. This parameter does not take effect for files in other formats.</description></item>
        /// <item><description>For a new task, you can obtain the list of available fonts from the <c>Fonts</c> field in the response of <c>UploadTranslationFile</c>. For a historical task that is resubmitted for translation, you can obtain the list of available fonts by calling the <c>GetTranslationTask</c> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitTranslationTaskResponse
        /// </returns>
        public SubmitTranslationTaskResponse SubmitTranslationTaskWithOptions(SubmitTranslationTaskRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitTranslationTaskShrinkRequest request = new SubmitTranslationTaskShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Config))
            {
                request.ConfigShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Config, "Config", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CustomTerms))
            {
                request.CustomTermsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CustomTerms, "CustomTerms", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomTermsShrink))
            {
                query["CustomTerms"] = request.CustomTermsShrink;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BaseTaskId))
            {
                body["BaseTaskId"] = request.BaseTaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConfigShrink))
            {
                body["Config"] = request.ConfigShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseNewCommercialFlow))
            {
                body["UseNewCommercialFlow"] = request.UseNewCommercialFlow;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitTranslationTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a translation task. You can pass TaskId to submit a new translation task, or pass BaseTaskId to resubmit a historical task for translation. After a successful submission, the translation task ID and the current task status are returned. You can use the task ID to call subsequent operations to query the translation progress and results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing</em>*
        /// This operation consumes credits. Before you submit a translation task, make sure that your account has a sufficient credit balance. After you call <c>UploadTranslationFile</c>, you can check the <c>CreditsAvailable</c> field in the response to confirm whether the current balance meets the requirements of the translation task. For billing details, refer to the <c>CreditBreakdown</c> field.
        /// <b>Task submission</b></para>
        /// <list type="bullet">
        /// <item><description>To submit a new translation task, pass the <c>TaskId</c> returned by the <c>UploadTranslationFile</c> operation.</description></item>
        /// <item><description>To resubmit a historical task for translation, pass the ID of a previously submitted translation task, which is <c>BaseTaskId</c>.</description></item>
        /// <item><description>You must pass either <c>TaskId</c> or <c>BaseTaskId</c>. You cannot pass both at the same time.
        /// <b>Precautions</b></description></item>
        /// <item><description>The <c>Style</c> parameter takes effect only when the file to be translated is a PPT file. This parameter does not take effect for files in other formats.</description></item>
        /// <item><description>For a new task, you can obtain the list of available fonts from the <c>Fonts</c> field in the response of <c>UploadTranslationFile</c>. For a historical task that is resubmitted for translation, you can obtain the list of available fonts by calling the <c>GetTranslationTask</c> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitTranslationTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitTranslationTaskResponse
        /// </returns>
        public async Task<SubmitTranslationTaskResponse> SubmitTranslationTaskWithOptionsAsync(SubmitTranslationTaskRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitTranslationTaskShrinkRequest request = new SubmitTranslationTaskShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Config))
            {
                request.ConfigShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Config, "Config", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CustomTerms))
            {
                request.CustomTermsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CustomTerms, "CustomTerms", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomTermsShrink))
            {
                query["CustomTerms"] = request.CustomTermsShrink;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BaseTaskId))
            {
                body["BaseTaskId"] = request.BaseTaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConfigShrink))
            {
                body["Config"] = request.ConfigShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                body["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseNewCommercialFlow))
            {
                body["UseNewCommercialFlow"] = request.UseNewCommercialFlow;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitTranslationTask",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitTranslationTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a translation task. You can pass TaskId to submit a new translation task, or pass BaseTaskId to resubmit a historical task for translation. After a successful submission, the translation task ID and the current task status are returned. You can use the task ID to call subsequent operations to query the translation progress and results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing</em>*
        /// This operation consumes credits. Before you submit a translation task, make sure that your account has a sufficient credit balance. After you call <c>UploadTranslationFile</c>, you can check the <c>CreditsAvailable</c> field in the response to confirm whether the current balance meets the requirements of the translation task. For billing details, refer to the <c>CreditBreakdown</c> field.
        /// <b>Task submission</b></para>
        /// <list type="bullet">
        /// <item><description>To submit a new translation task, pass the <c>TaskId</c> returned by the <c>UploadTranslationFile</c> operation.</description></item>
        /// <item><description>To resubmit a historical task for translation, pass the ID of a previously submitted translation task, which is <c>BaseTaskId</c>.</description></item>
        /// <item><description>You must pass either <c>TaskId</c> or <c>BaseTaskId</c>. You cannot pass both at the same time.
        /// <b>Precautions</b></description></item>
        /// <item><description>The <c>Style</c> parameter takes effect only when the file to be translated is a PPT file. This parameter does not take effect for files in other formats.</description></item>
        /// <item><description>For a new task, you can obtain the list of available fonts from the <c>Fonts</c> field in the response of <c>UploadTranslationFile</c>. For a historical task that is resubmitted for translation, you can obtain the list of available fonts by calling the <c>GetTranslationTask</c> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitTranslationTaskResponse
        /// </returns>
        public SubmitTranslationTaskResponse SubmitTranslationTask(SubmitTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitTranslationTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a translation task. You can pass TaskId to submit a new translation task, or pass BaseTaskId to resubmit a historical task for translation. After a successful submission, the translation task ID and the current task status are returned. You can use the task ID to call subsequent operations to query the translation progress and results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Billing</em>*
        /// This operation consumes credits. Before you submit a translation task, make sure that your account has a sufficient credit balance. After you call <c>UploadTranslationFile</c>, you can check the <c>CreditsAvailable</c> field in the response to confirm whether the current balance meets the requirements of the translation task. For billing details, refer to the <c>CreditBreakdown</c> field.
        /// <b>Task submission</b></para>
        /// <list type="bullet">
        /// <item><description>To submit a new translation task, pass the <c>TaskId</c> returned by the <c>UploadTranslationFile</c> operation.</description></item>
        /// <item><description>To resubmit a historical task for translation, pass the ID of a previously submitted translation task, which is <c>BaseTaskId</c>.</description></item>
        /// <item><description>You must pass either <c>TaskId</c> or <c>BaseTaskId</c>. You cannot pass both at the same time.
        /// <b>Precautions</b></description></item>
        /// <item><description>The <c>Style</c> parameter takes effect only when the file to be translated is a PPT file. This parameter does not take effect for files in other formats.</description></item>
        /// <item><description>For a new task, you can obtain the list of available fonts from the <c>Fonts</c> field in the response of <c>UploadTranslationFile</c>. For a historical task that is resubmitted for translation, you can obtain the list of available fonts by calling the <c>GetTranslationTask</c> operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitTranslationTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitTranslationTaskResponse
        /// </returns>
        public async Task<SubmitTranslationTaskResponse> SubmitTranslationTaskAsync(SubmitTranslationTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitTranslationTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads a document, parses document-related information, and generates a translation task. After a successful upload, the task ID and document parsing results are returned, including word count, page count, estimated Credits consumption, estimated translation time, detected language type, and font list. The system also performs sensitive information detection on the uploaded document, and you can decide whether to proceed with submitting the translation task based on the detection results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This operation only involves document upload and information estimation. <b>No fees are incurred.</b> Credits consumption starts only after you <b>officially submit the translation</b> task.
        /// <b>Language detection</b>
        /// The system automatically detects the language type of the uploaded document. Currently, Chinese is supported.
        /// <b>Sensitive information detection</b>
        /// The system performs sensitive information detection on the uploaded document. If sensitive information is detected, the <c>SensitiveDetected</c> field in the response is set to <c>true</c>, and the <c>SensitiveTags</c> field returns the list of matched keywords.</description></item>
        /// <item><description>You can decide whether to proceed with submitting the translation task based on your actual needs.</description></item>
        /// <item><description>If the translation quality setting is set to ultimate mode when you submit the task, the system automatically switches the <b>portions containing sensitive information</b> to auto mode.
        /// <b>Notes</b></description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Make sure the uploaded document format is supported by the system. Otherwise, parsing may fail.</description></item>
        /// <item><description>The <c>EstimatedCostCredits</c> value in the response is the estimated Credits consumption. The actual consumption is based on the settlement after the translation task is officially submitted.</description></item>
        /// <item><description>The <c>EstimatedTime</c> value in the response is the estimated translation duration in milliseconds. The actual translation duration may vary depending on document complexity.</description></item>
        /// <item><description>The <c>Fonts</c> field in the response contains the languages that support font modification and the corresponding font lists. You can select an appropriate font based on the target language.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadTranslationFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UploadTranslationFileResponse
        /// </returns>
        public UploadTranslationFileResponse UploadTranslationFileWithOptions(UploadTranslationFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.File))
            {
                query["File"] = request.File;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UploadTranslationFile",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UploadTranslationFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads a document, parses document-related information, and generates a translation task. After a successful upload, the task ID and document parsing results are returned, including word count, page count, estimated Credits consumption, estimated translation time, detected language type, and font list. The system also performs sensitive information detection on the uploaded document, and you can decide whether to proceed with submitting the translation task based on the detection results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This operation only involves document upload and information estimation. <b>No fees are incurred.</b> Credits consumption starts only after you <b>officially submit the translation</b> task.
        /// <b>Language detection</b>
        /// The system automatically detects the language type of the uploaded document. Currently, Chinese is supported.
        /// <b>Sensitive information detection</b>
        /// The system performs sensitive information detection on the uploaded document. If sensitive information is detected, the <c>SensitiveDetected</c> field in the response is set to <c>true</c>, and the <c>SensitiveTags</c> field returns the list of matched keywords.</description></item>
        /// <item><description>You can decide whether to proceed with submitting the translation task based on your actual needs.</description></item>
        /// <item><description>If the translation quality setting is set to ultimate mode when you submit the task, the system automatically switches the <b>portions containing sensitive information</b> to auto mode.
        /// <b>Notes</b></description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Make sure the uploaded document format is supported by the system. Otherwise, parsing may fail.</description></item>
        /// <item><description>The <c>EstimatedCostCredits</c> value in the response is the estimated Credits consumption. The actual consumption is based on the settlement after the translation task is officially submitted.</description></item>
        /// <item><description>The <c>EstimatedTime</c> value in the response is the estimated translation duration in milliseconds. The actual translation duration may vary depending on document complexity.</description></item>
        /// <item><description>The <c>Fonts</c> field in the response contains the languages that support font modification and the corresponding font lists. You can select an appropriate font based on the target language.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadTranslationFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UploadTranslationFileResponse
        /// </returns>
        public async Task<UploadTranslationFileResponse> UploadTranslationFileWithOptionsAsync(UploadTranslationFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.APIKey))
            {
                query["APIKey"] = request.APIKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.File))
            {
                query["File"] = request.File;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UploadTranslationFile",
                Version = "2026-06-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UploadTranslationFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads a document, parses document-related information, and generates a translation task. After a successful upload, the task ID and document parsing results are returned, including word count, page count, estimated Credits consumption, estimated translation time, detected language type, and font list. The system also performs sensitive information detection on the uploaded document, and you can decide whether to proceed with submitting the translation task based on the detection results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This operation only involves document upload and information estimation. <b>No fees are incurred.</b> Credits consumption starts only after you <b>officially submit the translation</b> task.
        /// <b>Language detection</b>
        /// The system automatically detects the language type of the uploaded document. Currently, Chinese is supported.
        /// <b>Sensitive information detection</b>
        /// The system performs sensitive information detection on the uploaded document. If sensitive information is detected, the <c>SensitiveDetected</c> field in the response is set to <c>true</c>, and the <c>SensitiveTags</c> field returns the list of matched keywords.</description></item>
        /// <item><description>You can decide whether to proceed with submitting the translation task based on your actual needs.</description></item>
        /// <item><description>If the translation quality setting is set to ultimate mode when you submit the task, the system automatically switches the <b>portions containing sensitive information</b> to auto mode.
        /// <b>Notes</b></description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Make sure the uploaded document format is supported by the system. Otherwise, parsing may fail.</description></item>
        /// <item><description>The <c>EstimatedCostCredits</c> value in the response is the estimated Credits consumption. The actual consumption is based on the settlement after the translation task is officially submitted.</description></item>
        /// <item><description>The <c>EstimatedTime</c> value in the response is the estimated translation duration in milliseconds. The actual translation duration may vary depending on document complexity.</description></item>
        /// <item><description>The <c>Fonts</c> field in the response contains the languages that support font modification and the corresponding font lists. You can select an appropriate font based on the target language.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadTranslationFileRequest
        /// </param>
        /// 
        /// <returns>
        /// UploadTranslationFileResponse
        /// </returns>
        public UploadTranslationFileResponse UploadTranslationFile(UploadTranslationFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UploadTranslationFileWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads a document, parses document-related information, and generates a translation task. After a successful upload, the task ID and document parsing results are returned, including word count, page count, estimated Credits consumption, estimated translation time, detected language type, and font list. The system also performs sensitive information detection on the uploaded document, and you can decide whether to proceed with submitting the translation task based on the detection results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This operation only involves document upload and information estimation. <b>No fees are incurred.</b> Credits consumption starts only after you <b>officially submit the translation</b> task.
        /// <b>Language detection</b>
        /// The system automatically detects the language type of the uploaded document. Currently, Chinese is supported.
        /// <b>Sensitive information detection</b>
        /// The system performs sensitive information detection on the uploaded document. If sensitive information is detected, the <c>SensitiveDetected</c> field in the response is set to <c>true</c>, and the <c>SensitiveTags</c> field returns the list of matched keywords.</description></item>
        /// <item><description>You can decide whether to proceed with submitting the translation task based on your actual needs.</description></item>
        /// <item><description>If the translation quality setting is set to ultimate mode when you submit the task, the system automatically switches the <b>portions containing sensitive information</b> to auto mode.
        /// <b>Notes</b></description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Make sure the uploaded document format is supported by the system. Otherwise, parsing may fail.</description></item>
        /// <item><description>The <c>EstimatedCostCredits</c> value in the response is the estimated Credits consumption. The actual consumption is based on the settlement after the translation task is officially submitted.</description></item>
        /// <item><description>The <c>EstimatedTime</c> value in the response is the estimated translation duration in milliseconds. The actual translation duration may vary depending on document complexity.</description></item>
        /// <item><description>The <c>Fonts</c> field in the response contains the languages that support font modification and the corresponding font lists. You can select an appropriate font based on the target language.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UploadTranslationFileRequest
        /// </param>
        /// 
        /// <returns>
        /// UploadTranslationFileResponse
        /// </returns>
        public async Task<UploadTranslationFileResponse> UploadTranslationFileAsync(UploadTranslationFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UploadTranslationFileWithOptionsAsync(request, runtime);
        }

        public UploadTranslationFileResponse UploadTranslationFileAdvance(UploadTranslationFileAdvanceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            // Step 0: init client
            Aliyun.Credentials.Models.CredentialModel credentialModel = null;
            if (AlibabaCloud.TeaUtil.Common.IsUnset(_credential))
            {
                throw new TeaException(new Dictionary<string, string>
                {
                    {"code", "InvalidCredentials"},
                    {"message", "Please set up the credentials correctly. If you are setting them through environment variables, please ensure that ALIBABA_CLOUD_ACCESS_KEY_ID and ALIBABA_CLOUD_ACCESS_KEY_SECRET are set correctly. See https://help.aliyun.com/zh/sdk/developer-reference/configure-the-alibaba-cloud-accesskey-environment-variable-on-linux-macos-and-windows-systems for more details."},
                });
            }
            credentialModel = this._credential.GetCredential();
            string accessKeyId = credentialModel.AccessKeyId;
            string accessKeySecret = credentialModel.AccessKeySecret;
            string securityToken = credentialModel.SecurityToken;
            string credentialType = credentialModel.Type;
            string openPlatformEndpoint = _openPlatformEndpoint;
            if (AlibabaCloud.TeaUtil.Common.Empty(openPlatformEndpoint))
            {
                openPlatformEndpoint = "openplatform.aliyuncs.com";
            }
            if (AlibabaCloud.TeaUtil.Common.IsUnset(credentialType))
            {
                credentialType = "access_key";
            }
            AlibabaCloud.OpenApiClient.Models.Config authConfig = new AlibabaCloud.OpenApiClient.Models.Config
            {
                AccessKeyId = accessKeyId,
                AccessKeySecret = accessKeySecret,
                SecurityToken = securityToken,
                Type = credentialType,
                Endpoint = openPlatformEndpoint,
                Protocol = _protocol,
                RegionId = _regionId,
            };
            AlibabaCloud.OpenApiClient.Client authClient = new AlibabaCloud.OpenApiClient.Client(authConfig);
            Dictionary<string, string> authRequest = new Dictionary<string, string>
            {
                {"Product", "RealTranslationAgent"},
                {"RegionId", _regionId},
            };
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest authReq = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(authRequest),
            };
            AlibabaCloud.OpenApiClient.Models.Params authParams = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AuthorizeFileUpload",
                Version = "2019-12-19",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "GET",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            Dictionary<string, object> authResponse = new Dictionary<string, object>(){};
            AlibabaCloud.SDK.TeaFileform.Models.FileField fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField();
            Dictionary<string, object> ossHeader = new Dictionary<string, object>(){};
            Dictionary<string, object> tmpBody = new Dictionary<string, object>(){};
            bool? useAccelerate = false;
            Dictionary<string, string> authResponseBody = new Dictionary<string, string>(){};
            UploadTranslationFileRequest uploadTranslationFileReq = new UploadTranslationFileRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(request, uploadTranslationFileReq);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileObject))
            {
                object tmpResp0 = authClient.CallApi(authParams, authReq, runtime);
                authResponse = AlibabaCloud.TeaUtil.Common.AssertAsMap(tmpResp0);
                tmpBody = AlibabaCloud.TeaUtil.Common.AssertAsMap(authResponse.Get("body"));
                useAccelerate = AlibabaCloud.TeaUtil.Common.AssertAsBoolean(tmpBody.Get("UseAccelerate"));
                authResponseBody = AlibabaCloud.TeaUtil.Common.StringifyMapValue(tmpBody);
                fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField
                {
                    Filename = authResponseBody.Get("ObjectKey"),
                    Content = request.FileObject,
                    ContentType = "",
                };
                ossHeader = new Dictionary<string, object>
                {
                    {"host", authResponseBody.Get("Endpoint")},
                    {"OSSAccessKeyId", authResponseBody.Get("AccessKeyId")},
                    {"policy", authResponseBody.Get("EncodedPolicy")},
                    {"Signature", authResponseBody.Get("Signature")},
                    {"key", authResponseBody.Get("ObjectKey")},
                    {"file", fileObj},
                    {"success_action_status", "201"},
                };
                _uploadOSSObject(authResponseBody.Get("Bucket"), ossHeader, useAccelerate, runtime);
                uploadTranslationFileReq.File = "http://" + authResponseBody.Get("Bucket") + "." + authResponseBody.Get("Endpoint") + "/" + authResponseBody.Get("ObjectKey");
            }
            UploadTranslationFileResponse uploadTranslationFileResp = UploadTranslationFileWithOptions(uploadTranslationFileReq, runtime);
            return uploadTranslationFileResp;
        }

        public async Task<UploadTranslationFileResponse> UploadTranslationFileAdvanceAsync(UploadTranslationFileAdvanceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            // Step 0: init client
            Aliyun.Credentials.Models.CredentialModel credentialModel = null;
            if (AlibabaCloud.TeaUtil.Common.IsUnset(_credential))
            {
                throw new TeaException(new Dictionary<string, string>
                {
                    {"code", "InvalidCredentials"},
                    {"message", "Please set up the credentials correctly. If you are setting them through environment variables, please ensure that ALIBABA_CLOUD_ACCESS_KEY_ID and ALIBABA_CLOUD_ACCESS_KEY_SECRET are set correctly. See https://help.aliyun.com/zh/sdk/developer-reference/configure-the-alibaba-cloud-accesskey-environment-variable-on-linux-macos-and-windows-systems for more details."},
                });
            }
            credentialModel = await this._credential.GetCredentialAsync();
            string accessKeyId = credentialModel.AccessKeyId;
            string accessKeySecret = credentialModel.AccessKeySecret;
            string securityToken = credentialModel.SecurityToken;
            string credentialType = credentialModel.Type;
            string openPlatformEndpoint = _openPlatformEndpoint;
            if (AlibabaCloud.TeaUtil.Common.Empty(openPlatformEndpoint))
            {
                openPlatformEndpoint = "openplatform.aliyuncs.com";
            }
            if (AlibabaCloud.TeaUtil.Common.IsUnset(credentialType))
            {
                credentialType = "access_key";
            }
            AlibabaCloud.OpenApiClient.Models.Config authConfig = new AlibabaCloud.OpenApiClient.Models.Config
            {
                AccessKeyId = accessKeyId,
                AccessKeySecret = accessKeySecret,
                SecurityToken = securityToken,
                Type = credentialType,
                Endpoint = openPlatformEndpoint,
                Protocol = _protocol,
                RegionId = _regionId,
            };
            AlibabaCloud.OpenApiClient.Client authClient = new AlibabaCloud.OpenApiClient.Client(authConfig);
            Dictionary<string, string> authRequest = new Dictionary<string, string>
            {
                {"Product", "RealTranslationAgent"},
                {"RegionId", _regionId},
            };
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest authReq = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(authRequest),
            };
            AlibabaCloud.OpenApiClient.Models.Params authParams = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AuthorizeFileUpload",
                Version = "2019-12-19",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "GET",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            Dictionary<string, object> authResponse = new Dictionary<string, object>(){};
            AlibabaCloud.SDK.TeaFileform.Models.FileField fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField();
            Dictionary<string, object> ossHeader = new Dictionary<string, object>(){};
            Dictionary<string, object> tmpBody = new Dictionary<string, object>(){};
            bool? useAccelerate = false;
            Dictionary<string, string> authResponseBody = new Dictionary<string, string>(){};
            UploadTranslationFileRequest uploadTranslationFileReq = new UploadTranslationFileRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(request, uploadTranslationFileReq);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileObject))
            {
                object tmpResp0 = await authClient.CallApiAsync(authParams, authReq, runtime);
                authResponse = AlibabaCloud.TeaUtil.Common.AssertAsMap(tmpResp0);
                tmpBody = AlibabaCloud.TeaUtil.Common.AssertAsMap(authResponse.Get("body"));
                useAccelerate = AlibabaCloud.TeaUtil.Common.AssertAsBoolean(tmpBody.Get("UseAccelerate"));
                authResponseBody = AlibabaCloud.TeaUtil.Common.StringifyMapValue(tmpBody);
                fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField
                {
                    Filename = authResponseBody.Get("ObjectKey"),
                    Content = request.FileObject,
                    ContentType = "",
                };
                ossHeader = new Dictionary<string, object>
                {
                    {"host", authResponseBody.Get("Endpoint")},
                    {"OSSAccessKeyId", authResponseBody.Get("AccessKeyId")},
                    {"policy", authResponseBody.Get("EncodedPolicy")},
                    {"Signature", authResponseBody.Get("Signature")},
                    {"key", authResponseBody.Get("ObjectKey")},
                    {"file", fileObj},
                    {"success_action_status", "201"},
                };
                await _uploadOSSObjectAsync(authResponseBody.Get("Bucket"), ossHeader, useAccelerate, runtime);
                uploadTranslationFileReq.File = "http://" + authResponseBody.Get("Bucket") + "." + authResponseBody.Get("Endpoint") + "/" + authResponseBody.Get("ObjectKey");
            }
            UploadTranslationFileResponse uploadTranslationFileResp = await UploadTranslationFileWithOptionsAsync(uploadTranslationFileReq, runtime);
            return uploadTranslationFileResp;
        }

        public Dictionary<string, object> _uploadOSSObject(string bucketName, Dictionary<string, object> data, bool? useAccelerate, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            string ossPrivateUrl = GetOSSPrivateUrl(runtime);
            if (!AlibabaCloud.TeaUtil.Common.Empty(ossPrivateUrl))
            {
                return PostOSSObjectWithURL(ossPrivateUrl, bucketName, data, runtime);
            }
            Dictionary<string, object> form = AlibabaCloud.TeaUtil.Common.AssertAsMap(data);
            form["host"] = AlibabaCloud.OpenApiUtil.Client.GetEndpoint(AlibabaCloud.TeaUtil.Common.AssertAsString(form.Get("host")), useAccelerate, _endpointType);
            return _postOSSObject(bucketName, form, runtime);
        }

        public async Task<Dictionary<string, object>> _uploadOSSObjectAsync(string bucketName, Dictionary<string, object> data, bool? useAccelerate, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            string ossPrivateUrl = GetOSSPrivateUrl(runtime);
            if (!AlibabaCloud.TeaUtil.Common.Empty(ossPrivateUrl))
            {
                return await PostOSSObjectWithURLAsync(ossPrivateUrl, bucketName, data, runtime);
            }
            Dictionary<string, object> form = AlibabaCloud.TeaUtil.Common.AssertAsMap(data);
            form["host"] = AlibabaCloud.OpenApiUtil.Client.GetEndpoint(AlibabaCloud.TeaUtil.Common.AssertAsString(form.Get("host")), useAccelerate, _endpointType);
            return await _postOSSObjectAsync(bucketName, form, runtime);
        }

    }
}
