// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Aiad20261022.Models;

namespace AlibabaCloud.SDK.Aiad20261022
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Aiad";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "";
            CheckConfig(config);
            this._endpoint = GetEndpoint("aiad", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>批量查询媒资详情并列出忽略项</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>MediaIds 可为空列表；最多 100 个。不可见、无效或已删除的媒资进入 IgnoredList，不代表整次请求失败。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// BatchGetMediaInfosRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediaInfosResponse
        /// </returns>
        public BatchGetMediaInfosResponse BatchGetMediaInfosWithOptions(BatchGetMediaInfosRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            BatchGetMediaInfosShrinkRequest request = new BatchGetMediaInfosShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MediaIds))
            {
                request.MediaIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MediaIds, "MediaIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIdsShrink))
            {
                query["MediaIds"] = request.MediaIdsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetMediaInfos",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetMediaInfosResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量查询媒资详情并列出忽略项</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>MediaIds 可为空列表；最多 100 个。不可见、无效或已删除的媒资进入 IgnoredList，不代表整次请求失败。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// BatchGetMediaInfosRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediaInfosResponse
        /// </returns>
        public async Task<BatchGetMediaInfosResponse> BatchGetMediaInfosWithOptionsAsync(BatchGetMediaInfosRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            BatchGetMediaInfosShrinkRequest request = new BatchGetMediaInfosShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MediaIds))
            {
                request.MediaIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MediaIds, "MediaIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIdsShrink))
            {
                query["MediaIds"] = request.MediaIdsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetMediaInfos",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetMediaInfosResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量查询媒资详情并列出忽略项</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>MediaIds 可为空列表；最多 100 个。不可见、无效或已删除的媒资进入 IgnoredList，不代表整次请求失败。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediaInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediaInfosResponse
        /// </returns>
        public BatchGetMediaInfosResponse BatchGetMediaInfos(BatchGetMediaInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BatchGetMediaInfosWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量查询媒资详情并列出忽略项</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>MediaIds 可为空列表；最多 100 个。不可见、无效或已删除的媒资进入 IgnoredList，不代表整次请求失败。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediaInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediaInfosResponse
        /// </returns>
        public async Task<BatchGetMediaInfosResponse> BatchGetMediaInfosAsync(BatchGetMediaInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BatchGetMediaInfosWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认直传文件并登记上传媒资</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>必须先完成实际 OSS 上传。服务端验证文件并登记媒资；成功返回不等于所有异步媒资处理已完成。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ConfirmUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConfirmUploadResponse
        /// </returns>
        public ConfirmUploadResponse ConfirmUploadWithOptions(ConfirmUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadRecordId))
            {
                query["UploadRecordId"] = request.UploadRecordId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConfirmUpload",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConfirmUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认直传文件并登记上传媒资</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>必须先完成实际 OSS 上传。服务端验证文件并登记媒资；成功返回不等于所有异步媒资处理已完成。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ConfirmUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ConfirmUploadResponse
        /// </returns>
        public async Task<ConfirmUploadResponse> ConfirmUploadWithOptionsAsync(ConfirmUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadRecordId))
            {
                query["UploadRecordId"] = request.UploadRecordId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ConfirmUpload",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ConfirmUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认直传文件并登记上传媒资</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>必须先完成实际 OSS 上传。服务端验证文件并登记媒资；成功返回不等于所有异步媒资处理已完成。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ConfirmUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// ConfirmUploadResponse
        /// </returns>
        public ConfirmUploadResponse ConfirmUpload(ConfirmUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ConfirmUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认直传文件并登记上传媒资</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>必须先完成实际 OSS 上传。服务端验证文件并登记媒资；成功返回不等于所有异步媒资处理已完成。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ConfirmUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// ConfirmUploadResponse
        /// </returns>
        public async Task<ConfirmUploadResponse> ConfirmUploadAsync(ConfirmUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ConfirmUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件直传 OSS 的临时凭证</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只返回临时上传凭证及 UploadRecordId，不代表文件已上传。前端/客户端直传完成后调用 ConfirmUpload。响应含临时 AK/SK/STS，沿用旧包 responseLog=false。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOssUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOssUploadResponse
        /// </returns>
        public CreateOssUploadResponse CreateOssUploadWithOptions(CreateOssUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExt))
            {
                query["FileExt"] = request.FileExt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOssUpload",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOssUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件直传 OSS 的临时凭证</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只返回临时上传凭证及 UploadRecordId，不代表文件已上传。前端/客户端直传完成后调用 ConfirmUpload。响应含临时 AK/SK/STS，沿用旧包 responseLog=false。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOssUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOssUploadResponse
        /// </returns>
        public async Task<CreateOssUploadResponse> CreateOssUploadWithOptionsAsync(CreateOssUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExt))
            {
                query["FileExt"] = request.FileExt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOssUpload",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOssUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件直传 OSS 的临时凭证</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只返回临时上传凭证及 UploadRecordId，不代表文件已上传。前端/客户端直传完成后调用 ConfirmUpload。响应含临时 AK/SK/STS，沿用旧包 responseLog=false。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOssUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOssUploadResponse
        /// </returns>
        public CreateOssUploadResponse CreateOssUpload(CreateOssUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateOssUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件直传 OSS 的临时凭证</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只返回临时上传凭证及 UploadRecordId，不代表文件已上传。前端/客户端直传完成后调用 ConfirmUpload。响应含临时 AK/SK/STS，沿用旧包 responseLog=false。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateOssUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOssUploadResponse
        /// </returns>
        public async Task<CreateOssUploadResponse> CreateOssUploadAsync(CreateOssUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateOssUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询单个媒资详细信息</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 ID 查询详情；不存在或不可访问时 ResourceNotFound。与列表查询不同，不能以列表曾出现推断详情必然存在。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaInfoResponse
        /// </returns>
        public GetMediaInfoResponse GetMediaInfoWithOptions(GetMediaInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaInfo",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询单个媒资详细信息</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 ID 查询详情；不存在或不可访问时 ResourceNotFound。与列表查询不同，不能以列表曾出现推断详情必然存在。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaInfoResponse
        /// </returns>
        public async Task<GetMediaInfoResponse> GetMediaInfoWithOptionsAsync(GetMediaInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaInfo",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询单个媒资详细信息</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 ID 查询详情；不存在或不可访问时 ResourceNotFound。与列表查询不同，不能以列表曾出现推断详情必然存在。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaInfoResponse
        /// </returns>
        public GetMediaInfoResponse GetMediaInfo(GetMediaInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetMediaInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询单个媒资详细信息</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 ID 查询详情；不存在或不可访问时 ResourceNotFound。与列表查询不同，不能以列表曾出现推断详情必然存在。 水印功能启用且有记录时，POP 保留原始媒资/原始 MediaId，并可能附加 Watermark 状态与可用水印信息；无记录或未启用时不出现 Watermark。GetCreativeJob 的 Watermark 仅含状态/媒资 ID/错误，不交付 URL。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaInfoResponse
        /// </returns>
        public async Task<GetMediaInfoResponse> GetMediaInfoAsync(GetMediaInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetMediaInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoAutoFlipJobResponse
        /// </returns>
        public GetVideoAutoFlipJobResponse GetVideoAutoFlipJobWithOptions(GetVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeLang))
            {
                query["YikeLang"] = request.YikeLang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoAutoFlipJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoAutoFlipJobResponse
        /// </returns>
        public async Task<GetVideoAutoFlipJobResponse> GetVideoAutoFlipJobWithOptionsAsync(GetVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeLang))
            {
                query["YikeLang"] = request.YikeLang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoAutoFlipJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoAutoFlipJobResponse
        /// </returns>
        public GetVideoAutoFlipJobResponse GetVideoAutoFlipJob(GetVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoAutoFlipJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoAutoFlipJobResponse
        /// </returns>
        public async Task<GetVideoAutoFlipJobResponse> GetVideoAutoFlipJobAsync(GetVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoAutoFlipJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVideoAutoFlipJobResponse
        /// </returns>
        public ListVideoAutoFlipJobResponse ListVideoAutoFlipJobWithOptions(ListVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeLang))
            {
                query["YikeLang"] = request.YikeLang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVideoAutoFlipJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVideoAutoFlipJobResponse
        /// </returns>
        public async Task<ListVideoAutoFlipJobResponse> ListVideoAutoFlipJobWithOptionsAsync(ListVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeLang))
            {
                query["YikeLang"] = request.YikeLang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVideoAutoFlipJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVideoAutoFlipJobResponse
        /// </returns>
        public ListVideoAutoFlipJobResponse ListVideoAutoFlipJob(ListVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListVideoAutoFlipJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询视频横竖屏转换任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询视频横竖屏转换任务。字段结构以本页契约为准；请求成功与异步业务成功需分别判断。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVideoAutoFlipJobResponse
        /// </returns>
        public async Task<ListVideoAutoFlipJobResponse> ListVideoAutoFlipJobAsync(ListVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListVideoAutoFlipJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交视频智能横竖屏转换</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>输入 MediaId，OutputWidth/OutputHeight 为必填正整数。UserData 不支持 NotifyAddress。任务完成后输出媒资仍应按媒资可用状态使用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoAutoFlipJobResponse
        /// </returns>
        public SubmitVideoAutoFlipJobResponse SubmitVideoAutoFlipJobWithOptions(SubmitVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputHeight))
            {
                query["OutputHeight"] = request.OutputHeight;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputWidth))
            {
                query["OutputWidth"] = request.OutputWidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoAutoFlipJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交视频智能横竖屏转换</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>输入 MediaId，OutputWidth/OutputHeight 为必填正整数。UserData 不支持 NotifyAddress。任务完成后输出媒资仍应按媒资可用状态使用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoAutoFlipJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoAutoFlipJobResponse
        /// </returns>
        public async Task<SubmitVideoAutoFlipJobResponse> SubmitVideoAutoFlipJobWithOptionsAsync(SubmitVideoAutoFlipJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputHeight))
            {
                query["OutputHeight"] = request.OutputHeight;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputWidth))
            {
                query["OutputWidth"] = request.OutputWidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoAutoFlipJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoAutoFlipJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交视频智能横竖屏转换</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>输入 MediaId，OutputWidth/OutputHeight 为必填正整数。UserData 不支持 NotifyAddress。任务完成后输出媒资仍应按媒资可用状态使用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoAutoFlipJobResponse
        /// </returns>
        public SubmitVideoAutoFlipJobResponse SubmitVideoAutoFlipJob(SubmitVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoAutoFlipJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交视频智能横竖屏转换</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>输入 MediaId，OutputWidth/OutputHeight 为必填正整数。UserData 不支持 NotifyAddress。任务完成后输出媒资仍应按媒资可用状态使用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoAutoFlipJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoAutoFlipJobResponse
        /// </returns>
        public async Task<SubmitVideoAutoFlipJobResponse> SubmitVideoAutoFlipJobAsync(SubmitVideoAutoFlipJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoAutoFlipJobWithOptionsAsync(request, runtime);
        }

    }
}
