// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.DtsAI20260401.Models;

namespace AlibabaCloud.SDK.DtsAI20260401
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "DtsAI";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("dtsai", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Grants authorization for clients to upload files directly to the specified bucket and object key, and then use the object URL as OssFileUrl to create a parsing task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AuthorizeFileUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AuthorizeFileUploadResponse
        /// </returns>
        public AuthorizeFileUploadResponse AuthorizeFileUploadWithOptions(AuthorizeFileUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BatchSize))
            {
                query["BatchSize"] = request.BatchSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileFormat))
            {
                query["FileFormat"] = request.FileFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AuthorizeFileUpload",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AuthorizeFileUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Grants authorization for clients to upload files directly to the specified bucket and object key, and then use the object URL as OssFileUrl to create a parsing task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AuthorizeFileUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AuthorizeFileUploadResponse
        /// </returns>
        public async Task<AuthorizeFileUploadResponse> AuthorizeFileUploadWithOptionsAsync(AuthorizeFileUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BatchSize))
            {
                query["BatchSize"] = request.BatchSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileFormat))
            {
                query["FileFormat"] = request.FileFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AuthorizeFileUpload",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AuthorizeFileUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Grants authorization for clients to upload files directly to the specified bucket and object key, and then use the object URL as OssFileUrl to create a parsing task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AuthorizeFileUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// AuthorizeFileUploadResponse
        /// </returns>
        public AuthorizeFileUploadResponse AuthorizeFileUpload(AuthorizeFileUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AuthorizeFileUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Grants authorization for clients to upload files directly to the specified bucket and object key, and then use the object URL as OssFileUrl to create a parsing task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AuthorizeFileUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// AuthorizeFileUploadResponse
        /// </returns>
        public async Task<AuthorizeFileUploadResponse> AuthorizeFileUploadAsync(AuthorizeFileUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AuthorizeFileUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateDocParserJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDocParserJobResponse
        /// </returns>
        public CreateDocParserJobResponse CreateDocParserJobWithOptions(CreateDocParserJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateDocParserJobShrinkRequest request = new CreateDocParserJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsrLanguage))
            {
                query["AsrLanguage"] = request.AsrLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AudioClipOutput))
            {
                query["AudioClipOutput"] = request.AudioClipOutput;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AudioWindowSeconds))
            {
                query["AudioWindowSeconds"] = request.AudioWindowSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChunkSummary))
            {
                query["ChunkSummary"] = request.ChunkSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DocumentStructure))
            {
                query["DocumentStructure"] = request.DocumentStructure;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileFormat))
            {
                query["FileFormat"] = request.FileFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrameOutput))
            {
                query["FrameOutput"] = request.FrameOutput;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GlobalSummary))
            {
                query["GlobalSummary"] = request.GlobalSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageMode))
            {
                query["ImageMode"] = request.ImageMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUnderstanding))
            {
                query["ImageUnderstanding"] = request.ImageUnderstanding;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaChunkIntervalSeconds))
            {
                query["MediaChunkIntervalSeconds"] = request.MediaChunkIntervalSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaChunkStrategy))
            {
                query["MediaChunkStrategy"] = request.MediaChunkStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaFramesPerMinute))
            {
                query["MediaFramesPerMinute"] = request.MediaFramesPerMinute;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMaxFrameBudget))
            {
                query["MediaMaxFrameBudget"] = request.MediaMaxFrameBudget;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMinFrameBudget))
            {
                query["MediaMinFrameBudget"] = request.MediaMinFrameBudget;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssFileUrl))
            {
                query["OssFileUrl"] = request.OssFileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputFormat))
            {
                query["OutputFormat"] = request.OutputFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParseScene))
            {
                query["ParseScene"] = request.ParseScene;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResponseMode))
            {
                query["ResponseMode"] = request.ResponseMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultType))
            {
                query["ResultType"] = request.ResultType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableFormat))
            {
                query["TableFormat"] = request.TableFormat;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDocParserJob",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDocParserJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateDocParserJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDocParserJobResponse
        /// </returns>
        public async Task<CreateDocParserJobResponse> CreateDocParserJobWithOptionsAsync(CreateDocParserJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateDocParserJobShrinkRequest request = new CreateDocParserJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsrLanguage))
            {
                query["AsrLanguage"] = request.AsrLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AudioClipOutput))
            {
                query["AudioClipOutput"] = request.AudioClipOutput;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AudioWindowSeconds))
            {
                query["AudioWindowSeconds"] = request.AudioWindowSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChunkSummary))
            {
                query["ChunkSummary"] = request.ChunkSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DocumentStructure))
            {
                query["DocumentStructure"] = request.DocumentStructure;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileFormat))
            {
                query["FileFormat"] = request.FileFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FrameOutput))
            {
                query["FrameOutput"] = request.FrameOutput;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GlobalSummary))
            {
                query["GlobalSummary"] = request.GlobalSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageMode))
            {
                query["ImageMode"] = request.ImageMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUnderstanding))
            {
                query["ImageUnderstanding"] = request.ImageUnderstanding;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaChunkIntervalSeconds))
            {
                query["MediaChunkIntervalSeconds"] = request.MediaChunkIntervalSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaChunkStrategy))
            {
                query["MediaChunkStrategy"] = request.MediaChunkStrategy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaFramesPerMinute))
            {
                query["MediaFramesPerMinute"] = request.MediaFramesPerMinute;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMaxFrameBudget))
            {
                query["MediaMaxFrameBudget"] = request.MediaMaxFrameBudget;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMinFrameBudget))
            {
                query["MediaMinFrameBudget"] = request.MediaMinFrameBudget;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssFileUrl))
            {
                query["OssFileUrl"] = request.OssFileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputFormat))
            {
                query["OutputFormat"] = request.OutputFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParseScene))
            {
                query["ParseScene"] = request.ParseScene;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResponseMode))
            {
                query["ResponseMode"] = request.ResponseMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultType))
            {
                query["ResultType"] = request.ResultType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableFormat))
            {
                query["TableFormat"] = request.TableFormat;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDocParserJob",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDocParserJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDocParserJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDocParserJobResponse
        /// </returns>
        public CreateDocParserJobResponse CreateDocParserJob(CreateDocParserJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDocParserJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDocParserJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDocParserJobResponse
        /// </returns>
        public async Task<CreateDocParserJobResponse> CreateDocParserJobAsync(CreateDocParserJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDocParserJobWithOptionsAsync(request, runtime);
        }

        public CreateDocParserJobResponse CreateDocParserJobAdvance(CreateDocParserJobAdvanceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                {"Product", "DtsAI"},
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
            CreateDocParserJobRequest createDocParserJobReq = new CreateDocParserJobRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(request, createDocParserJobReq);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrlObject))
            {
                object tmpResp0 = authClient.CallApi(authParams, authReq, runtime);
                authResponse = AlibabaCloud.TeaUtil.Common.AssertAsMap(tmpResp0);
                tmpBody = AlibabaCloud.TeaUtil.Common.AssertAsMap(authResponse.Get("body"));
                useAccelerate = AlibabaCloud.TeaUtil.Common.AssertAsBoolean(tmpBody.Get("UseAccelerate"));
                authResponseBody = AlibabaCloud.TeaUtil.Common.StringifyMapValue(tmpBody);
                fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField
                {
                    Filename = authResponseBody.Get("ObjectKey"),
                    Content = request.FileUrlObject,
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
                createDocParserJobReq.FileUrl = "http://" + authResponseBody.Get("Bucket") + "." + authResponseBody.Get("Endpoint") + "/" + authResponseBody.Get("ObjectKey");
            }
            CreateDocParserJobResponse createDocParserJobResp = CreateDocParserJobWithOptions(createDocParserJobReq, runtime);
            return createDocParserJobResp;
        }

        public async Task<CreateDocParserJobResponse> CreateDocParserJobAdvanceAsync(CreateDocParserJobAdvanceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                {"Product", "DtsAI"},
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
            CreateDocParserJobRequest createDocParserJobReq = new CreateDocParserJobRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(request, createDocParserJobReq);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrlObject))
            {
                object tmpResp0 = await authClient.CallApiAsync(authParams, authReq, runtime);
                authResponse = AlibabaCloud.TeaUtil.Common.AssertAsMap(tmpResp0);
                tmpBody = AlibabaCloud.TeaUtil.Common.AssertAsMap(authResponse.Get("body"));
                useAccelerate = AlibabaCloud.TeaUtil.Common.AssertAsBoolean(tmpBody.Get("UseAccelerate"));
                authResponseBody = AlibabaCloud.TeaUtil.Common.StringifyMapValue(tmpBody);
                fileObj = new AlibabaCloud.SDK.TeaFileform.Models.FileField
                {
                    Filename = authResponseBody.Get("ObjectKey"),
                    Content = request.FileUrlObject,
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
                createDocParserJobReq.FileUrl = "http://" + authResponseBody.Get("Bucket") + "." + authResponseBody.Get("Endpoint") + "/" + authResponseBody.Get("ObjectKey");
            }
            CreateDocParserJobResponse createDocParserJobResp = await CreateDocParserJobWithOptionsAsync(createDocParserJobReq, runtime);
            return createDocParserJobResp;
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// <item><description>Call the DescribeDocParserJobResult operation to retrieve the parsing result of a document parsing task. Call this operation only after the DescribeDocParserJobStatus operation returns success for the Status parameter. The task result is retained for 72 hours and cannot be retrieved after it expires.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobResultResponse
        /// </returns>
        public DescribeDocParserJobResultResponse DescribeDocParserJobResultWithOptions(DescribeDocParserJobResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultType))
            {
                query["ResultType"] = request.ResultType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDocParserJobResult",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDocParserJobResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// <item><description>Call the DescribeDocParserJobResult operation to retrieve the parsing result of a document parsing task. Call this operation only after the DescribeDocParserJobStatus operation returns success for the Status parameter. The task result is retained for 72 hours and cannot be retrieved after it expires.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobResultResponse
        /// </returns>
        public async Task<DescribeDocParserJobResultResponse> DescribeDocParserJobResultWithOptionsAsync(DescribeDocParserJobResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultType))
            {
                query["ResultType"] = request.ResultType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDocParserJobResult",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDocParserJobResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// <item><description>Call the DescribeDocParserJobResult operation to retrieve the parsing result of a document parsing task. Call this operation only after the DescribeDocParserJobStatus operation returns success for the Status parameter. The task result is retained for 72 hours and cannot be retrieved after it expires.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobResultRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobResultResponse
        /// </returns>
        public DescribeDocParserJobResultResponse DescribeDocParserJobResult(DescribeDocParserJobResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDocParserJobResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only the China (Beijing) region is supported.</description></item>
        /// <item><description>Billing: Free to use during the public preview. No fees are charged.</description></item>
        /// <item><description>Call the DescribeDocParserJobResult operation to retrieve the parsing result of a document parsing task. Call this operation only after the DescribeDocParserJobStatus operation returns success for the Status parameter. The task result is retained for 72 hours and cannot be retrieved after it expires.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobResultRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobResultResponse
        /// </returns>
        public async Task<DescribeDocParserJobResultResponse> DescribeDocParserJobResultAsync(DescribeDocParserJobResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDocParserJobResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only China (Beijing) is supported.</description></item>
        /// <item><description>Billing: Free of charge during the public preview.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobStatusResponse
        /// </returns>
        public DescribeDocParserJobStatusResponse DescribeDocParserJobStatusWithOptions(DescribeDocParserJobStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDocParserJobStatus",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDocParserJobStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only China (Beijing) is supported.</description></item>
        /// <item><description>Billing: Free of charge during the public preview.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobStatusResponse
        /// </returns>
        public async Task<DescribeDocParserJobStatusResponse> DescribeDocParserJobStatusWithOptionsAsync(DescribeDocParserJobStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDocParserJobStatus",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDocParserJobStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only China (Beijing) is supported.</description></item>
        /// <item><description>Billing: Free of charge during the public preview.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobStatusResponse
        /// </returns>
        public DescribeDocParserJobStatusResponse DescribeDocParserJobStatus(DescribeDocParserJobStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDocParserJobStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of a document parsing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Only China (Beijing) is supported.</description></item>
        /// <item><description>Billing: Free of charge during the public preview.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDocParserJobStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDocParserJobStatusResponse
        /// </returns>
        public async Task<DescribeDocParserJobStatusResponse> DescribeDocParserJobStatusAsync(DescribeDocParserJobStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDocParserJobStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the content of a web page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supported regions are China (Beijing) (<c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: This feature is free of charge during the public preview.
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. There may be misinterpretations, omissions, or errors. </description></item>
        /// <item><description>The information returned by these two features is sourced from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must independently assess and assume the risks of using the results. Before using the results for decision-making, citation, external publication, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice or recommendations in legal, medical, financial, investment, or other professional fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// WebFetchRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// WebFetchResponse
        /// </returns>
        public WebFetchResponse WebFetchWithOptions(WebFetchRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            WebFetchShrinkRequest request = new WebFetchShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeScreenshot))
            {
                query["IncludeScreenshot"] = request.IncludeScreenshot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputFormat))
            {
                query["OutputFormat"] = request.OutputFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Url))
            {
                query["Url"] = request.Url;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "WebFetch",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<WebFetchResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the content of a web page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supported regions are China (Beijing) (<c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: This feature is free of charge during the public preview.
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. There may be misinterpretations, omissions, or errors. </description></item>
        /// <item><description>The information returned by these two features is sourced from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must independently assess and assume the risks of using the results. Before using the results for decision-making, citation, external publication, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice or recommendations in legal, medical, financial, investment, or other professional fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// WebFetchRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// WebFetchResponse
        /// </returns>
        public async Task<WebFetchResponse> WebFetchWithOptionsAsync(WebFetchRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            WebFetchShrinkRequest request = new WebFetchShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeScreenshot))
            {
                query["IncludeScreenshot"] = request.IncludeScreenshot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputFormat))
            {
                query["OutputFormat"] = request.OutputFormat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Url))
            {
                query["Url"] = request.Url;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "WebFetch",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<WebFetchResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the content of a web page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supported regions are China (Beijing) (<c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: This feature is free of charge during the public preview.
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. There may be misinterpretations, omissions, or errors. </description></item>
        /// <item><description>The information returned by these two features is sourced from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must independently assess and assume the risks of using the results. Before using the results for decision-making, citation, external publication, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice or recommendations in legal, medical, financial, investment, or other professional fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// WebFetchRequest
        /// </param>
        /// 
        /// <returns>
        /// WebFetchResponse
        /// </returns>
        public WebFetchResponse WebFetch(WebFetchRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return WebFetchWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the content of a web page.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supported regions are China (Beijing) (<c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: This feature is free of charge during the public preview.
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. There may be misinterpretations, omissions, or errors. </description></item>
        /// <item><description>The information returned by these two features is sourced from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must independently assess and assume the risks of using the results. Before using the results for decision-making, citation, external publication, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice or recommendations in legal, medical, financial, investment, or other professional fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// WebFetchRequest
        /// </param>
        /// 
        /// <returns>
        /// WebFetchResponse
        /// </returns>
        public async Task<WebFetchResponse> WebFetchAsync(WebFetchRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await WebFetchWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the web.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supports China North 2 (Beijing, <c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: Free during the public preview. No fees are charged.</description></item>
        /// <item><description>SLA: This feature is not covered by the DTS Service-Level Agreement (SLA).
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. Misunderstandings, omissions, or errors may occur. </description></item>
        /// <item><description>The information returned by both features originates from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must evaluate and bear the risks of using the results. Before using the results for decision-making, citation, public release, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice in legal, medical, financial, investment, or other fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// WebSearchRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// WebSearchResponse
        /// </returns>
        public WebSearchResponse WebSearchWithOptions(WebSearchRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            WebSearchShrinkRequest request = new WebSearchShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeOriginalUrl))
            {
                query["IncludeOriginalUrl"] = request.IncludeOriginalUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeScreenshot))
            {
                query["IncludeScreenshot"] = request.IncludeScreenshot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                query["Query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SearchEngine))
            {
                query["SearchEngine"] = request.SearchEngine;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UrlScopeDomains))
            {
                query["UrlScopeDomains"] = request.UrlScopeDomains;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UrlScopeMode))
            {
                query["UrlScopeMode"] = request.UrlScopeMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "WebSearch",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<WebSearchResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the web.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supports China North 2 (Beijing, <c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: Free during the public preview. No fees are charged.</description></item>
        /// <item><description>SLA: This feature is not covered by the DTS Service-Level Agreement (SLA).
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. Misunderstandings, omissions, or errors may occur. </description></item>
        /// <item><description>The information returned by both features originates from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must evaluate and bear the risks of using the results. Before using the results for decision-making, citation, public release, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice in legal, medical, financial, investment, or other fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// WebSearchRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// WebSearchResponse
        /// </returns>
        public async Task<WebSearchResponse> WebSearchWithOptionsAsync(WebSearchRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            WebSearchShrinkRequest request = new WebSearchShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Reserved))
            {
                request.ReservedShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Reserved, "Reserved", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentName))
            {
                query["AgentName"] = request.AgentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeOriginalUrl))
            {
                query["IncludeOriginalUrl"] = request.IncludeOriginalUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeScreenshot))
            {
                query["IncludeScreenshot"] = request.IncludeScreenshot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                query["Query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReservedShrink))
            {
                query["Reserved"] = request.ReservedShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SearchEngine))
            {
                query["SearchEngine"] = request.SearchEngine;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UrlScopeDomains))
            {
                query["UrlScopeDomains"] = request.UrlScopeDomains;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UrlScopeMode))
            {
                query["UrlScopeMode"] = request.UrlScopeMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "WebSearch",
                Version = "2026-04-01",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<WebSearchResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the web.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supports China North 2 (Beijing, <c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: Free during the public preview. No fees are charged.</description></item>
        /// <item><description>SLA: This feature is not covered by the DTS Service-Level Agreement (SLA).
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. Misunderstandings, omissions, or errors may occur. </description></item>
        /// <item><description>The information returned by both features originates from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must evaluate and bear the risks of using the results. Before using the results for decision-making, citation, public release, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice in legal, medical, financial, investment, or other fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// WebSearchRequest
        /// </param>
        /// 
        /// <returns>
        /// WebSearchResponse
        /// </returns>
        public WebSearchResponse WebSearch(WebSearchRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return WebSearchWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Searches the web.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>Region: Supports China North 2 (Beijing, <c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</description></item>
        /// <item><description>Billing: Free during the public preview. No fees are charged.</description></item>
        /// <item><description>SLA: This feature is not covered by the DTS Service-Level Agreement (SLA).
        /// General notes:</description></item>
        /// <item><description>WebFetch and WebSearch are AI-based automated information retrieval tools. Search keywords, target web pages, and content extraction results are automatically generated and processed by DTS based on your instructions. Misunderstandings, omissions, or errors may occur. </description></item>
        /// <item><description>The information returned by both features originates from third-party public networks. DTS does not verify, review, or endorse this information. The content does not represent the views or positions of DTS. The original sources are responsible for its authenticity, accuracy, completeness, timeliness, and legality. </description></item>
        /// <item><description>DTS makes no express or implied warranties regarding the accuracy, completeness, timeliness, legality, security, or fitness for a particular purpose of the search and collection results. DTS also does not guarantee that the service will always be available, uninterrupted, or error-free. </description></item>
        /// <item><description>You must evaluate and bear the risks of using the results. Before using the results for decision-making, citation, public release, commercial use, or other scenarios, verify the content and comply with relevant laws, regulations, and the terms and intellectual property requirements of third-party websites. You are solely responsible for any losses or disputes arising from the use of the results.</description></item>
        /// <item><description>The results do not constitute professional advice in legal, medical, financial, investment, or other fields. For important matters, consult qualified professionals.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// WebSearchRequest
        /// </param>
        /// 
        /// <returns>
        /// WebSearchResponse
        /// </returns>
        public async Task<WebSearchResponse> WebSearchAsync(WebSearchRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await WebSearchWithOptionsAsync(request, runtime);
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
