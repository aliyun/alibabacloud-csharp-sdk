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
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"cn-shanghai", "aiadinner-pre.cn-shanghai.aliyuncs.com"},
            };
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
        /// <para>Queries the details of up to 100 media assets in a batch and lists the ignored items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries up to 100 items at a time. If an empty array is passed, both MediaInfos and IgnoredList are empty. If some media assets are not found, deleted, inaccessible, or temporarily unavailable, their IDs may appear in IgnoredList, and the remaining visible results are returned as usual.
        /// When the original asset is available and watermark processing information exists, the outer MediaId identifies the original asset, and Watermark.Status indicates whether the watermark is being processed, available, or failed. Read the file URL of the watermarked version only when the status is SUCCESS. File and cover URLs are temporary. Query them again after they expire.</para>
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
        /// <para>Queries the details of up to 100 media assets in a batch and lists the ignored items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries up to 100 items at a time. If an empty array is passed, both MediaInfos and IgnoredList are empty. If some media assets are not found, deleted, inaccessible, or temporarily unavailable, their IDs may appear in IgnoredList, and the remaining visible results are returned as usual.
        /// When the original asset is available and watermark processing information exists, the outer MediaId identifies the original asset, and Watermark.Status indicates whether the watermark is being processed, available, or failed. Read the file URL of the watermarked version only when the status is SUCCESS. File and cover URLs are temporary. Query them again after they expire.</para>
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
        /// <para>Queries the details of up to 100 media assets in a batch and lists the ignored items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries up to 100 items at a time. If an empty array is passed, both MediaInfos and IgnoredList are empty. If some media assets are not found, deleted, inaccessible, or temporarily unavailable, their IDs may appear in IgnoredList, and the remaining visible results are returned as usual.
        /// When the original asset is available and watermark processing information exists, the outer MediaId identifies the original asset, and Watermark.Status indicates whether the watermark is being processed, available, or failed. Read the file URL of the watermarked version only when the status is SUCCESS. File and cover URLs are temporary. Query them again after they expire.</para>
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
        /// <para>Queries the details of up to 100 media assets in a batch and lists the ignored items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries up to 100 items at a time. If an empty array is passed, both MediaInfos and IgnoredList are empty. If some media assets are not found, deleted, inaccessible, or temporarily unavailable, their IDs may appear in IgnoredList, and the remaining visible results are returned as usual.
        /// When the original asset is available and watermark processing information exists, the outer MediaId identifies the original asset, and Watermark.Status indicates whether the watermark is being processed, available, or failed. Read the file URL of the watermarked version only when the status is SUCCESS. File and cover URLs are temporary. Query them again after they expire.</para>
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
        /// <para>Confirms a directly uploaded file and registers the uploaded media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you upload a file to OSS, confirm the upload by using the <c>UploadRecordId</c>. The media asset is available for use once it is ready.</para>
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
        /// <para>Confirms a directly uploaded file and registers the uploaded media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you upload a file to OSS, confirm the upload by using the <c>UploadRecordId</c>. The media asset is available for use once it is ready.</para>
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
        /// <para>Confirms a directly uploaded file and registers the uploaded media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you upload a file to OSS, confirm the upload by using the <c>UploadRecordId</c>. The media asset is available for use once it is ready.</para>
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
        /// <para>Confirms a directly uploaded file and registers the uploaded media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you upload a file to OSS, confirm the upload by using the <c>UploadRecordId</c>. The media asset is available for use once it is ready.</para>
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
        /// <para>Obtains temporary credentials for uploading files directly to OSS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the temporary credentials provided by this operation to upload a file to OSS, and then call ConfirmUpload to confirm the upload.</para>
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
        /// <para>Obtains temporary credentials for uploading files directly to OSS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the temporary credentials provided by this operation to upload a file to OSS, and then call ConfirmUpload to confirm the upload.</para>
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
        /// <para>Obtains temporary credentials for uploading files directly to OSS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the temporary credentials provided by this operation to upload a file to OSS, and then call ConfirmUpload to confirm the upload.</para>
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
        /// <para>Obtains temporary credentials for uploading files directly to OSS.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the temporary credentials provided by this operation to upload a file to OSS, and then call ConfirmUpload to confirm the upload.</para>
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
        /// <para>Queries the video generation parameters, super-resolution configurations, task status, and final video by task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a task submitted by calling SubmitAiGenerationWithSuperResolutionJob.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public GetAiGenerationWithSuperResolutionJobResponse GetAiGenerationWithSuperResolutionJobWithOptions(GetAiGenerationWithSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "GetAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAiGenerationWithSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the video generation parameters, super-resolution configurations, task status, and final video by task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a task submitted by calling SubmitAiGenerationWithSuperResolutionJob.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<GetAiGenerationWithSuperResolutionJobResponse> GetAiGenerationWithSuperResolutionJobWithOptionsAsync(GetAiGenerationWithSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "GetAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAiGenerationWithSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the video generation parameters, super-resolution configurations, task status, and final video by task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a task submitted by calling SubmitAiGenerationWithSuperResolutionJob.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public GetAiGenerationWithSuperResolutionJobResponse GetAiGenerationWithSuperResolutionJob(GetAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAiGenerationWithSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the video generation parameters, super-resolution configurations, task status, and final video by task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a task submitted by calling SubmitAiGenerationWithSuperResolutionJob.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<GetAiGenerationWithSuperResolutionJobResponse> GetAiGenerationWithSuperResolutionJobAsync(GetAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAiGenerationWithSuperResolutionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified media asset. Returns <c>ResourceNotFound</c> if the media asset does not exist or you do not have permission to access it.</para>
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
        /// <para>Queries the details of a single media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified media asset. Returns <c>ResourceNotFound</c> if the media asset does not exist or you do not have permission to access it.</para>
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
        /// <para>Queries the details of a single media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified media asset. Returns <c>ResourceNotFound</c> if the media asset does not exist or you do not have permission to access it.</para>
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
        /// <para>Queries the details of a single media asset.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a specified media asset. Returns <c>ResourceNotFound</c> if the media asset does not exist or you do not have permission to access it.</para>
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
        /// <para>Queries video orientation conversion tasks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the progress and output video of a video orientation conversion task by job ID.</para>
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
        /// <para>Queries video orientation conversion tasks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the progress and output video of a video orientation conversion task by job ID.</para>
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
        /// <para>Queries video orientation conversion tasks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the progress and output video of a video orientation conversion task by job ID.</para>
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
        /// <para>Queries video orientation conversion tasks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the progress and output video of a video orientation conversion task by job ID.</para>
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
        /// <para>Queries the super-resolution progress, processing parameters, and output video of an existing video by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the video super-resolution processing progress and output video by job ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoSuperResolutionJobResponse
        /// </returns>
        public GetVideoSuperResolutionJobResponse GetVideoSuperResolutionJobWithOptions(GetVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "GetVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the super-resolution progress, processing parameters, and output video of an existing video by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the video super-resolution processing progress and output video by job ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<GetVideoSuperResolutionJobResponse> GetVideoSuperResolutionJobWithOptionsAsync(GetVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "GetVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the super-resolution progress, processing parameters, and output video of an existing video by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the video super-resolution processing progress and output video by job ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoSuperResolutionJobResponse
        /// </returns>
        public GetVideoSuperResolutionJobResponse GetVideoSuperResolutionJob(GetVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the super-resolution progress, processing parameters, and output video of an existing video by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the video super-resolution processing progress and output video by job ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<GetVideoSuperResolutionJobResponse> GetVideoSuperResolutionJobAsync(GetVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoSuperResolutionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries video generation and super-resolution tasks filtered by status and creation time, and returns the results in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter tasks by multiple statuses simultaneously. To query only completed tasks, set Statuses to [&quot;Finished&quot;].</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public ListAiGenerationWithSuperResolutionJobResponse ListAiGenerationWithSuperResolutionJobWithOptions(ListAiGenerationWithSuperResolutionJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAiGenerationWithSuperResolutionJobShrinkRequest request = new ListAiGenerationWithSuperResolutionJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Statuses))
            {
                request.StatusesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Statuses, "Statuses", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusesShrink))
            {
                query["Statuses"] = request.StatusesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "ListAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAiGenerationWithSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries video generation and super-resolution tasks filtered by status and creation time, and returns the results in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter tasks by multiple statuses simultaneously. To query only completed tasks, set Statuses to [&quot;Finished&quot;].</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<ListAiGenerationWithSuperResolutionJobResponse> ListAiGenerationWithSuperResolutionJobWithOptionsAsync(ListAiGenerationWithSuperResolutionJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListAiGenerationWithSuperResolutionJobShrinkRequest request = new ListAiGenerationWithSuperResolutionJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Statuses))
            {
                request.StatusesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Statuses, "Statuses", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusesShrink))
            {
                query["Statuses"] = request.StatusesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "ListAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAiGenerationWithSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries video generation and super-resolution tasks filtered by status and creation time, and returns the results in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter tasks by multiple statuses simultaneously. To query only completed tasks, set Statuses to [&quot;Finished&quot;].</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public ListAiGenerationWithSuperResolutionJobResponse ListAiGenerationWithSuperResolutionJob(ListAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListAiGenerationWithSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries video generation and super-resolution tasks filtered by status and creation time, and returns the results in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can filter tasks by multiple statuses simultaneously. To query only completed tasks, set Statuses to [&quot;Finished&quot;].</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<ListAiGenerationWithSuperResolutionJobResponse> ListAiGenerationWithSuperResolutionJobAsync(ListAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListAiGenerationWithSuperResolutionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on video landscape-to-portrait transform nodes and returns the results with paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video landscape-to-portrait conversion tasks by status and returns the results by page.</para>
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
        /// <para>Performs a paged query on video landscape-to-portrait transform nodes and returns the results with paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video landscape-to-portrait conversion tasks by status and returns the results by page.</para>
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
        /// <para>Performs a paged query on video landscape-to-portrait transform nodes and returns the results with paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video landscape-to-portrait conversion tasks by status and returns the results by page.</para>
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
        /// <para>Performs a paged query on video landscape-to-portrait transform nodes and returns the results with paging.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video landscape-to-portrait conversion tasks by status and returns the results by page.</para>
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
        /// <para>Queries existing super resolution jobs by status with paging and returns them in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video super resolution jobs by status and returns the results by paging.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVideoSuperResolutionJobResponse
        /// </returns>
        public ListVideoSuperResolutionJobResponse ListVideoSuperResolutionJobWithOptions(ListVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "ListVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVideoSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing super resolution jobs by status with paging and returns them in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video super resolution jobs by status and returns the results by paging.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<ListVideoSuperResolutionJobResponse> ListVideoSuperResolutionJobWithOptionsAsync(ListVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TeamId))
            {
                query["TeamId"] = request.TeamId;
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
                Action = "ListVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVideoSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing super resolution jobs by status with paging and returns them in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video super resolution jobs by status and returns the results by paging.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVideoSuperResolutionJobResponse
        /// </returns>
        public ListVideoSuperResolutionJobResponse ListVideoSuperResolutionJob(ListVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListVideoSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing super resolution jobs by status with paging and returns them in descending order of creation time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Filters video super resolution jobs by status and returns the results by paging.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<ListVideoSuperResolutionJobResponse> ListVideoSuperResolutionJobAsync(ListVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListVideoSuperResolutionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a video based on a prompt and optional materials, and then applies Video Ultra HD super resolution to the video to a specified short-side resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Select a HappyWan or Wan 3.0 series model to generate the original video. Use Resolution to specify the resolution of the original video, and use SuperResolution.TargetResolution to specify the number of pixels for the short side of the final video.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public SubmitAiGenerationWithSuperResolutionJobResponse SubmitAiGenerationWithSuperResolutionJobWithOptions(SubmitAiGenerationWithSuperResolutionJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitAiGenerationWithSuperResolutionJobShrinkRequest request = new SubmitAiGenerationWithSuperResolutionJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.InputAssets))
            {
                request.InputAssetsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.InputAssets, "InputAssets", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobParams))
            {
                request.JobParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobParams, "JobParams", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SuperResolution))
            {
                request.SuperResolutionShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SuperResolution, "SuperResolution", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Duration))
            {
                query["Duration"] = request.Duration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputAssetsShrink))
            {
                query["InputAssets"] = request.InputAssetsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParamsShrink))
            {
                query["JobParams"] = request.JobParamsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SuperResolutionShrink))
            {
                query["SuperResolution"] = request.SuperResolutionShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAiGenerationWithSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a video based on a prompt and optional materials, and then applies Video Ultra HD super resolution to the video to a specified short-side resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Select a HappyWan or Wan 3.0 series model to generate the original video. Use Resolution to specify the resolution of the original video, and use SuperResolution.TargetResolution to specify the number of pixels for the short side of the final video.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<SubmitAiGenerationWithSuperResolutionJobResponse> SubmitAiGenerationWithSuperResolutionJobWithOptionsAsync(SubmitAiGenerationWithSuperResolutionJobRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitAiGenerationWithSuperResolutionJobShrinkRequest request = new SubmitAiGenerationWithSuperResolutionJobShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.InputAssets))
            {
                request.InputAssetsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.InputAssets, "InputAssets", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobParams))
            {
                request.JobParamsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobParams, "JobParams", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SuperResolution))
            {
                request.SuperResolutionShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SuperResolution, "SuperResolution", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Duration))
            {
                query["Duration"] = request.Duration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputAssetsShrink))
            {
                query["InputAssets"] = request.InputAssetsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParamsShrink))
            {
                query["JobParams"] = request.JobParamsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SuperResolutionShrink))
            {
                query["SuperResolution"] = request.SuperResolutionShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitAiGenerationWithSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAiGenerationWithSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a video based on a prompt and optional materials, and then applies Video Ultra HD super resolution to the video to a specified short-side resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Select a HappyWan or Wan 3.0 series model to generate the original video. Use Resolution to specify the resolution of the original video, and use SuperResolution.TargetResolution to specify the number of pixels for the short side of the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public SubmitAiGenerationWithSuperResolutionJobResponse SubmitAiGenerationWithSuperResolutionJob(SubmitAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitAiGenerationWithSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a video based on a prompt and optional materials, and then applies Video Ultra HD super resolution to the video to a specified short-side resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Select a HappyWan or Wan 3.0 series model to generate the original video. Use Resolution to specify the resolution of the original video, and use SuperResolution.TargetResolution to specify the number of pixels for the short side of the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitAiGenerationWithSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAiGenerationWithSuperResolutionJobResponse
        /// </returns>
        public async Task<SubmitAiGenerationWithSuperResolutionJobResponse> SubmitAiGenerationWithSuperResolutionJobAsync(SubmitAiGenerationWithSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitAiGenerationWithSuperResolutionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an intelligent landscape-to-portrait video conversion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Specifies the source video and output dimensions. After the job is completed, you can use the returned media asset ID to query the video.</para>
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
        /// <para>Submits an intelligent landscape-to-portrait video conversion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Specifies the source video and output dimensions. After the job is completed, you can use the returned media asset ID to query the video.</para>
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
        /// <para>Submits an intelligent landscape-to-portrait video conversion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Specifies the source video and output dimensions. After the job is completed, you can use the returned media asset ID to query the video.</para>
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
        /// <para>Submits an intelligent landscape-to-portrait video conversion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Specifies the source video and output dimensions. After the job is completed, you can use the returned media asset ID to query the video.</para>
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

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a super-resolution task for a registered video and returns a task ID for querying the processing progress and the output video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>By default, the short side of the output video is 1080 pixels and the algorithm is standard. If you select pro, you can specify the enhancement strength, which defaults to mid. If you select standard, omit Strength.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoSuperResolutionJobResponse
        /// </returns>
        public SubmitVideoSuperResolutionJobResponse SubmitVideoSuperResolutionJobWithOptions(SubmitVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlgoType))
            {
                query["AlgoType"] = request.AlgoType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strength))
            {
                query["Strength"] = request.Strength;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetResolution))
            {
                query["TargetResolution"] = request.TargetResolution;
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
                Action = "SubmitVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoSuperResolutionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a super-resolution task for a registered video and returns a task ID for querying the processing progress and the output video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>By default, the short side of the output video is 1080 pixels and the algorithm is standard. If you select pro, you can specify the enhancement strength, which defaults to mid. If you select standard, omit Strength.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoSuperResolutionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<SubmitVideoSuperResolutionJobResponse> SubmitVideoSuperResolutionJobWithOptionsAsync(SubmitVideoSuperResolutionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlgoType))
            {
                query["AlgoType"] = request.AlgoType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strength))
            {
                query["Strength"] = request.Strength;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetResolution))
            {
                query["TargetResolution"] = request.TargetResolution;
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
                Action = "SubmitVideoSuperResolutionJob",
                Version = "2026-10-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoSuperResolutionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a super-resolution task for a registered video and returns a task ID for querying the processing progress and the output video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>By default, the short side of the output video is 1080 pixels and the algorithm is standard. If you select pro, you can specify the enhancement strength, which defaults to mid. If you select standard, omit Strength.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoSuperResolutionJobResponse
        /// </returns>
        public SubmitVideoSuperResolutionJobResponse SubmitVideoSuperResolutionJob(SubmitVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoSuperResolutionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a super-resolution task for a registered video and returns a task ID for querying the processing progress and the output video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>By default, the short side of the output video is 1080 pixels and the algorithm is standard. If you select pro, you can specify the enhancement strength, which defaults to mid. If you select standard, omit Strength.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoSuperResolutionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoSuperResolutionJobResponse
        /// </returns>
        public async Task<SubmitVideoSuperResolutionJobResponse> SubmitVideoSuperResolutionJobAsync(SubmitVideoSuperResolutionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoSuperResolutionJobWithOptionsAsync(request, runtime);
        }

    }
}
