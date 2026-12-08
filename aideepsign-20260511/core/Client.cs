// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.AIDeepSign20260511.Models;

namespace AlibabaCloud.SDK.AIDeepSign20260511
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "AIDeepSign";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("aideepsign", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Stops the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation stops the batch trusted signing task for a bucket owned by the current authenticated account. TaskId is the parent bucket task ID returned by CreateC2paBucketSignTask.</description></item>
        /// <item><description>If the returned Status is CANCELING, the task is being canceled. Repeated requests may return the completed CANCELED status.</description></item>
        /// <item><description>You can call GetC2paSignResult to query the task status and final result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelC2paBucketSignTaskResponse
        /// </returns>
        public CancelC2paBucketSignTaskResponse CancelC2paBucketSignTaskWithOptions(CancelC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "CancelC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelC2paBucketSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation stops the batch trusted signing task for a bucket owned by the current authenticated account. TaskId is the parent bucket task ID returned by CreateC2paBucketSignTask.</description></item>
        /// <item><description>If the returned Status is CANCELING, the task is being canceled. Repeated requests may return the completed CANCELED status.</description></item>
        /// <item><description>You can call GetC2paSignResult to query the task status and final result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelC2paBucketSignTaskResponse
        /// </returns>
        public async Task<CancelC2paBucketSignTaskResponse> CancelC2paBucketSignTaskWithOptionsAsync(CancelC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "CancelC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelC2paBucketSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation stops the batch trusted signing task for a bucket owned by the current authenticated account. TaskId is the parent bucket task ID returned by CreateC2paBucketSignTask.</description></item>
        /// <item><description>If the returned Status is CANCELING, the task is being canceled. Repeated requests may return the completed CANCELED status.</description></item>
        /// <item><description>You can call GetC2paSignResult to query the task status and final result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelC2paBucketSignTaskResponse
        /// </returns>
        public CancelC2paBucketSignTaskResponse CancelC2paBucketSignTask(CancelC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelC2paBucketSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation stops the batch trusted signing task for a bucket owned by the current authenticated account. TaskId is the parent bucket task ID returned by CreateC2paBucketSignTask.</description></item>
        /// <item><description>If the returned Status is CANCELING, the task is being canceled. Repeated requests may return the completed CANCELED status.</description></item>
        /// <item><description>You can call GetC2paSignResult to query the task status and final result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelC2paBucketSignTaskResponse
        /// </returns>
        public async Task<CancelC2paBucketSignTaskResponse> CancelC2paBucketSignTaskAsync(CancelC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelC2paBucketSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a batch C2PA content credential signing task for files in a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a batch standard C2PA content credential signing task for an OSS bucket. The service recursively scans non-directory objects under SourcePrefix and supports JPEG/JPG, PNG, MP4, as well as FLAC, M4A, MP3, and WAV audio formats. A single task includes up to 20,000 non-directory objects by default, and the size of a single file cannot exceed 800 MiB.
        /// Before you call this operation, make sure that AliyunServiceRoleForAIDeepSign has been granted the OSS List and Get permissions on the source prefix, and the Get and Put permissions on the output prefix. SourceType, SoftwareAgent, and CustomAssertions are optional parameters. The values specified during creation are applied to each file in the batch.
        /// A successful creation only indicates that the task has been accepted. Save the returned TaskId to query the status and statistics by using GetC2paSignResult. You can use PauseC2paBucketSignTask, ResumeC2paBucketSignTask, and CancelC2paBucketSignTask to control the task.
        /// The signature files are written to ai-deepsign-signed/<TaskId>/<folder of the object relative to SourcePrefix>/<original file name>_signed.<extension> in the same bucket, preserving the relative subdirectory and source file extensions. The final JSON report is saved as ai-deepsign-signed/<TaskId>/c2pa_report.json.
        /// This operation is metered based on the number of successfully signed files. The same account can create multiple tasks for the same bucket and prefix, and each task uses an independent output directory. Duplicate creations may result in duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paBucketSignTaskResponse
        /// </returns>
        public CreateC2paBucketSignTaskResponse CreateC2paBucketSignTaskWithOptions(CreateC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourcePrefix))
            {
                query["SourcePrefix"] = request.SourcePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateC2paBucketSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a batch C2PA content credential signing task for files in a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a batch standard C2PA content credential signing task for an OSS bucket. The service recursively scans non-directory objects under SourcePrefix and supports JPEG/JPG, PNG, MP4, as well as FLAC, M4A, MP3, and WAV audio formats. A single task includes up to 20,000 non-directory objects by default, and the size of a single file cannot exceed 800 MiB.
        /// Before you call this operation, make sure that AliyunServiceRoleForAIDeepSign has been granted the OSS List and Get permissions on the source prefix, and the Get and Put permissions on the output prefix. SourceType, SoftwareAgent, and CustomAssertions are optional parameters. The values specified during creation are applied to each file in the batch.
        /// A successful creation only indicates that the task has been accepted. Save the returned TaskId to query the status and statistics by using GetC2paSignResult. You can use PauseC2paBucketSignTask, ResumeC2paBucketSignTask, and CancelC2paBucketSignTask to control the task.
        /// The signature files are written to ai-deepsign-signed/<TaskId>/<folder of the object relative to SourcePrefix>/<original file name>_signed.<extension> in the same bucket, preserving the relative subdirectory and source file extensions. The final JSON report is saved as ai-deepsign-signed/<TaskId>/c2pa_report.json.
        /// This operation is metered based on the number of successfully signed files. The same account can create multiple tasks for the same bucket and prefix, and each task uses an independent output directory. Duplicate creations may result in duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paBucketSignTaskResponse
        /// </returns>
        public async Task<CreateC2paBucketSignTaskResponse> CreateC2paBucketSignTaskWithOptionsAsync(CreateC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourcePrefix))
            {
                query["SourcePrefix"] = request.SourcePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateC2paBucketSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a batch C2PA content credential signing task for files in a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a batch standard C2PA content credential signing task for an OSS bucket. The service recursively scans non-directory objects under SourcePrefix and supports JPEG/JPG, PNG, MP4, as well as FLAC, M4A, MP3, and WAV audio formats. A single task includes up to 20,000 non-directory objects by default, and the size of a single file cannot exceed 800 MiB.
        /// Before you call this operation, make sure that AliyunServiceRoleForAIDeepSign has been granted the OSS List and Get permissions on the source prefix, and the Get and Put permissions on the output prefix. SourceType, SoftwareAgent, and CustomAssertions are optional parameters. The values specified during creation are applied to each file in the batch.
        /// A successful creation only indicates that the task has been accepted. Save the returned TaskId to query the status and statistics by using GetC2paSignResult. You can use PauseC2paBucketSignTask, ResumeC2paBucketSignTask, and CancelC2paBucketSignTask to control the task.
        /// The signature files are written to ai-deepsign-signed/<TaskId>/<folder of the object relative to SourcePrefix>/<original file name>_signed.<extension> in the same bucket, preserving the relative subdirectory and source file extensions. The final JSON report is saved as ai-deepsign-signed/<TaskId>/c2pa_report.json.
        /// This operation is metered based on the number of successfully signed files. The same account can create multiple tasks for the same bucket and prefix, and each task uses an independent output directory. Duplicate creations may result in duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paBucketSignTaskResponse
        /// </returns>
        public CreateC2paBucketSignTaskResponse CreateC2paBucketSignTask(CreateC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateC2paBucketSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a batch C2PA content credential signing task for files in a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a batch standard C2PA content credential signing task for an OSS bucket. The service recursively scans non-directory objects under SourcePrefix and supports JPEG/JPG, PNG, MP4, as well as FLAC, M4A, MP3, and WAV audio formats. A single task includes up to 20,000 non-directory objects by default, and the size of a single file cannot exceed 800 MiB.
        /// Before you call this operation, make sure that AliyunServiceRoleForAIDeepSign has been granted the OSS List and Get permissions on the source prefix, and the Get and Put permissions on the output prefix. SourceType, SoftwareAgent, and CustomAssertions are optional parameters. The values specified during creation are applied to each file in the batch.
        /// A successful creation only indicates that the task has been accepted. Save the returned TaskId to query the status and statistics by using GetC2paSignResult. You can use PauseC2paBucketSignTask, ResumeC2paBucketSignTask, and CancelC2paBucketSignTask to control the task.
        /// The signature files are written to ai-deepsign-signed/<TaskId>/<folder of the object relative to SourcePrefix>/<original file name>_signed.<extension> in the same bucket, preserving the relative subdirectory and source file extensions. The final JSON report is saved as ai-deepsign-signed/<TaskId>/c2pa_report.json.
        /// This operation is metered based on the number of successfully signed files. The same account can create multiple tasks for the same bucket and prefix, and each task uses an independent output directory. Duplicate creations may result in duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paBucketSignTaskResponse
        /// </returns>
        public async Task<CreateC2paBucketSignTaskResponse> CreateC2paBucketSignTaskAsync(CreateC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateC2paBucketSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a C2PA content credential signing task for a specified file and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds standard C2PA content credentials to a single JPEG, JPG, PNG, MP4, FLAC, M4A, MP3, or WAV file. The operation receives an accessible absolute HTTP or HTTPS file URL, asynchronously retrieves and signs the file, and returns a <c>TaskId</c> for querying the result. The size of a single file cannot exceed 800 MiB.
        /// You can declare the content source, software name, and custom business data by using the optional <c>SourceType</c>, <c>SoftwareAgent</c>, and <c>CustomAssertions</c> parameters. This information is written into the content credentials of the signature file.
        /// A successful creation only indicates that the request is accepted. Save the returned <c>TaskId</c> and call <c>GetC2paSignResult</c> to query the final status and signing result.
        /// This operation is independent of the synchronous <c>SignUserImage</c> operation. It only supports creating tasks by using file URLs and does not accept file content, buckets, object keys, caller-specified task IDs, or idempotency keys. This operation is metered based on the number of successfully signed files. Repeated calls create different tasks. Do not create tasks repeatedly before confirming the task result to avoid duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paSignTaskResponse
        /// </returns>
        public CreateC2paSignTaskResponse CreateC2paSignTaskWithOptions(CreateC2paSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AllowOverwrite))
            {
                query["AllowOverwrite"] = request.AllowOverwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CawgCredentialId))
            {
                query["CawgCredentialId"] = request.CawgCredentialId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectKey))
            {
                query["ObjectKey"] = request.ObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketName))
            {
                query["TargetBucketName"] = request.TargetBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketRegion))
            {
                query["TargetBucketRegion"] = request.TargetBucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetObjectKey))
            {
                query["TargetObjectKey"] = request.TargetObjectKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateC2paSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateC2paSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a C2PA content credential signing task for a specified file and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds standard C2PA content credentials to a single JPEG, JPG, PNG, MP4, FLAC, M4A, MP3, or WAV file. The operation receives an accessible absolute HTTP or HTTPS file URL, asynchronously retrieves and signs the file, and returns a <c>TaskId</c> for querying the result. The size of a single file cannot exceed 800 MiB.
        /// You can declare the content source, software name, and custom business data by using the optional <c>SourceType</c>, <c>SoftwareAgent</c>, and <c>CustomAssertions</c> parameters. This information is written into the content credentials of the signature file.
        /// A successful creation only indicates that the request is accepted. Save the returned <c>TaskId</c> and call <c>GetC2paSignResult</c> to query the final status and signing result.
        /// This operation is independent of the synchronous <c>SignUserImage</c> operation. It only supports creating tasks by using file URLs and does not accept file content, buckets, object keys, caller-specified task IDs, or idempotency keys. This operation is metered based on the number of successfully signed files. Repeated calls create different tasks. Do not create tasks repeatedly before confirming the task result to avoid duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paSignTaskResponse
        /// </returns>
        public async Task<CreateC2paSignTaskResponse> CreateC2paSignTaskWithOptionsAsync(CreateC2paSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AllowOverwrite))
            {
                query["AllowOverwrite"] = request.AllowOverwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CawgCredentialId))
            {
                query["CawgCredentialId"] = request.CawgCredentialId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectKey))
            {
                query["ObjectKey"] = request.ObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketName))
            {
                query["TargetBucketName"] = request.TargetBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketRegion))
            {
                query["TargetBucketRegion"] = request.TargetBucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetObjectKey))
            {
                query["TargetObjectKey"] = request.TargetObjectKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateC2paSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateC2paSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a C2PA content credential signing task for a specified file and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds standard C2PA content credentials to a single JPEG, JPG, PNG, MP4, FLAC, M4A, MP3, or WAV file. The operation receives an accessible absolute HTTP or HTTPS file URL, asynchronously retrieves and signs the file, and returns a <c>TaskId</c> for querying the result. The size of a single file cannot exceed 800 MiB.
        /// You can declare the content source, software name, and custom business data by using the optional <c>SourceType</c>, <c>SoftwareAgent</c>, and <c>CustomAssertions</c> parameters. This information is written into the content credentials of the signature file.
        /// A successful creation only indicates that the request is accepted. Save the returned <c>TaskId</c> and call <c>GetC2paSignResult</c> to query the final status and signing result.
        /// This operation is independent of the synchronous <c>SignUserImage</c> operation. It only supports creating tasks by using file URLs and does not accept file content, buckets, object keys, caller-specified task IDs, or idempotency keys. This operation is metered based on the number of successfully signed files. Repeated calls create different tasks. Do not create tasks repeatedly before confirming the task result to avoid duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paSignTaskResponse
        /// </returns>
        public CreateC2paSignTaskResponse CreateC2paSignTask(CreateC2paSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateC2paSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a C2PA content credential signing task for a specified file and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds standard C2PA content credentials to a single JPEG, JPG, PNG, MP4, FLAC, M4A, MP3, or WAV file. The operation receives an accessible absolute HTTP or HTTPS file URL, asynchronously retrieves and signs the file, and returns a <c>TaskId</c> for querying the result. The size of a single file cannot exceed 800 MiB.
        /// You can declare the content source, software name, and custom business data by using the optional <c>SourceType</c>, <c>SoftwareAgent</c>, and <c>CustomAssertions</c> parameters. This information is written into the content credentials of the signature file.
        /// A successful creation only indicates that the request is accepted. Save the returned <c>TaskId</c> and call <c>GetC2paSignResult</c> to query the final status and signing result.
        /// This operation is independent of the synchronous <c>SignUserImage</c> operation. It only supports creating tasks by using file URLs and does not accept file content, buckets, object keys, caller-specified task IDs, or idempotency keys. This operation is metered based on the number of successfully signed files. Repeated calls create different tasks. Do not create tasks repeatedly before confirming the task result to avoid duplicate signing and metering.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateC2paSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateC2paSignTaskResponse
        /// </returns>
        public async Task<CreateC2paSignTaskResponse> CreateC2paSignTaskAsync(CreateC2paSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateC2paSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image for defect detection and returns a task ID for querying the result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an image to the server for defect detection, including but not limited to abnormal issues such as a blurred main subject, distortion, and reflection.</description></item>
        /// <item><description><b>ImageUrl is required</b> and must be a publicly accessible HTTP or HTTPS URL. Currently, images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. We recommend that you upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>After the task is successfully submitted, a task ID is immediately returned. Regardless of whether the task is completed immediately or still in progress, you must call the GetImageDefectDetectionTaskResult operation and use polling to obtain the final detection result.</description></item>
        /// <item><description>If a parameter error or other issue occurs during the submission process, the corresponding error message is directly returned without creating a task record.</description></item>
        /// <item><description>The image size must not exceed 10 MB. Detection fails for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDefectDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDefectDetectionTaskResponse
        /// </returns>
        public CreateImageDefectDetectionTaskResponse CreateImageDefectDetectionTaskWithOptions(CreateImageDefectDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageDefectDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageDefectDetectionTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image for defect detection and returns a task ID for querying the result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an image to the server for defect detection, including but not limited to abnormal issues such as a blurred main subject, distortion, and reflection.</description></item>
        /// <item><description><b>ImageUrl is required</b> and must be a publicly accessible HTTP or HTTPS URL. Currently, images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. We recommend that you upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>After the task is successfully submitted, a task ID is immediately returned. Regardless of whether the task is completed immediately or still in progress, you must call the GetImageDefectDetectionTaskResult operation and use polling to obtain the final detection result.</description></item>
        /// <item><description>If a parameter error or other issue occurs during the submission process, the corresponding error message is directly returned without creating a task record.</description></item>
        /// <item><description>The image size must not exceed 10 MB. Detection fails for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDefectDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDefectDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageDefectDetectionTaskResponse> CreateImageDefectDetectionTaskWithOptionsAsync(CreateImageDefectDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageDefectDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageDefectDetectionTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image for defect detection and returns a task ID for querying the result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an image to the server for defect detection, including but not limited to abnormal issues such as a blurred main subject, distortion, and reflection.</description></item>
        /// <item><description><b>ImageUrl is required</b> and must be a publicly accessible HTTP or HTTPS URL. Currently, images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. We recommend that you upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>After the task is successfully submitted, a task ID is immediately returned. Regardless of whether the task is completed immediately or still in progress, you must call the GetImageDefectDetectionTaskResult operation and use polling to obtain the final detection result.</description></item>
        /// <item><description>If a parameter error or other issue occurs during the submission process, the corresponding error message is directly returned without creating a task record.</description></item>
        /// <item><description>The image size must not exceed 10 MB. Detection fails for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDefectDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDefectDetectionTaskResponse
        /// </returns>
        public CreateImageDefectDetectionTaskResponse CreateImageDefectDetectionTask(CreateImageDefectDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateImageDefectDetectionTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image for defect detection and returns a task ID for querying the result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an image to the server for defect detection, including but not limited to abnormal issues such as a blurred main subject, distortion, and reflection.</description></item>
        /// <item><description><b>ImageUrl is required</b> and must be a publicly accessible HTTP or HTTPS URL. Currently, images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. We recommend that you upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>After the task is successfully submitted, a task ID is immediately returned. Regardless of whether the task is completed immediately or still in progress, you must call the GetImageDefectDetectionTaskResult operation and use polling to obtain the final detection result.</description></item>
        /// <item><description>If a parameter error or other issue occurs during the submission process, the corresponding error message is directly returned without creating a task record.</description></item>
        /// <item><description>The image size must not exceed 10 MB. Detection fails for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDefectDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDefectDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageDefectDetectionTaskResponse> CreateImageDefectDetectionTaskAsync(CreateImageDefectDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateImageDefectDetectionTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous image tampering detection task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL.</description></item>
        /// <item><description>Images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland and use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The <b>DetectType</b> parameter is deprecated. This parameter is still accepted (<c>tamper</c> or <c>aigc</c>) but does not affect the actual detection pattern. Tampering detection is executed regardless of the value, and <c>DetectMode=tamper</c> is returned. New invokers should not pass this parameter.</description></item>
        /// <item><description>The <b>UseTamperSmallModel</b> parameter specifies whether to use a small model. If Settings is <c>true</c>, the small model is used and no large model report is generated. If Settings is <c>false</c> or left empty, the large model is used by default, and a comprehensive analysis report from the large model is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDetectionTaskResponse
        /// </returns>
        public CreateImageDetectionTaskResponse CreateImageDetectionTaskWithOptions(CreateImageDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DetectType))
            {
                query["DetectType"] = request.DetectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseTamperSmallModel))
            {
                query["UseTamperSmallModel"] = request.UseTamperSmallModel;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageDetectionTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous image tampering detection task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL.</description></item>
        /// <item><description>Images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland and use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The <b>DetectType</b> parameter is deprecated. This parameter is still accepted (<c>tamper</c> or <c>aigc</c>) but does not affect the actual detection pattern. Tampering detection is executed regardless of the value, and <c>DetectMode=tamper</c> is returned. New invokers should not pass this parameter.</description></item>
        /// <item><description>The <b>UseTamperSmallModel</b> parameter specifies whether to use a small model. If Settings is <c>true</c>, the small model is used and no large model report is generated. If Settings is <c>false</c> or left empty, the large model is used by default, and a comprehensive analysis report from the large model is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageDetectionTaskResponse> CreateImageDetectionTaskWithOptionsAsync(CreateImageDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DetectType))
            {
                query["DetectType"] = request.DetectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseTamperSmallModel))
            {
                query["UseTamperSmallModel"] = request.UseTamperSmallModel;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageDetectionTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous image tampering detection task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL.</description></item>
        /// <item><description>Images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland and use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The <b>DetectType</b> parameter is deprecated. This parameter is still accepted (<c>tamper</c> or <c>aigc</c>) but does not affect the actual detection pattern. Tampering detection is executed regardless of the value, and <c>DetectMode=tamper</c> is returned. New invokers should not pass this parameter.</description></item>
        /// <item><description>The <b>UseTamperSmallModel</b> parameter specifies whether to use a small model. If Settings is <c>true</c>, the small model is used and no large model report is generated. If Settings is <c>false</c> or left empty, the large model is used by default, and a comprehensive analysis report from the large model is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDetectionTaskResponse
        /// </returns>
        public CreateImageDetectionTaskResponse CreateImageDetectionTask(CreateImageDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateImageDetectionTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous image tampering detection task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL.</description></item>
        /// <item><description>Images from outside the Chinese mainland are not supported. Only image URLs accessible over the public network in the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region in the Chinese mainland and use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The <b>DetectType</b> parameter is deprecated. This parameter is still accepted (<c>tamper</c> or <c>aigc</c>) but does not affect the actual detection pattern. Tampering detection is executed regardless of the value, and <c>DetectMode=tamper</c> is returned. New invokers should not pass this parameter.</description></item>
        /// <item><description>The <b>UseTamperSmallModel</b> parameter specifies whether to use a small model. If Settings is <c>true</c>, the small model is used and no large model report is generated. If Settings is <c>false</c> or left empty, the large model is used by default, and a comprehensive analysis report from the large model is returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageDetectionTaskResponse> CreateImageDetectionTaskAsync(CreateImageDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateImageDetectionTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a screenshot of an individual income tax record for forgery detection and returns a task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL. The server must be able to download the image from this URL.</description></item>
        /// <item><description>Currently, images from outside the Chinese mainland are not supported. Only images accessible from the public network within the Chinese mainland are supported. We recommend that you first upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland, and then use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The image size cannot exceed 10 MB. Detection will be failed for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageIncomeTaxDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageIncomeTaxDetectionTaskResponse
        /// </returns>
        public CreateImageIncomeTaxDetectionTaskResponse CreateImageIncomeTaxDetectionTaskWithOptions(CreateImageIncomeTaxDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageIncomeTaxDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageIncomeTaxDetectionTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a screenshot of an individual income tax record for forgery detection and returns a task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL. The server must be able to download the image from this URL.</description></item>
        /// <item><description>Currently, images from outside the Chinese mainland are not supported. Only images accessible from the public network within the Chinese mainland are supported. We recommend that you first upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland, and then use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The image size cannot exceed 10 MB. Detection will be failed for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageIncomeTaxDetectionTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageIncomeTaxDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageIncomeTaxDetectionTaskResponse> CreateImageIncomeTaxDetectionTaskWithOptionsAsync(CreateImageIncomeTaxDetectionTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateImageIncomeTaxDetectionTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageIncomeTaxDetectionTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a screenshot of an individual income tax record for forgery detection and returns a task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL. The server must be able to download the image from this URL.</description></item>
        /// <item><description>Currently, images from outside the Chinese mainland are not supported. Only images accessible from the public network within the Chinese mainland are supported. We recommend that you first upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland, and then use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The image size cannot exceed 10 MB. Detection will be failed for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageIncomeTaxDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageIncomeTaxDetectionTaskResponse
        /// </returns>
        public CreateImageIncomeTaxDetectionTaskResponse CreateImageIncomeTaxDetectionTask(CreateImageIncomeTaxDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateImageIncomeTaxDetectionTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a screenshot of an individual income tax record for forgery detection and returns a task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP or HTTPS URL. The server must be able to download the image from this URL.</description></item>
        /// <item><description>Currently, images from outside the Chinese mainland are not supported. Only images accessible from the public network within the Chinese mainland are supported. We recommend that you first upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland, and then use the pre-signed URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a></description></item>
        /// <item><description>The image size cannot exceed 10 MB. Detection will be failed for images that exceed this limit.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageIncomeTaxDetectionTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageIncomeTaxDetectionTaskResponse
        /// </returns>
        public async Task<CreateImageIncomeTaxDetectionTaskResponse> CreateImageIncomeTaxDetectionTaskAsync(CreateImageIncomeTaxDetectionTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateImageIncomeTaxDetectionTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an image based on the provided text description and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI image generation task. The system generates the corresponding image based on the positive prompt provided by the user.</description></item>
        /// <item><description>You can configure parameters such as the negative prompt, model, and image size to optimize the generation results.</description></item>
        /// <item><description>By default, the generated image is automatically embedded with a C2PA digital signature. You can choose whether to add a watermark in the lower-right corner.</description></item>
        /// <item><description>You can set the <c>ClientToken</c> parameter to ensure the idempotence of the request and guarantee uniqueness across different requests.</description></item>
        /// <item><description>After the task is created, use the <c>TaskId</c> to call the <c>GetImageTaskResult</c> operation to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageTaskResponse
        /// </returns>
        public CreateImageTaskResponse CreateImageTaskWithOptions(CreateImageTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NegativePrompt))
            {
                query["NegativePrompt"] = request.NegativePrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptExtend))
            {
                query["PromptExtend"] = request.PromptExtend;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Seed))
            {
                query["Seed"] = request.Seed;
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
                Action = "CreateImageTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an image based on the provided text description and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI image generation task. The system generates the corresponding image based on the positive prompt provided by the user.</description></item>
        /// <item><description>You can configure parameters such as the negative prompt, model, and image size to optimize the generation results.</description></item>
        /// <item><description>By default, the generated image is automatically embedded with a C2PA digital signature. You can choose whether to add a watermark in the lower-right corner.</description></item>
        /// <item><description>You can set the <c>ClientToken</c> parameter to ensure the idempotence of the request and guarantee uniqueness across different requests.</description></item>
        /// <item><description>After the task is created, use the <c>TaskId</c> to call the <c>GetImageTaskResult</c> operation to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateImageTaskResponse
        /// </returns>
        public async Task<CreateImageTaskResponse> CreateImageTaskWithOptionsAsync(CreateImageTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NegativePrompt))
            {
                query["NegativePrompt"] = request.NegativePrompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptExtend))
            {
                query["PromptExtend"] = request.PromptExtend;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Seed))
            {
                query["Seed"] = request.Seed;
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
                Action = "CreateImageTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateImageTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an image based on the provided text description and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI image generation task. The system generates the corresponding image based on the positive prompt provided by the user.</description></item>
        /// <item><description>You can configure parameters such as the negative prompt, model, and image size to optimize the generation results.</description></item>
        /// <item><description>By default, the generated image is automatically embedded with a C2PA digital signature. You can choose whether to add a watermark in the lower-right corner.</description></item>
        /// <item><description>You can set the <c>ClientToken</c> parameter to ensure the idempotence of the request and guarantee uniqueness across different requests.</description></item>
        /// <item><description>After the task is created, use the <c>TaskId</c> to call the <c>GetImageTaskResult</c> operation to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageTaskResponse
        /// </returns>
        public CreateImageTaskResponse CreateImageTask(CreateImageTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateImageTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an image based on the provided text description and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI image generation task. The system generates the corresponding image based on the positive prompt provided by the user.</description></item>
        /// <item><description>You can configure parameters such as the negative prompt, model, and image size to optimize the generation results.</description></item>
        /// <item><description>By default, the generated image is automatically embedded with a C2PA digital signature. You can choose whether to add a watermark in the lower-right corner.</description></item>
        /// <item><description>You can set the <c>ClientToken</c> parameter to ensure the idempotence of the request and guarantee uniqueness across different requests.</description></item>
        /// <item><description>After the task is created, use the <c>TaskId</c> to call the <c>GetImageTaskResult</c> operation to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateImageTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateImageTaskResponse
        /// </returns>
        public async Task<CreateImageTaskResponse> CreateImageTaskAsync(CreateImageTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateImageTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an image sensitive information scan task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External images are not supported. Only image URLs accessible from the Chinese mainland public network are supported. Upload images to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>The size of the image uploaded by using ImageUrl cannot exceed 10 MB.</description></item>
        /// <item><description>The optional parameter <b>ClientToken</b> ensures the idempotence of the request. The client generates this parameter value, which must be unique across different requests. ClientToken supports only ASCII characters and cannot exceed 64 characters.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSensitiveScanTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSensitiveScanTaskResponse
        /// </returns>
        public CreateSensitiveScanTaskResponse CreateSensitiveScanTaskWithOptions(CreateSensitiveScanTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSensitiveScanTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSensitiveScanTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an image sensitive information scan task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External images are not supported. Only image URLs accessible from the Chinese mainland public network are supported. Upload images to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>The size of the image uploaded by using ImageUrl cannot exceed 10 MB.</description></item>
        /// <item><description>The optional parameter <b>ClientToken</b> ensures the idempotence of the request. The client generates this parameter value, which must be unique across different requests. ClientToken supports only ASCII characters and cannot exceed 64 characters.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSensitiveScanTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSensitiveScanTaskResponse
        /// </returns>
        public async Task<CreateSensitiveScanTaskResponse> CreateSensitiveScanTaskWithOptionsAsync(CreateSensitiveScanTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSensitiveScanTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSensitiveScanTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an image sensitive information scan task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External images are not supported. Only image URLs accessible from the Chinese mainland public network are supported. Upload images to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>The size of the image uploaded by using ImageUrl cannot exceed 10 MB.</description></item>
        /// <item><description>The optional parameter <b>ClientToken</b> ensures the idempotence of the request. The client generates this parameter value, which must be unique across different requests. ClientToken supports only ASCII characters and cannot exceed 64 characters.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSensitiveScanTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSensitiveScanTaskResponse
        /// </returns>
        public CreateSensitiveScanTaskResponse CreateSensitiveScanTask(CreateSensitiveScanTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSensitiveScanTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an image sensitive information scan task and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>ImageUrl</b> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External images are not supported. Only image URLs accessible from the Chinese mainland public network are supported. Upload images to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>The size of the image uploaded by using ImageUrl cannot exceed 10 MB.</description></item>
        /// <item><description>The optional parameter <b>ClientToken</b> ensures the idempotence of the request. The client generates this parameter value, which must be unique across different requests. ClientToken supports only ASCII characters and cannot exceed 64 characters.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSensitiveScanTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSensitiveScanTaskResponse
        /// </returns>
        public async Task<CreateSensitiveScanTaskResponse> CreateSensitiveScanTaskAsync(CreateSensitiveScanTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSensitiveScanTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI video generation task. The system generates a video based on the positive prompt provided by the user.</description></item>
        /// <item><description>By default, the generated video is automatically embedded with a C2PA digital signature.</description></item>
        /// <item><description>After the task is created, call the <c>GetVideoTaskResult</c> operation with the <c>TaskId</c> to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public CreateVideoTaskResponse CreateVideoTaskWithOptions(CreateVideoTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Audio))
            {
                query["Audio"] = request.Audio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Duration))
            {
                query["Duration"] = request.Duration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptExtend))
            {
                query["PromptExtend"] = request.PromptExtend;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Ratio))
            {
                query["Ratio"] = request.Ratio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Seed))
            {
                query["Seed"] = request.Seed;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Watermark))
            {
                query["Watermark"] = request.Watermark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Media))
            {
                query["Media"] = request.Media;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVideoTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVideoTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI video generation task. The system generates a video based on the positive prompt provided by the user.</description></item>
        /// <item><description>By default, the generated video is automatically embedded with a C2PA digital signature.</description></item>
        /// <item><description>After the task is created, call the <c>GetVideoTaskResult</c> operation with the <c>TaskId</c> to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public async Task<CreateVideoTaskResponse> CreateVideoTaskWithOptionsAsync(CreateVideoTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Audio))
            {
                query["Audio"] = request.Audio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Duration))
            {
                query["Duration"] = request.Duration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PromptExtend))
            {
                query["PromptExtend"] = request.PromptExtend;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Ratio))
            {
                query["Ratio"] = request.Ratio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Seed))
            {
                query["Seed"] = request.Seed;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Watermark))
            {
                query["Watermark"] = request.Watermark;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Media))
            {
                query["Media"] = request.Media;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVideoTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVideoTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI video generation task. The system generates a video based on the positive prompt provided by the user.</description></item>
        /// <item><description>By default, the generated video is automatically embedded with a C2PA digital signature.</description></item>
        /// <item><description>After the task is created, call the <c>GetVideoTaskResult</c> operation with the <c>TaskId</c> to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public CreateVideoTaskResponse CreateVideoTask(CreateVideoTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateVideoTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a video generation task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation creates an AI video generation task. The system generates a video based on the positive prompt provided by the user.</description></item>
        /// <item><description>By default, the generated video is automatically embedded with a C2PA digital signature.</description></item>
        /// <item><description>After the task is created, call the <c>GetVideoTaskResult</c> operation with the <c>TaskId</c> to query the generation result.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVideoTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVideoTaskResponse
        /// </returns>
        public async Task<CreateVideoTaskResponse> CreateVideoTaskAsync(CreateVideoTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateVideoTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark embedding task to embed specified watermark content into an image, video, or audio file, and returns a task ID for asynchronous query of the embedded output.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service has two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that receives the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the called site (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a></description></item>
        /// <item><description><b>FileType</b> must match the actual file type. The file type specified for extraction must also match the one specified for embedding.</description></item>
        /// <item><description>The maximum supported file size is <b>150 MB</b>.</description></item>
        /// <item><description>Image resolution limits: short side ≥ 128 px, long side ≤ 6000 px.</description></item>
        /// <item><description>Video duration limit: ≤ 180s.</description></item>
        /// <item><description>The task completion time is approximately equal to the file duration. For example, embedding a 10-second video takes about 10 seconds.</description></item>
        /// <item><description>If the submission fails, no task record is created, and a synchronous error is returned directly.
        /// Supported file formats (input/output)<table>
        /// <thead>
        /// <tr>
        /// <th>Category</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, WEBP</td>
        /// <td>Same as the input format</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>MP4, MOV, MKV, AVI, TS</td>
        /// <td>Unified MP4 container (H.264, yuv420p), with the same resolution and frame rate as the input</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, OPUS, AMR</td>
        /// <td>Always WAV (PCM 16-bit), with the same sample rate and number of channels as the input</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkEmbedTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkEmbedTaskResponse
        /// </returns>
        public CreateWatermarkEmbedTaskResponse CreateWatermarkEmbedTaskWithOptions(CreateWatermarkEmbedTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Level))
            {
                query["Level"] = request.Level;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkContent))
            {
                query["WatermarkContent"] = request.WatermarkContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkEmbedTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkEmbedTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark embedding task to embed specified watermark content into an image, video, or audio file, and returns a task ID for asynchronous query of the embedded output.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service has two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that receives the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the called site (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a></description></item>
        /// <item><description><b>FileType</b> must match the actual file type. The file type specified for extraction must also match the one specified for embedding.</description></item>
        /// <item><description>The maximum supported file size is <b>150 MB</b>.</description></item>
        /// <item><description>Image resolution limits: short side ≥ 128 px, long side ≤ 6000 px.</description></item>
        /// <item><description>Video duration limit: ≤ 180s.</description></item>
        /// <item><description>The task completion time is approximately equal to the file duration. For example, embedding a 10-second video takes about 10 seconds.</description></item>
        /// <item><description>If the submission fails, no task record is created, and a synchronous error is returned directly.
        /// Supported file formats (input/output)<table>
        /// <thead>
        /// <tr>
        /// <th>Category</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, WEBP</td>
        /// <td>Same as the input format</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>MP4, MOV, MKV, AVI, TS</td>
        /// <td>Unified MP4 container (H.264, yuv420p), with the same resolution and frame rate as the input</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, OPUS, AMR</td>
        /// <td>Always WAV (PCM 16-bit), with the same sample rate and number of channels as the input</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkEmbedTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkEmbedTaskResponse
        /// </returns>
        public async Task<CreateWatermarkEmbedTaskResponse> CreateWatermarkEmbedTaskWithOptionsAsync(CreateWatermarkEmbedTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Level))
            {
                query["Level"] = request.Level;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkContent))
            {
                query["WatermarkContent"] = request.WatermarkContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkEmbedTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkEmbedTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark embedding task to embed specified watermark content into an image, video, or audio file, and returns a task ID for asynchronous query of the embedded output.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service has two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that receives the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the called site (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a></description></item>
        /// <item><description><b>FileType</b> must match the actual file type. The file type specified for extraction must also match the one specified for embedding.</description></item>
        /// <item><description>The maximum supported file size is <b>150 MB</b>.</description></item>
        /// <item><description>Image resolution limits: short side ≥ 128 px, long side ≤ 6000 px.</description></item>
        /// <item><description>Video duration limit: ≤ 180s.</description></item>
        /// <item><description>The task completion time is approximately equal to the file duration. For example, embedding a 10-second video takes about 10 seconds.</description></item>
        /// <item><description>If the submission fails, no task record is created, and a synchronous error is returned directly.
        /// Supported file formats (input/output)<table>
        /// <thead>
        /// <tr>
        /// <th>Category</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, WEBP</td>
        /// <td>Same as the input format</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>MP4, MOV, MKV, AVI, TS</td>
        /// <td>Unified MP4 container (H.264, yuv420p), with the same resolution and frame rate as the input</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, OPUS, AMR</td>
        /// <td>Always WAV (PCM 16-bit), with the same sample rate and number of channels as the input</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkEmbedTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkEmbedTaskResponse
        /// </returns>
        public CreateWatermarkEmbedTaskResponse CreateWatermarkEmbedTask(CreateWatermarkEmbedTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateWatermarkEmbedTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark embedding task to embed specified watermark content into an image, video, or audio file, and returns a task ID for asynchronous query of the embedded output.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service has two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that receives the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the called site (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a></description></item>
        /// <item><description><b>FileType</b> must match the actual file type. The file type specified for extraction must also match the one specified for embedding.</description></item>
        /// <item><description>The maximum supported file size is <b>150 MB</b>.</description></item>
        /// <item><description>Image resolution limits: short side ≥ 128 px, long side ≤ 6000 px.</description></item>
        /// <item><description>Video duration limit: ≤ 180s.</description></item>
        /// <item><description>The task completion time is approximately equal to the file duration. For example, embedding a 10-second video takes about 10 seconds.</description></item>
        /// <item><description>If the submission fails, no task record is created, and a synchronous error is returned directly.
        /// Supported file formats (input/output)<table>
        /// <thead>
        /// <tr>
        /// <th>Category</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, WEBP</td>
        /// <td>Same as the input format</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>MP4, MOV, MKV, AVI, TS</td>
        /// <td>Unified MP4 container (H.264, yuv420p), with the same resolution and frame rate as the input</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, OPUS, AMR</td>
        /// <td>Always WAV (PCM 16-bit), with the same sample rate and number of channels as the input</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkEmbedTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkEmbedTaskResponse
        /// </returns>
        public async Task<CreateWatermarkEmbedTaskResponse> CreateWatermarkEmbedTaskAsync(CreateWatermarkEmbedTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateWatermarkEmbedTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark extraction task to extract invisible watermarks from image, video, or audio files, and returns a task ID for asynchronous query of the extraction results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service is available at two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that processes the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the site you invoke (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a>.</description></item>
        /// <item><description><b>FileType must match the embedding type</b>: Ensure that the file type (image, video, or audio) for extraction is the same as the file type used when the watermark was embedded.</description></item>
        /// <item><description><b>Region isolation</b>: Watermarks embedded in a specific region can only be extracted in the same region. Cross-region extraction results in GetWatermarkExtractTaskResult returning <c>Detected=false</c> (with a prompt in <c>Message</c>), and no irrelevant content from the local region is returned.</description></item>
        /// <item><description><b>File size limit</b>: The maximum file size is <b>150 MB</b>.</description></item>
        /// <item><description><b>Processing duration</b>: Approximately the same as the actual playback duration of the file. For example, a 10-second video is expected to take about 10 seconds to complete the watermark extraction process.
        /// Supported file formats (input)<table>
        /// <thead>
        /// <tr>
        /// <th>Tier</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, and WEBP (same tier as the embedding side)</td>
        /// <td>No media artifacts. Returns Detected and watermark content.</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>FFmpeg-decodable containers such as MP4, MOV, MKV, AVI, and TS</td>
        /// <td>Same as above</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, Opus, and AMR, identified by content</td>
        /// <td>Same as above</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkExtractTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkExtractTaskResponse
        /// </returns>
        public CreateWatermarkExtractTaskResponse CreateWatermarkExtractTaskWithOptions(CreateWatermarkExtractTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkExtractTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkExtractTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark extraction task to extract invisible watermarks from image, video, or audio files, and returns a task ID for asynchronous query of the extraction results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service is available at two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that processes the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the site you invoke (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a>.</description></item>
        /// <item><description><b>FileType must match the embedding type</b>: Ensure that the file type (image, video, or audio) for extraction is the same as the file type used when the watermark was embedded.</description></item>
        /// <item><description><b>Region isolation</b>: Watermarks embedded in a specific region can only be extracted in the same region. Cross-region extraction results in GetWatermarkExtractTaskResult returning <c>Detected=false</c> (with a prompt in <c>Message</c>), and no irrelevant content from the local region is returned.</description></item>
        /// <item><description><b>File size limit</b>: The maximum file size is <b>150 MB</b>.</description></item>
        /// <item><description><b>Processing duration</b>: Approximately the same as the actual playback duration of the file. For example, a 10-second video is expected to take about 10 seconds to complete the watermark extraction process.
        /// Supported file formats (input)<table>
        /// <thead>
        /// <tr>
        /// <th>Tier</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, and WEBP (same tier as the embedding side)</td>
        /// <td>No media artifacts. Returns Detected and watermark content.</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>FFmpeg-decodable containers such as MP4, MOV, MKV, AVI, and TS</td>
        /// <td>Same as above</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, Opus, and AMR, identified by content</td>
        /// <td>Same as above</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkExtractTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkExtractTaskResponse
        /// </returns>
        public async Task<CreateWatermarkExtractTaskResponse> CreateWatermarkExtractTaskWithOptionsAsync(CreateWatermarkExtractTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkExtractTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkExtractTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark extraction task to extract invisible watermarks from image, video, or audio files, and returns a task ID for asynchronous query of the extraction results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service is available at two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that processes the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the site you invoke (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a>.</description></item>
        /// <item><description><b>FileType must match the embedding type</b>: Ensure that the file type (image, video, or audio) for extraction is the same as the file type used when the watermark was embedded.</description></item>
        /// <item><description><b>Region isolation</b>: Watermarks embedded in a specific region can only be extracted in the same region. Cross-region extraction results in GetWatermarkExtractTaskResult returning <c>Detected=false</c> (with a prompt in <c>Message</c>), and no irrelevant content from the local region is returned.</description></item>
        /// <item><description><b>File size limit</b>: The maximum file size is <b>150 MB</b>.</description></item>
        /// <item><description><b>Processing duration</b>: Approximately the same as the actual playback duration of the file. For example, a 10-second video is expected to take about 10 seconds to complete the watermark extraction process.
        /// Supported file formats (input)<table>
        /// <thead>
        /// <tr>
        /// <th>Tier</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, and WEBP (same tier as the embedding side)</td>
        /// <td>No media artifacts. Returns Detected and watermark content.</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>FFmpeg-decodable containers such as MP4, MOV, MKV, AVI, and TS</td>
        /// <td>Same as above</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, Opus, and AMR, identified by content</td>
        /// <td>Same as above</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkExtractTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkExtractTaskResponse
        /// </returns>
        public CreateWatermarkExtractTaskResponse CreateWatermarkExtractTask(CreateWatermarkExtractTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateWatermarkExtractTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an invisible watermark extraction task to extract invisible watermarks from image, video, or audio files, and returns a task ID for asynchronous query of the extraction results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><b>Site and file accessibility</b>: This service is available at two sites: Hangzhou and Singapore (ap-southeast-1). Files are downloaded by the node of the site that processes the request. Both sites can access public URLs, including cross-border retrieval of files from the other site\&quot;s region. However, cross-border link latency and source bucket ACLs are not guaranteed by this service. <b>Upload the file to an Alibaba Cloud OSS bucket in the same region as the site you invoke (Hangzhou site -&gt; regions in the Chinese mainland, Singapore site -&gt; ap-southeast-1), and then use the presigned URL of the file as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single object or the URLs of multiple objects</a>.</description></item>
        /// <item><description><b>FileType must match the embedding type</b>: Ensure that the file type (image, video, or audio) for extraction is the same as the file type used when the watermark was embedded.</description></item>
        /// <item><description><b>Region isolation</b>: Watermarks embedded in a specific region can only be extracted in the same region. Cross-region extraction results in GetWatermarkExtractTaskResult returning <c>Detected=false</c> (with a prompt in <c>Message</c>), and no irrelevant content from the local region is returned.</description></item>
        /// <item><description><b>File size limit</b>: The maximum file size is <b>150 MB</b>.</description></item>
        /// <item><description><b>Processing duration</b>: Approximately the same as the actual playback duration of the file. For example, a 10-second video is expected to take about 10 seconds to complete the watermark extraction process.
        /// Supported file formats (input)<table>
        /// <thead>
        /// <tr>
        /// <th>Tier</th>
        /// <th>Input</th>
        /// <th>Output</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>image</td>
        /// <td>JPEG, JPG, PNG, BMP, and WEBP (same tier as the embedding side)</td>
        /// <td>No media artifacts. Returns Detected and watermark content.</td>
        /// </tr>
        /// <tr>
        /// <td>video</td>
        /// <td>FFmpeg-decodable containers such as MP4, MOV, MKV, AVI, and TS</td>
        /// <td>Same as above</td>
        /// </tr>
        /// <tr>
        /// <td>audio</td>
        /// <td>WAV, MP3, M4A, AAC, FLAC, OGG, WMA, Opus, and AMR, identified by content</td>
        /// <td>Same as above</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkExtractTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkExtractTaskResponse
        /// </returns>
        public async Task<CreateWatermarkExtractTaskResponse> CreateWatermarkExtractTaskAsync(CreateWatermarkExtractTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateWatermarkExtractTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a combined task for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Completes invisible watermark embedding and official C2PA signing in a single call. It first embeds an invisible watermark into an image, video, or audio file, and then applies an official DigiCert C2PA signature to the result. You only need to upload and download the file once.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkSignTaskResponse
        /// </returns>
        public CreateWatermarkSignTaskResponse CreateWatermarkSignTaskWithOptions(CreateWatermarkSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AllowOverwrite))
            {
                query["AllowOverwrite"] = request.AllowOverwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Level))
            {
                query["Level"] = request.Level;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketName))
            {
                query["TargetBucketName"] = request.TargetBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketRegion))
            {
                query["TargetBucketRegion"] = request.TargetBucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetObjectKey))
            {
                query["TargetObjectKey"] = request.TargetObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkContent))
            {
                query["WatermarkContent"] = request.WatermarkContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a combined task for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Completes invisible watermark embedding and official C2PA signing in a single call. It first embeds an invisible watermark into an image, video, or audio file, and then applies an official DigiCert C2PA signature to the result. You only need to upload and download the file once.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkSignTaskResponse
        /// </returns>
        public async Task<CreateWatermarkSignTaskResponse> CreateWatermarkSignTaskWithOptionsAsync(CreateWatermarkSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AllowOverwrite))
            {
                query["AllowOverwrite"] = request.AllowOverwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomAssertions))
            {
                query["CustomAssertions"] = request.CustomAssertions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileUrl))
            {
                query["FileUrl"] = request.FileUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Level))
            {
                query["Level"] = request.Level;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Reserved))
            {
                query["Reserved"] = request.Reserved;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SoftwareAgent))
            {
                query["SoftwareAgent"] = request.SoftwareAgent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["SourceType"] = request.SourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketName))
            {
                query["TargetBucketName"] = request.TargetBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucketRegion))
            {
                query["TargetBucketRegion"] = request.TargetBucketRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetObjectKey))
            {
                query["TargetObjectKey"] = request.TargetObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkContent))
            {
                query["WatermarkContent"] = request.WatermarkContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWatermarkSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWatermarkSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a combined task for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Completes invisible watermark embedding and official C2PA signing in a single call. It first embeds an invisible watermark into an image, video, or audio file, and then applies an official DigiCert C2PA signature to the result. You only need to upload and download the file once.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkSignTaskResponse
        /// </returns>
        public CreateWatermarkSignTaskResponse CreateWatermarkSignTask(CreateWatermarkSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateWatermarkSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a combined task for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Completes invisible watermark embedding and official C2PA signing in a single call. It first embeds an invisible watermark into an image, video, or audio file, and then applies an official DigiCert C2PA signature to the result. You only need to upload and download the file once.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWatermarkSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWatermarkSignTaskResponse
        /// </returns>
        public async Task<CreateWatermarkSignTaskResponse> CreateWatermarkSignTaskAsync(CreateWatermarkSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateWatermarkSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Determines whether an image is AI-generated and returns the detection label and confidence score.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects whether a specified image is AI-generated content (AIGC). You can specify the image to be detected by using an image URL or an OSS ObjectKey.</description></item>
        /// <item><description>You must specify at least one of ImageUrl and ObjectKey. If both are specified, ObjectKey takes precedence.</description></item>
        /// <item><description>When ObjectKey is used, the system verifies whether the ObjectKey belongs to the current caller. Cross-tenant access is not allowed.</description></item>
        /// <item><description>This operation is synchronous and suitable for real-time detection of a single image. If you need asynchronous detection or simultaneous credential detection, use the CreateImageDetectionTask operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectAigcImageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DetectAigcImageResponse
        /// </returns>
        [Obsolete("OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.")]
        // Deprecated
        public DetectAigcImageResponse DetectAigcImageWithOptions(DetectAigcImageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DetectAigcImage",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DetectAigcImageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Determines whether an image is AI-generated and returns the detection label and confidence score.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects whether a specified image is AI-generated content (AIGC). You can specify the image to be detected by using an image URL or an OSS ObjectKey.</description></item>
        /// <item><description>You must specify at least one of ImageUrl and ObjectKey. If both are specified, ObjectKey takes precedence.</description></item>
        /// <item><description>When ObjectKey is used, the system verifies whether the ObjectKey belongs to the current caller. Cross-tenant access is not allowed.</description></item>
        /// <item><description>This operation is synchronous and suitable for real-time detection of a single image. If you need asynchronous detection or simultaneous credential detection, use the CreateImageDetectionTask operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectAigcImageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DetectAigcImageResponse
        /// </returns>
        [Obsolete("OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.")]
        // Deprecated
        public async Task<DetectAigcImageResponse> DetectAigcImageWithOptionsAsync(DetectAigcImageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DetectAigcImage",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DetectAigcImageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Determines whether an image is AI-generated and returns the detection label and confidence score.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects whether a specified image is AI-generated content (AIGC). You can specify the image to be detected by using an image URL or an OSS ObjectKey.</description></item>
        /// <item><description>You must specify at least one of ImageUrl and ObjectKey. If both are specified, ObjectKey takes precedence.</description></item>
        /// <item><description>When ObjectKey is used, the system verifies whether the ObjectKey belongs to the current caller. Cross-tenant access is not allowed.</description></item>
        /// <item><description>This operation is synchronous and suitable for real-time detection of a single image. If you need asynchronous detection or simultaneous credential detection, use the CreateImageDetectionTask operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectAigcImageRequest
        /// </param>
        /// 
        /// <returns>
        /// DetectAigcImageResponse
        /// </returns>
        [Obsolete("OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.")]
        // Deprecated
        public DetectAigcImageResponse DetectAigcImage(DetectAigcImageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DetectAigcImageWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Determines whether an image is AI-generated and returns the detection label and confidence score.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects whether a specified image is AI-generated content (AIGC). You can specify the image to be detected by using an image URL or an OSS ObjectKey.</description></item>
        /// <item><description>You must specify at least one of ImageUrl and ObjectKey. If both are specified, ObjectKey takes precedence.</description></item>
        /// <item><description>When ObjectKey is used, the system verifies whether the ObjectKey belongs to the current caller. Cross-tenant access is not allowed.</description></item>
        /// <item><description>This operation is synchronous and suitable for real-time detection of a single image. If you need asynchronous detection or simultaneous credential detection, use the CreateImageDetectionTask operation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectAigcImageRequest
        /// </param>
        /// 
        /// <returns>
        /// DetectAigcImageResponse
        /// </returns>
        [Obsolete("OpenAPI DetectAigcImage is deprecated, please use AIDeepSign::2026-05-11::CreateImageDetectionTask instead.")]
        // Deprecated
        public async Task<DetectAigcImageResponse> DetectAigcImageAsync(DetectAigcImageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DetectAigcImageWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves basic information about a specified image, such as the file name, format, size, and resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects and returns basic information about an image, including but not limited to the file name, image format (such as JPEG/PNG), file size, and resolution.</description></item>
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL. Currently, only image URLs accessible from the Chinese mainland public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectImageBasicInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DetectImageBasicInfoResponse
        /// </returns>
        public DetectImageBasicInfoResponse DetectImageBasicInfoWithOptions(DetectImageBasicInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DetectImageBasicInfo",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DetectImageBasicInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves basic information about a specified image, such as the file name, format, size, and resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects and returns basic information about an image, including but not limited to the file name, image format (such as JPEG/PNG), file size, and resolution.</description></item>
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL. Currently, only image URLs accessible from the Chinese mainland public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectImageBasicInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DetectImageBasicInfoResponse
        /// </returns>
        public async Task<DetectImageBasicInfoResponse> DetectImageBasicInfoWithOptionsAsync(DetectImageBasicInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DetectImageBasicInfo",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DetectImageBasicInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves basic information about a specified image, such as the file name, format, size, and resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects and returns basic information about an image, including but not limited to the file name, image format (such as JPEG/PNG), file size, and resolution.</description></item>
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL. Currently, only image URLs accessible from the Chinese mainland public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectImageBasicInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// DetectImageBasicInfoResponse
        /// </returns>
        public DetectImageBasicInfoResponse DetectImageBasicInfo(DetectImageBasicInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DetectImageBasicInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves basic information about a specified image, such as the file name, format, size, and resolution.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>This operation detects and returns basic information about an image, including but not limited to the file name, image format (such as JPEG/PNG), file size, and resolution.</description></item>
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL. Currently, only image URLs accessible from the Chinese mainland public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a Chinese mainland region first, and then use the presigned URL of the image as the input parameter for this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DetectImageBasicInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// DetectImageBasicInfoResponse
        /// </returns>
        public async Task<DetectImageBasicInfoResponse> DetectImageBasicInfoAsync(DetectImageBasicInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DetectImageBasicInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks synchronously into the content, prompt, and reasoning text channels of large language model outputs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronous invisible watermark embedding for text across three different channels (content, prompt, and reasoning). Each channel must be Base64-encoded UTF-8 text.</description></item>
        /// <item><description>You must provide at least one non-empty text channel, and the total decoded byte size across all channels must not exceed 64 KiB.</description></item>
        /// <item><description>If the decoded length of a single channel is less than 256 bytes, it may be returned as-is due to insufficient embedding positions and marked with Watermarked=false. This does not indicate a request failure.</description></item>
        /// <item><description>Chinese and English are supported. Other languages will result in a TextWatermarkUnsupportedLanguage error.</description></item>
        /// <item><description>The prompt channel participates only in the embedding process and is not returned in the response.</description></item>
        /// <item><description>For longer text (≤256 KiB), use the EmbedStreamingTextWatermark operation.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>All inputs and outputs must be passed in Base64 encoding, and the server validates the UTF-8 validity after decoding.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedMultiChannelTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedMultiChannelTextWatermarkResponse
        /// </returns>
        public EmbedMultiChannelTextWatermarkResponse EmbedMultiChannelTextWatermarkWithOptions(EmbedMultiChannelTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningContent))
            {
                query["ReasoningContent"] = request.ReasoningContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedMultiChannelTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedMultiChannelTextWatermarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks synchronously into the content, prompt, and reasoning text channels of large language model outputs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronous invisible watermark embedding for text across three different channels (content, prompt, and reasoning). Each channel must be Base64-encoded UTF-8 text.</description></item>
        /// <item><description>You must provide at least one non-empty text channel, and the total decoded byte size across all channels must not exceed 64 KiB.</description></item>
        /// <item><description>If the decoded length of a single channel is less than 256 bytes, it may be returned as-is due to insufficient embedding positions and marked with Watermarked=false. This does not indicate a request failure.</description></item>
        /// <item><description>Chinese and English are supported. Other languages will result in a TextWatermarkUnsupportedLanguage error.</description></item>
        /// <item><description>The prompt channel participates only in the embedding process and is not returned in the response.</description></item>
        /// <item><description>For longer text (≤256 KiB), use the EmbedStreamingTextWatermark operation.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>All inputs and outputs must be passed in Base64 encoding, and the server validates the UTF-8 validity after decoding.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedMultiChannelTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedMultiChannelTextWatermarkResponse
        /// </returns>
        public async Task<EmbedMultiChannelTextWatermarkResponse> EmbedMultiChannelTextWatermarkWithOptionsAsync(EmbedMultiChannelTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningContent))
            {
                query["ReasoningContent"] = request.ReasoningContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedMultiChannelTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedMultiChannelTextWatermarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks synchronously into the content, prompt, and reasoning text channels of large language model outputs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronous invisible watermark embedding for text across three different channels (content, prompt, and reasoning). Each channel must be Base64-encoded UTF-8 text.</description></item>
        /// <item><description>You must provide at least one non-empty text channel, and the total decoded byte size across all channels must not exceed 64 KiB.</description></item>
        /// <item><description>If the decoded length of a single channel is less than 256 bytes, it may be returned as-is due to insufficient embedding positions and marked with Watermarked=false. This does not indicate a request failure.</description></item>
        /// <item><description>Chinese and English are supported. Other languages will result in a TextWatermarkUnsupportedLanguage error.</description></item>
        /// <item><description>The prompt channel participates only in the embedding process and is not returned in the response.</description></item>
        /// <item><description>For longer text (≤256 KiB), use the EmbedStreamingTextWatermark operation.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>All inputs and outputs must be passed in Base64 encoding, and the server validates the UTF-8 validity after decoding.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedMultiChannelTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedMultiChannelTextWatermarkResponse
        /// </returns>
        public EmbedMultiChannelTextWatermarkResponse EmbedMultiChannelTextWatermark(EmbedMultiChannelTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return EmbedMultiChannelTextWatermarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks synchronously into the content, prompt, and reasoning text channels of large language model outputs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronous invisible watermark embedding for text across three different channels (content, prompt, and reasoning). Each channel must be Base64-encoded UTF-8 text.</description></item>
        /// <item><description>You must provide at least one non-empty text channel, and the total decoded byte size across all channels must not exceed 64 KiB.</description></item>
        /// <item><description>If the decoded length of a single channel is less than 256 bytes, it may be returned as-is due to insufficient embedding positions and marked with Watermarked=false. This does not indicate a request failure.</description></item>
        /// <item><description>Chinese and English are supported. Other languages will result in a TextWatermarkUnsupportedLanguage error.</description></item>
        /// <item><description>The prompt channel participates only in the embedding process and is not returned in the response.</description></item>
        /// <item><description>For longer text (≤256 KiB), use the EmbedStreamingTextWatermark operation.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>All inputs and outputs must be passed in Base64 encoding, and the server validates the UTF-8 validity after decoding.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedMultiChannelTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedMultiChannelTextWatermarkResponse
        /// </returns>
        public async Task<EmbedMultiChannelTextWatermarkResponse> EmbedMultiChannelTextWatermarkAsync(EmbedMultiChannelTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await EmbedMultiChannelTextWatermarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks frame by frame into streaming output text.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation embeds invisible watermarks frame by frame into streaming output text, ensuring that the reading experience and semantic content remain unchanged.</description></item>
        /// <item><description>The server is stateless: no task_id exists. The caller must store and pass back the historical output and cursors required for frame concatenation in each frame. Any request can be routed to any instance.</description></item>
        /// <item><description>Each frame synchronously returns the cumulative watermarked full text up to the current point.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages are not supported.</description></item>
        /// <item><description>All text input parameters must be Base64-encoded UTF-8 text. The server explicitly validates UTF-8 compliance after decoding.</description></item>
        /// <item><description>Output parameters are Base64-encoded text and must be decoded before publishing.</description></item>
        /// <item><description>The <c>Content</c> field in the response is the cumulative watermarked full text. Replace the published text entirely with this content. Do not append it, as appending causes exponential bloat.</description></item>
        /// <item><description>The watermark payload is a fixed tracing identifier on the server side. Custom watermark content is not accepted.</description></item>
        /// <item><description>Extraction: After streaming ends, pass the final cumulative watermarked output entirely to ExtractTextWatermark (up to 260 KiB, linked to the streaming limit). Streaming extraction is not required.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedStreamingTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedStreamingTextWatermarkResponse
        /// </returns>
        public EmbedStreamingTextWatermarkResponse EmbedStreamingTextWatermarkWithOptions(EmbedStreamingTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentCommittedBytes))
            {
                query["ContentCommittedBytes"] = request.ContentCommittedBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsFinal))
            {
                query["IsFinal"] = request.IsFinal;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningClosed))
            {
                query["ReasoningClosed"] = request.ReasoningClosed;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningCommittedBytes))
            {
                query["ReasoningCommittedBytes"] = request.ReasoningCommittedBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningContent))
            {
                query["ReasoningContent"] = request.ReasoningContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkedContent))
            {
                query["WatermarkedContent"] = request.WatermarkedContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkedReasoningContent))
            {
                query["WatermarkedReasoningContent"] = request.WatermarkedReasoningContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedStreamingTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedStreamingTextWatermarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks frame by frame into streaming output text.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation embeds invisible watermarks frame by frame into streaming output text, ensuring that the reading experience and semantic content remain unchanged.</description></item>
        /// <item><description>The server is stateless: no task_id exists. The caller must store and pass back the historical output and cursors required for frame concatenation in each frame. Any request can be routed to any instance.</description></item>
        /// <item><description>Each frame synchronously returns the cumulative watermarked full text up to the current point.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages are not supported.</description></item>
        /// <item><description>All text input parameters must be Base64-encoded UTF-8 text. The server explicitly validates UTF-8 compliance after decoding.</description></item>
        /// <item><description>Output parameters are Base64-encoded text and must be decoded before publishing.</description></item>
        /// <item><description>The <c>Content</c> field in the response is the cumulative watermarked full text. Replace the published text entirely with this content. Do not append it, as appending causes exponential bloat.</description></item>
        /// <item><description>The watermark payload is a fixed tracing identifier on the server side. Custom watermark content is not accepted.</description></item>
        /// <item><description>Extraction: After streaming ends, pass the final cumulative watermarked output entirely to ExtractTextWatermark (up to 260 KiB, linked to the streaming limit). Streaming extraction is not required.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedStreamingTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedStreamingTextWatermarkResponse
        /// </returns>
        public async Task<EmbedStreamingTextWatermarkResponse> EmbedStreamingTextWatermarkWithOptionsAsync(EmbedStreamingTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentCommittedBytes))
            {
                query["ContentCommittedBytes"] = request.ContentCommittedBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsFinal))
            {
                query["IsFinal"] = request.IsFinal;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningClosed))
            {
                query["ReasoningClosed"] = request.ReasoningClosed;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningCommittedBytes))
            {
                query["ReasoningCommittedBytes"] = request.ReasoningCommittedBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReasoningContent))
            {
                query["ReasoningContent"] = request.ReasoningContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkedContent))
            {
                query["WatermarkedContent"] = request.WatermarkedContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WatermarkedReasoningContent))
            {
                query["WatermarkedReasoningContent"] = request.WatermarkedReasoningContent;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedStreamingTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedStreamingTextWatermarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks frame by frame into streaming output text.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation embeds invisible watermarks frame by frame into streaming output text, ensuring that the reading experience and semantic content remain unchanged.</description></item>
        /// <item><description>The server is stateless: no task_id exists. The caller must store and pass back the historical output and cursors required for frame concatenation in each frame. Any request can be routed to any instance.</description></item>
        /// <item><description>Each frame synchronously returns the cumulative watermarked full text up to the current point.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages are not supported.</description></item>
        /// <item><description>All text input parameters must be Base64-encoded UTF-8 text. The server explicitly validates UTF-8 compliance after decoding.</description></item>
        /// <item><description>Output parameters are Base64-encoded text and must be decoded before publishing.</description></item>
        /// <item><description>The <c>Content</c> field in the response is the cumulative watermarked full text. Replace the published text entirely with this content. Do not append it, as appending causes exponential bloat.</description></item>
        /// <item><description>The watermark payload is a fixed tracing identifier on the server side. Custom watermark content is not accepted.</description></item>
        /// <item><description>Extraction: After streaming ends, pass the final cumulative watermarked output entirely to ExtractTextWatermark (up to 260 KiB, linked to the streaming limit). Streaming extraction is not required.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedStreamingTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedStreamingTextWatermarkResponse
        /// </returns>
        public EmbedStreamingTextWatermarkResponse EmbedStreamingTextWatermark(EmbedStreamingTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return EmbedStreamingTextWatermarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Embeds invisible watermarks frame by frame into streaming output text.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation embeds invisible watermarks frame by frame into streaming output text, ensuring that the reading experience and semantic content remain unchanged.</description></item>
        /// <item><description>The server is stateless: no task_id exists. The caller must store and pass back the historical output and cursors required for frame concatenation in each frame. Any request can be routed to any instance.</description></item>
        /// <item><description>Each frame synchronously returns the cumulative watermarked full text up to the current point.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages are not supported.</description></item>
        /// <item><description>All text input parameters must be Base64-encoded UTF-8 text. The server explicitly validates UTF-8 compliance after decoding.</description></item>
        /// <item><description>Output parameters are Base64-encoded text and must be decoded before publishing.</description></item>
        /// <item><description>The <c>Content</c> field in the response is the cumulative watermarked full text. Replace the published text entirely with this content. Do not append it, as appending causes exponential bloat.</description></item>
        /// <item><description>The watermark payload is a fixed tracing identifier on the server side. Custom watermark content is not accepted.</description></item>
        /// <item><description>Extraction: After streaming ends, pass the final cumulative watermarked output entirely to ExtractTextWatermark (up to 260 KiB, linked to the streaming limit). Streaming extraction is not required.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedStreamingTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedStreamingTextWatermarkResponse
        /// </returns>
        public async Task<EmbedStreamingTextWatermarkResponse> EmbedStreamingTextWatermarkAsync(EmbedStreamingTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await EmbedStreamingTextWatermarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously embeds an invisible watermark into Chinese or English text while preserving semantics and readability.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronously embedding an invisible watermark into a piece of Chinese or English text, ensuring that the reading experience and the semantics of the original content remain unchanged.</description></item>
        /// <item><description>The text must be passed in Base64 encoding. The maximum size of the decoded UTF-8 bytes is 64 KiB.</description></item>
        /// <item><description>If the text length is less than 256 bytes, it may be returned as-is due to insufficient embedding positions. In this case, <c>Watermarked=false</c>.</description></item>
        /// <item><description>Custom watermark content is not accepted. The watermark payload is a fixed tracing identifier on the server side.</description></item>
        /// <item><description>Only Chinese and English are supported. Other languages will result in a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All inputs and outputs are Base64-encoded UTF-8 text, and the server validates UTF-8 validity.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedTextWatermarkResponse
        /// </returns>
        public EmbedTextWatermarkResponse EmbedTextWatermarkWithOptions(EmbedTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedTextWatermarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously embeds an invisible watermark into Chinese or English text while preserving semantics and readability.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronously embedding an invisible watermark into a piece of Chinese or English text, ensuring that the reading experience and the semantics of the original content remain unchanged.</description></item>
        /// <item><description>The text must be passed in Base64 encoding. The maximum size of the decoded UTF-8 bytes is 64 KiB.</description></item>
        /// <item><description>If the text length is less than 256 bytes, it may be returned as-is due to insufficient embedding positions. In this case, <c>Watermarked=false</c>.</description></item>
        /// <item><description>Custom watermark content is not accepted. The watermark payload is a fixed tracing identifier on the server side.</description></item>
        /// <item><description>Only Chinese and English are supported. Other languages will result in a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All inputs and outputs are Base64-encoded UTF-8 text, and the server validates UTF-8 validity.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EmbedTextWatermarkResponse
        /// </returns>
        public async Task<EmbedTextWatermarkResponse> EmbedTextWatermarkWithOptionsAsync(EmbedTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EmbedTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EmbedTextWatermarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously embeds an invisible watermark into Chinese or English text while preserving semantics and readability.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronously embedding an invisible watermark into a piece of Chinese or English text, ensuring that the reading experience and the semantics of the original content remain unchanged.</description></item>
        /// <item><description>The text must be passed in Base64 encoding. The maximum size of the decoded UTF-8 bytes is 64 KiB.</description></item>
        /// <item><description>If the text length is less than 256 bytes, it may be returned as-is due to insufficient embedding positions. In this case, <c>Watermarked=false</c>.</description></item>
        /// <item><description>Custom watermark content is not accepted. The watermark payload is a fixed tracing identifier on the server side.</description></item>
        /// <item><description>Only Chinese and English are supported. Other languages will result in a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All inputs and outputs are Base64-encoded UTF-8 text, and the server validates UTF-8 validity.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedTextWatermarkResponse
        /// </returns>
        public EmbedTextWatermarkResponse EmbedTextWatermark(EmbedTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return EmbedTextWatermarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously embeds an invisible watermark into Chinese or English text while preserving semantics and readability.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request instructions</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports synchronously embedding an invisible watermark into a piece of Chinese or English text, ensuring that the reading experience and the semantics of the original content remain unchanged.</description></item>
        /// <item><description>The text must be passed in Base64 encoding. The maximum size of the decoded UTF-8 bytes is 64 KiB.</description></item>
        /// <item><description>If the text length is less than 256 bytes, it may be returned as-is due to insufficient embedding positions. In this case, <c>Watermarked=false</c>.</description></item>
        /// <item><description>Custom watermark content is not accepted. The watermark payload is a fixed tracing identifier on the server side.</description></item>
        /// <item><description>Only Chinese and English are supported. Other languages will result in a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All inputs and outputs are Base64-encoded UTF-8 text, and the server validates UTF-8 validity.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EmbedTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// EmbedTextWatermarkResponse
        /// </returns>
        public async Task<EmbedTextWatermarkResponse> EmbedTextWatermarkAsync(EmbedTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await EmbedTextWatermarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously detects whether text contains an invisible text watermark for a specified account and provides hit details.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation synchronously detects whether a piece of text contains an invisible text watermark embedded by this service and provides detailed hierarchical hit information.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages return a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All text input parameters must be submitted in Base64-encoded UTF-8 format, and the decoded raw byte size must not exceed 260 KiB.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>The extraction process may take a long time, especially for large texts close to the size limit. Set a reasonable timeout period for the client.</description></item>
        /// <item><description>If <c>Detected</c> is <c>false</c> and the request is successful, no watermark is detected. This differs from a failure caused by a service exception.</description></item>
        /// <item><description>The optional parameter <c>FromStart</c> specifies whether to start scanning from the beginning of the text. The default value is <c>false</c>. The <c>IncludePoints</c> parameter specifies whether to return specific hit point details. By default, hit point details are not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExtractTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExtractTextWatermarkResponse
        /// </returns>
        public ExtractTextWatermarkResponse ExtractTextWatermarkWithOptions(ExtractTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromStart))
            {
                query["FromStart"] = request.FromStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludePoints))
            {
                query["IncludePoints"] = request.IncludePoints;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Text))
            {
                query["Text"] = request.Text;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExtractTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExtractTextWatermarkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously detects whether text contains an invisible text watermark for a specified account and provides hit details.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation synchronously detects whether a piece of text contains an invisible text watermark embedded by this service and provides detailed hierarchical hit information.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages return a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All text input parameters must be submitted in Base64-encoded UTF-8 format, and the decoded raw byte size must not exceed 260 KiB.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>The extraction process may take a long time, especially for large texts close to the size limit. Set a reasonable timeout period for the client.</description></item>
        /// <item><description>If <c>Detected</c> is <c>false</c> and the request is successful, no watermark is detected. This differs from a failure caused by a service exception.</description></item>
        /// <item><description>The optional parameter <c>FromStart</c> specifies whether to start scanning from the beginning of the text. The default value is <c>false</c>. The <c>IncludePoints</c> parameter specifies whether to return specific hit point details. By default, hit point details are not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExtractTextWatermarkRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExtractTextWatermarkResponse
        /// </returns>
        public async Task<ExtractTextWatermarkResponse> ExtractTextWatermarkWithOptionsAsync(ExtractTextWatermarkRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FromStart))
            {
                query["FromStart"] = request.FromStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludePoints))
            {
                query["IncludePoints"] = request.IncludePoints;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Text))
            {
                query["Text"] = request.Text;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExtractTextWatermark",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExtractTextWatermarkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously detects whether text contains an invisible text watermark for a specified account and provides hit details.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation synchronously detects whether a piece of text contains an invisible text watermark embedded by this service and provides detailed hierarchical hit information.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages return a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All text input parameters must be submitted in Base64-encoded UTF-8 format, and the decoded raw byte size must not exceed 260 KiB.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>The extraction process may take a long time, especially for large texts close to the size limit. Set a reasonable timeout period for the client.</description></item>
        /// <item><description>If <c>Detected</c> is <c>false</c> and the request is successful, no watermark is detected. This differs from a failure caused by a service exception.</description></item>
        /// <item><description>The optional parameter <c>FromStart</c> specifies whether to start scanning from the beginning of the text. The default value is <c>false</c>. The <c>IncludePoints</c> parameter specifies whether to return specific hit point details. By default, hit point details are not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExtractTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// ExtractTextWatermarkResponse
        /// </returns>
        public ExtractTextWatermarkResponse ExtractTextWatermark(ExtractTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ExtractTextWatermarkWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Synchronously detects whether text contains an invisible text watermark for a specified account and provides hit details.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation synchronously detects whether a piece of text contains an invisible text watermark embedded by this service and provides detailed hierarchical hit information.</description></item>
        /// <item><description>Supported languages are Chinese and English. Other languages return a <c>TextWatermarkUnsupportedLanguage</c> error.</description></item>
        /// <item><description>All text input parameters must be submitted in Base64-encoded UTF-8 format, and the decoded raw byte size must not exceed 260 KiB.</description></item>
        /// <item><description>The watermark content is generated by the server and cannot be customized.</description></item>
        /// <item><description>The extraction process may take a long time, especially for large texts close to the size limit. Set a reasonable timeout period for the client.</description></item>
        /// <item><description>If <c>Detected</c> is <c>false</c> and the request is successful, no watermark is detected. This differs from a failure caused by a service exception.</description></item>
        /// <item><description>The optional parameter <c>FromStart</c> specifies whether to start scanning from the beginning of the text. The default value is <c>false</c>. The <c>IncludePoints</c> parameter specifies whether to return specific hit point details. By default, hit point details are not returned.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ExtractTextWatermarkRequest
        /// </param>
        /// 
        /// <returns>
        /// ExtractTextWatermarkResponse
        /// </returns>
        public async Task<ExtractTextWatermarkResponse> ExtractTextWatermarkAsync(ExtractTextWatermarkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ExtractTextWatermarkWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a single-file or OSS bucket batch C2PA signing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the status and final results of a node created by calling <c>CreateC2paSignTask</c> or <c>CreateC2paBucketSignTask</c>.</description></item>
        /// <item><description>It supports querying signing nodes for images, videos, and multiple audio formats such as FLAC, M4A, MP3, and WAV.</description></item>
        /// <item><description>For <c>BUCKET</c> nodes, intermediate statistics information is not provided when the node is in the <c>PROCESSING</c>, <c>PAUSING</c>, <c>PAUSED</c>, or <c>CANCELING</c> state. Complete statistics information and the report location are returned only after the node enters the <c>SUCCEEDED</c> or <c>CANCELED</c> state.</description></item>
        /// <item><description>A valid <c>TaskId</c> must be provided for the query. This ID must be the value returned when the node was created. Standard UUID formats and node IDs compatible with legacy decimal formats are supported.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetC2paSignResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetC2paSignResultResponse
        /// </returns>
        public GetC2paSignResultResponse GetC2paSignResultWithOptions(GetC2paSignResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetC2paSignResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetC2paSignResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a single-file or OSS bucket batch C2PA signing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the status and final results of a node created by calling <c>CreateC2paSignTask</c> or <c>CreateC2paBucketSignTask</c>.</description></item>
        /// <item><description>It supports querying signing nodes for images, videos, and multiple audio formats such as FLAC, M4A, MP3, and WAV.</description></item>
        /// <item><description>For <c>BUCKET</c> nodes, intermediate statistics information is not provided when the node is in the <c>PROCESSING</c>, <c>PAUSING</c>, <c>PAUSED</c>, or <c>CANCELING</c> state. Complete statistics information and the report location are returned only after the node enters the <c>SUCCEEDED</c> or <c>CANCELED</c> state.</description></item>
        /// <item><description>A valid <c>TaskId</c> must be provided for the query. This ID must be the value returned when the node was created. Standard UUID formats and node IDs compatible with legacy decimal formats are supported.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetC2paSignResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetC2paSignResultResponse
        /// </returns>
        public async Task<GetC2paSignResultResponse> GetC2paSignResultWithOptionsAsync(GetC2paSignResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetC2paSignResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetC2paSignResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a single-file or OSS bucket batch C2PA signing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the status and final results of a node created by calling <c>CreateC2paSignTask</c> or <c>CreateC2paBucketSignTask</c>.</description></item>
        /// <item><description>It supports querying signing nodes for images, videos, and multiple audio formats such as FLAC, M4A, MP3, and WAV.</description></item>
        /// <item><description>For <c>BUCKET</c> nodes, intermediate statistics information is not provided when the node is in the <c>PROCESSING</c>, <c>PAUSING</c>, <c>PAUSED</c>, or <c>CANCELING</c> state. Complete statistics information and the report location are returned only after the node enters the <c>SUCCEEDED</c> or <c>CANCELED</c> state.</description></item>
        /// <item><description>A valid <c>TaskId</c> must be provided for the query. This ID must be the value returned when the node was created. Standard UUID formats and node IDs compatible with legacy decimal formats are supported.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetC2paSignResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetC2paSignResultResponse
        /// </returns>
        public GetC2paSignResultResponse GetC2paSignResult(GetC2paSignResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetC2paSignResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a single-file or OSS bucket batch C2PA signing task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the status and final results of a node created by calling <c>CreateC2paSignTask</c> or <c>CreateC2paBucketSignTask</c>.</description></item>
        /// <item><description>It supports querying signing nodes for images, videos, and multiple audio formats such as FLAC, M4A, MP3, and WAV.</description></item>
        /// <item><description>For <c>BUCKET</c> nodes, intermediate statistics information is not provided when the node is in the <c>PROCESSING</c>, <c>PAUSING</c>, <c>PAUSED</c>, or <c>CANCELING</c> state. Complete statistics information and the report location are returned only after the node enters the <c>SUCCEEDED</c> or <c>CANCELED</c> state.</description></item>
        /// <item><description>A valid <c>TaskId</c> must be provided for the query. This ID must be the value returned when the node was created. Standard UUID formats and node IDs compatible with legacy decimal formats are supported.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetC2paSignResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetC2paSignResultResponse
        /// </returns>
        public async Task<GetC2paSignResultResponse> GetC2paSignResultAsync(GetC2paSignResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetC2paSignResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image defect detection task, including the abnormality score and reason.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries the execution status and results of an image defect detection task created by calling <c>CreateImageDefectDetectionTask</c>. Make sure to follow these polling conventions:</para>
        /// <list type="bullet">
        /// <item><description><b>Recommended polling interval of no less than 5 seconds</b>: When a task is in the <c>running</c> state, each call to this operation triggers an actual downstream query. Polling too frequently only increases the system load and does not speed up the return of results.</description></item>
        /// <item><description><b>Total timeout of 30 minutes</b>: If no result is received within 30 minutes after the task is created, the server marks the task as <c>failed</c> and attaches the message <c>poll timeout: no result within 30m0s</c>. After that, the task no longer initiates new query requests to the downstream service.</description></item>
        /// <item><description>After a task reaches the <c>succeeded</c> or <c>failed</c> desired state, subsequent calls to this operation directly return the stored results without triggering additional downstream processing.
        /// Note that the content in the <c>Result</c> field may be HTML-escaped JSON data. You must unescape the data before parsing it.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDefectDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageDefectDetectionTaskResultResponse
        /// </returns>
        public GetImageDefectDetectionTaskResultResponse GetImageDefectDetectionTaskResultWithOptions(GetImageDefectDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageDefectDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageDefectDetectionTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image defect detection task, including the abnormality score and reason.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries the execution status and results of an image defect detection task created by calling <c>CreateImageDefectDetectionTask</c>. Make sure to follow these polling conventions:</para>
        /// <list type="bullet">
        /// <item><description><b>Recommended polling interval of no less than 5 seconds</b>: When a task is in the <c>running</c> state, each call to this operation triggers an actual downstream query. Polling too frequently only increases the system load and does not speed up the return of results.</description></item>
        /// <item><description><b>Total timeout of 30 minutes</b>: If no result is received within 30 minutes after the task is created, the server marks the task as <c>failed</c> and attaches the message <c>poll timeout: no result within 30m0s</c>. After that, the task no longer initiates new query requests to the downstream service.</description></item>
        /// <item><description>After a task reaches the <c>succeeded</c> or <c>failed</c> desired state, subsequent calls to this operation directly return the stored results without triggering additional downstream processing.
        /// Note that the content in the <c>Result</c> field may be HTML-escaped JSON data. You must unescape the data before parsing it.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDefectDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageDefectDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageDefectDetectionTaskResultResponse> GetImageDefectDetectionTaskResultWithOptionsAsync(GetImageDefectDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageDefectDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageDefectDetectionTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image defect detection task, including the abnormality score and reason.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries the execution status and results of an image defect detection task created by calling <c>CreateImageDefectDetectionTask</c>. Make sure to follow these polling conventions:</para>
        /// <list type="bullet">
        /// <item><description><b>Recommended polling interval of no less than 5 seconds</b>: When a task is in the <c>running</c> state, each call to this operation triggers an actual downstream query. Polling too frequently only increases the system load and does not speed up the return of results.</description></item>
        /// <item><description><b>Total timeout of 30 minutes</b>: If no result is received within 30 minutes after the task is created, the server marks the task as <c>failed</c> and attaches the message <c>poll timeout: no result within 30m0s</c>. After that, the task no longer initiates new query requests to the downstream service.</description></item>
        /// <item><description>After a task reaches the <c>succeeded</c> or <c>failed</c> desired state, subsequent calls to this operation directly return the stored results without triggering additional downstream processing.
        /// Note that the content in the <c>Result</c> field may be HTML-escaped JSON data. You must unescape the data before parsing it.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDefectDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageDefectDetectionTaskResultResponse
        /// </returns>
        public GetImageDefectDetectionTaskResultResponse GetImageDefectDetectionTaskResult(GetImageDefectDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetImageDefectDetectionTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image defect detection task, including the abnormality score and reason.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries the execution status and results of an image defect detection task created by calling <c>CreateImageDefectDetectionTask</c>. Make sure to follow these polling conventions:</para>
        /// <list type="bullet">
        /// <item><description><b>Recommended polling interval of no less than 5 seconds</b>: When a task is in the <c>running</c> state, each call to this operation triggers an actual downstream query. Polling too frequently only increases the system load and does not speed up the return of results.</description></item>
        /// <item><description><b>Total timeout of 30 minutes</b>: If no result is received within 30 minutes after the task is created, the server marks the task as <c>failed</c> and attaches the message <c>poll timeout: no result within 30m0s</c>. After that, the task no longer initiates new query requests to the downstream service.</description></item>
        /// <item><description>After a task reaches the <c>succeeded</c> or <c>failed</c> desired state, subsequent calls to this operation directly return the stored results without triggering additional downstream processing.
        /// Note that the content in the <c>Result</c> field may be HTML-escaped JSON data. You must unescape the data before parsing it.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDefectDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageDefectDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageDefectDetectionTaskResultResponse> GetImageDefectDetectionTaskResultAsync(GetImageDefectDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetImageDefectDetectionTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image detection task created by calling CreateImageDetectionTask.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>Call this operation to query the execution status and results of a specified image detection task, including AIGC detection labels and tampering detection results. Poll the task at an interval of 2 to 5 seconds until the task status changes to succeeded or failed.</para>
        /// <h2>Precautions</h2>
        /// <list type="bullet">
        /// <item><description>Make sure that you use a valid TaskId for the query.</description></item>
        /// <item><description>If the task is not completed, appropriately increase the polling interval to avoid resource waste caused by frequent requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageDetectionTaskResultResponse
        /// </returns>
        public GetImageDetectionTaskResultResponse GetImageDetectionTaskResultWithOptions(GetImageDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageDetectionTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image detection task created by calling CreateImageDetectionTask.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>Call this operation to query the execution status and results of a specified image detection task, including AIGC detection labels and tampering detection results. Poll the task at an interval of 2 to 5 seconds until the task status changes to succeeded or failed.</para>
        /// <h2>Precautions</h2>
        /// <list type="bullet">
        /// <item><description>Make sure that you use a valid TaskId for the query.</description></item>
        /// <item><description>If the task is not completed, appropriately increase the polling interval to avoid resource waste caused by frequent requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageDetectionTaskResultResponse> GetImageDetectionTaskResultWithOptionsAsync(GetImageDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageDetectionTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image detection task created by calling CreateImageDetectionTask.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>Call this operation to query the execution status and results of a specified image detection task, including AIGC detection labels and tampering detection results. Poll the task at an interval of 2 to 5 seconds until the task status changes to succeeded or failed.</para>
        /// <h2>Precautions</h2>
        /// <list type="bullet">
        /// <item><description>Make sure that you use a valid TaskId for the query.</description></item>
        /// <item><description>If the task is not completed, appropriately increase the polling interval to avoid resource waste caused by frequent requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageDetectionTaskResultResponse
        /// </returns>
        public GetImageDetectionTaskResultResponse GetImageDetectionTaskResult(GetImageDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetImageDetectionTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of an image detection task created by calling CreateImageDetectionTask.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>Call this operation to query the execution status and results of a specified image detection task, including AIGC detection labels and tampering detection results. Poll the task at an interval of 2 to 5 seconds until the task status changes to succeeded or failed.</para>
        /// <h2>Precautions</h2>
        /// <list type="bullet">
        /// <item><description>Make sure that you use a valid TaskId for the query.</description></item>
        /// <item><description>If the task is not completed, appropriately increase the polling interval to avoid resource waste caused by frequent requests.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageDetectionTaskResultResponse> GetImageDetectionTaskResultAsync(GetImageDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetImageDetectionTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and list of abnormal items for an individual income tax screenshot detection task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. Polling more frequently while the task is in <c>running</c> status does not return results faster.</description></item>
        /// <item><description><b>Total timeout</b>: If no result is obtained within 30 minutes after the task is created, the task is marked as <c>failed</c> with the Message <c>poll timeout: no result within 30m0s</c>.</description></item>
        /// <item><description><b>Desired state handling</b>: <c>succeeded</c> and <c>failed</c> are the final states of the task. The result does not change after the task reaches either state.</description></item>
        /// <item><description><b>Items is an empty array</b>: This indicates that no abnormal items are detected. It is not an error.</description></item>
        /// <item><description><b>Coordinates may be an empty array</b>: Some abnormalities are image-wide in nature (for example, quality issues affecting the entire image) and cannot be located within a specific bounding box. In this case, <c>Coordinates</c> is an empty array, but the abnormal item itself is still valid and should still be presented to the user.</description></item>
        /// <item><description><b>Stage is an open value set</b>: Future versions may introduce new <c>Stage</c> values. Display unknown values as-is. Do not perform whitelist validation on <c>Stage</c> or filter abnormal items based on it.</description></item>
        /// <item><description><b>quality stage</b>: A <c>Stage</c> value of <c>quality</c> indicates that the image quality is too low and the detection result has low confidence. Prompt the user to resubmit a clear original screenshot and run the detection again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageIncomeTaxDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageIncomeTaxDetectionTaskResultResponse
        /// </returns>
        public GetImageIncomeTaxDetectionTaskResultResponse GetImageIncomeTaxDetectionTaskResultWithOptions(GetImageIncomeTaxDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageIncomeTaxDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageIncomeTaxDetectionTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and list of abnormal items for an individual income tax screenshot detection task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. Polling more frequently while the task is in <c>running</c> status does not return results faster.</description></item>
        /// <item><description><b>Total timeout</b>: If no result is obtained within 30 minutes after the task is created, the task is marked as <c>failed</c> with the Message <c>poll timeout: no result within 30m0s</c>.</description></item>
        /// <item><description><b>Desired state handling</b>: <c>succeeded</c> and <c>failed</c> are the final states of the task. The result does not change after the task reaches either state.</description></item>
        /// <item><description><b>Items is an empty array</b>: This indicates that no abnormal items are detected. It is not an error.</description></item>
        /// <item><description><b>Coordinates may be an empty array</b>: Some abnormalities are image-wide in nature (for example, quality issues affecting the entire image) and cannot be located within a specific bounding box. In this case, <c>Coordinates</c> is an empty array, but the abnormal item itself is still valid and should still be presented to the user.</description></item>
        /// <item><description><b>Stage is an open value set</b>: Future versions may introduce new <c>Stage</c> values. Display unknown values as-is. Do not perform whitelist validation on <c>Stage</c> or filter abnormal items based on it.</description></item>
        /// <item><description><b>quality stage</b>: A <c>Stage</c> value of <c>quality</c> indicates that the image quality is too low and the detection result has low confidence. Prompt the user to resubmit a clear original screenshot and run the detection again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageIncomeTaxDetectionTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageIncomeTaxDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageIncomeTaxDetectionTaskResultResponse> GetImageIncomeTaxDetectionTaskResultWithOptionsAsync(GetImageIncomeTaxDetectionTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetImageIncomeTaxDetectionTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageIncomeTaxDetectionTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and list of abnormal items for an individual income tax screenshot detection task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. Polling more frequently while the task is in <c>running</c> status does not return results faster.</description></item>
        /// <item><description><b>Total timeout</b>: If no result is obtained within 30 minutes after the task is created, the task is marked as <c>failed</c> with the Message <c>poll timeout: no result within 30m0s</c>.</description></item>
        /// <item><description><b>Desired state handling</b>: <c>succeeded</c> and <c>failed</c> are the final states of the task. The result does not change after the task reaches either state.</description></item>
        /// <item><description><b>Items is an empty array</b>: This indicates that no abnormal items are detected. It is not an error.</description></item>
        /// <item><description><b>Coordinates may be an empty array</b>: Some abnormalities are image-wide in nature (for example, quality issues affecting the entire image) and cannot be located within a specific bounding box. In this case, <c>Coordinates</c> is an empty array, but the abnormal item itself is still valid and should still be presented to the user.</description></item>
        /// <item><description><b>Stage is an open value set</b>: Future versions may introduce new <c>Stage</c> values. Display unknown values as-is. Do not perform whitelist validation on <c>Stage</c> or filter abnormal items based on it.</description></item>
        /// <item><description><b>quality stage</b>: A <c>Stage</c> value of <c>quality</c> indicates that the image quality is too low and the detection result has low confidence. Prompt the user to resubmit a clear original screenshot and run the detection again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageIncomeTaxDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageIncomeTaxDetectionTaskResultResponse
        /// </returns>
        public GetImageIncomeTaxDetectionTaskResultResponse GetImageIncomeTaxDetectionTaskResult(GetImageIncomeTaxDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetImageIncomeTaxDetectionTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and list of abnormal items for an individual income tax screenshot detection task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. Polling more frequently while the task is in <c>running</c> status does not return results faster.</description></item>
        /// <item><description><b>Total timeout</b>: If no result is obtained within 30 minutes after the task is created, the task is marked as <c>failed</c> with the Message <c>poll timeout: no result within 30m0s</c>.</description></item>
        /// <item><description><b>Desired state handling</b>: <c>succeeded</c> and <c>failed</c> are the final states of the task. The result does not change after the task reaches either state.</description></item>
        /// <item><description><b>Items is an empty array</b>: This indicates that no abnormal items are detected. It is not an error.</description></item>
        /// <item><description><b>Coordinates may be an empty array</b>: Some abnormalities are image-wide in nature (for example, quality issues affecting the entire image) and cannot be located within a specific bounding box. In this case, <c>Coordinates</c> is an empty array, but the abnormal item itself is still valid and should still be presented to the user.</description></item>
        /// <item><description><b>Stage is an open value set</b>: Future versions may introduce new <c>Stage</c> values. Display unknown values as-is. Do not perform whitelist validation on <c>Stage</c> or filter abnormal items based on it.</description></item>
        /// <item><description><b>quality stage</b>: A <c>Stage</c> value of <c>quality</c> indicates that the image quality is too low and the detection result has low confidence. Prompt the user to resubmit a clear original screenshot and run the detection again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageIncomeTaxDetectionTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageIncomeTaxDetectionTaskResultResponse
        /// </returns>
        public async Task<GetImageIncomeTaxDetectionTaskResultResponse> GetImageIncomeTaxDetectionTaskResultAsync(GetImageIncomeTaxDetectionTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetImageIncomeTaxDetectionTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and result of an asynchronous image generation task and retrieves the image download URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and result of an asynchronous image generation task created by <c>CreateImageTask</c>.</description></item>
        /// <item><description>Poll at intervals of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// <item><description>The image download URL (Url) returned after the task succeeds is a pre-signed URL that is valid for 1 hour.</description></item>
        /// <item><description>To ensure idempotence of the request, set the <c>ClientToken</c> parameter.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageTaskResultResponse
        /// </returns>
        public GetImageTaskResultResponse GetImageTaskResultWithOptions(GetImageTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetImageTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and result of an asynchronous image generation task and retrieves the image download URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and result of an asynchronous image generation task created by <c>CreateImageTask</c>.</description></item>
        /// <item><description>Poll at intervals of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// <item><description>The image download URL (Url) returned after the task succeeds is a pre-signed URL that is valid for 1 hour.</description></item>
        /// <item><description>To ensure idempotence of the request, set the <c>ClientToken</c> parameter.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageTaskResultResponse
        /// </returns>
        public async Task<GetImageTaskResultResponse> GetImageTaskResultWithOptionsAsync(GetImageTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetImageTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and result of an asynchronous image generation task and retrieves the image download URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and result of an asynchronous image generation task created by <c>CreateImageTask</c>.</description></item>
        /// <item><description>Poll at intervals of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// <item><description>The image download URL (Url) returned after the task succeeds is a pre-signed URL that is valid for 1 hour.</description></item>
        /// <item><description>To ensure idempotence of the request, set the <c>ClientToken</c> parameter.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageTaskResultResponse
        /// </returns>
        public GetImageTaskResultResponse GetImageTaskResult(GetImageTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetImageTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and result of an asynchronous image generation task and retrieves the image download URL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and result of an asynchronous image generation task created by <c>CreateImageTask</c>.</description></item>
        /// <item><description>Poll at intervals of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// <item><description>The image download URL (Url) returned after the task succeeds is a pre-signed URL that is valid for 1 hour.</description></item>
        /// <item><description>To ensure idempotence of the request, set the <c>ClientToken</c> parameter.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetImageTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageTaskResultResponse
        /// </returns>
        public async Task<GetImageTaskResultResponse> GetImageTaskResultAsync(GetImageTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetImageTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a sensitive information scan task, and returns the details of the sensitive data discovered by the scan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and results of a sensitive information scan task created by calling <c>CreateSensitiveScanTask</c>.</description></item>
        /// <item><description>Poll the task at an interval of 3 to 5 seconds until the task status changes to <c>completed</c> or <c>terminated</c>.</description></item>
        /// <item><description>The <c>ClientToken</c> parameter is used to ensure the idempotence of the request. It is generated by the client and must be unique across different requests. It supports ASCII characters and can be up to 64 characters in length.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSensitiveScanResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSensitiveScanResultResponse
        /// </returns>
        public GetSensitiveScanResultResponse GetSensitiveScanResultWithOptions(GetSensitiveScanResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetSensitiveScanResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSensitiveScanResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a sensitive information scan task, and returns the details of the sensitive data discovered by the scan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and results of a sensitive information scan task created by calling <c>CreateSensitiveScanTask</c>.</description></item>
        /// <item><description>Poll the task at an interval of 3 to 5 seconds until the task status changes to <c>completed</c> or <c>terminated</c>.</description></item>
        /// <item><description>The <c>ClientToken</c> parameter is used to ensure the idempotence of the request. It is generated by the client and must be unique across different requests. It supports ASCII characters and can be up to 64 characters in length.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSensitiveScanResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSensitiveScanResultResponse
        /// </returns>
        public async Task<GetSensitiveScanResultResponse> GetSensitiveScanResultWithOptionsAsync(GetSensitiveScanResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetSensitiveScanResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSensitiveScanResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a sensitive information scan task, and returns the details of the sensitive data discovered by the scan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and results of a sensitive information scan task created by calling <c>CreateSensitiveScanTask</c>.</description></item>
        /// <item><description>Poll the task at an interval of 3 to 5 seconds until the task status changes to <c>completed</c> or <c>terminated</c>.</description></item>
        /// <item><description>The <c>ClientToken</c> parameter is used to ensure the idempotence of the request. It is generated by the client and must be unique across different requests. It supports ASCII characters and can be up to 64 characters in length.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSensitiveScanResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSensitiveScanResultResponse
        /// </returns>
        public GetSensitiveScanResultResponse GetSensitiveScanResult(GetSensitiveScanResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSensitiveScanResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and results of a sensitive information scan task, and returns the details of the sensitive data discovered by the scan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Call this operation to query the execution status and results of a sensitive information scan task created by calling <c>CreateSensitiveScanTask</c>.</description></item>
        /// <item><description>Poll the task at an interval of 3 to 5 seconds until the task status changes to <c>completed</c> or <c>terminated</c>.</description></item>
        /// <item><description>The <c>ClientToken</c> parameter is used to ensure the idempotence of the request. It is generated by the client and must be unique across different requests. It supports ASCII characters and can be up to 64 characters in length.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSensitiveScanResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSensitiveScanResultResponse
        /// </returns>
        public async Task<GetSensitiveScanResultResponse> GetSensitiveScanResultAsync(GetSensitiveScanResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSensitiveScanResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a video generation node.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>You can call this operation to query the execution status and result of an asynchronous video generation task created by calling <c>CreateVideoTask</c>.</description></item>
        /// <item><description>Poll the task status at an interval of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTaskResultResponse
        /// </returns>
        public GetVideoTaskResultResponse GetVideoTaskResultWithOptions(GetVideoTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetVideoTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a video generation node.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>You can call this operation to query the execution status and result of an asynchronous video generation task created by calling <c>CreateVideoTask</c>.</description></item>
        /// <item><description>Poll the task status at an interval of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTaskResultResponse
        /// </returns>
        public async Task<GetVideoTaskResultResponse> GetVideoTaskResultWithOptionsAsync(GetVideoTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "GetVideoTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a video generation node.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>You can call this operation to query the execution status and result of an asynchronous video generation task created by calling <c>CreateVideoTask</c>.</description></item>
        /// <item><description>Poll the task status at an interval of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTaskResultResponse
        /// </returns>
        public GetVideoTaskResultResponse GetVideoTaskResult(GetVideoTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a video generation node.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>You can call this operation to query the execution status and result of an asynchronous video generation task created by calling <c>CreateVideoTask</c>.</description></item>
        /// <item><description>Poll the task status at an interval of 2 to 5 seconds until the task status changes to <c>succeeded</c> or <c>failed</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTaskResultResponse
        /// </returns>
        public async Task<GetVideoTaskResultResponse> GetVideoTaskResultAsync(GetVideoTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and download URL of an invisible watermark embedding task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the execution status and results of an invisible watermark embedding task created by calling <c>CreateWatermarkEmbedTask</c>.</description></item>
        /// <item><description>The task is processed asynchronously by the server. You can call this operation to obtain the latest status in real time.</description></item>
        /// <item><description><b>Polling recommendation</b>: Make sure that the polling interval is not less than 5 seconds. For video tasks, the expected completion time is approximately the duration of the media (about 1x speed). For image tasks, the expected completion time is within 5 minutes.</description></item>
        /// <item><description><b>Timeout mechanism</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. Tasks that are not completed within the timeout window are marked as failed, and corresponding error messages are returned.</description></item>
        /// <item><description>When the task status is <c>succeeded</c> or <c>failed</c>, the task reaches the desired state, and the result does not change afterwards.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkEmbedTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkEmbedTaskResultResponse
        /// </returns>
        public GetWatermarkEmbedTaskResultResponse GetWatermarkEmbedTaskResultWithOptions(GetWatermarkEmbedTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkEmbedTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkEmbedTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and download URL of an invisible watermark embedding task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the execution status and results of an invisible watermark embedding task created by calling <c>CreateWatermarkEmbedTask</c>.</description></item>
        /// <item><description>The task is processed asynchronously by the server. You can call this operation to obtain the latest status in real time.</description></item>
        /// <item><description><b>Polling recommendation</b>: Make sure that the polling interval is not less than 5 seconds. For video tasks, the expected completion time is approximately the duration of the media (about 1x speed). For image tasks, the expected completion time is within 5 minutes.</description></item>
        /// <item><description><b>Timeout mechanism</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. Tasks that are not completed within the timeout window are marked as failed, and corresponding error messages are returned.</description></item>
        /// <item><description>When the task status is <c>succeeded</c> or <c>failed</c>, the task reaches the desired state, and the result does not change afterwards.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkEmbedTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkEmbedTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkEmbedTaskResultResponse> GetWatermarkEmbedTaskResultWithOptionsAsync(GetWatermarkEmbedTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkEmbedTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkEmbedTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and download URL of an invisible watermark embedding task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the execution status and results of an invisible watermark embedding task created by calling <c>CreateWatermarkEmbedTask</c>.</description></item>
        /// <item><description>The task is processed asynchronously by the server. You can call this operation to obtain the latest status in real time.</description></item>
        /// <item><description><b>Polling recommendation</b>: Make sure that the polling interval is not less than 5 seconds. For video tasks, the expected completion time is approximately the duration of the media (about 1x speed). For image tasks, the expected completion time is within 5 minutes.</description></item>
        /// <item><description><b>Timeout mechanism</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. Tasks that are not completed within the timeout window are marked as failed, and corresponding error messages are returned.</description></item>
        /// <item><description>When the task status is <c>succeeded</c> or <c>failed</c>, the task reaches the desired state, and the result does not change afterwards.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkEmbedTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkEmbedTaskResultResponse
        /// </returns>
        public GetWatermarkEmbedTaskResultResponse GetWatermarkEmbedTaskResult(GetWatermarkEmbedTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetWatermarkEmbedTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and download URL of an invisible watermark embedding task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the execution status and results of an invisible watermark embedding task created by calling <c>CreateWatermarkEmbedTask</c>.</description></item>
        /// <item><description>The task is processed asynchronously by the server. You can call this operation to obtain the latest status in real time.</description></item>
        /// <item><description><b>Polling recommendation</b>: Make sure that the polling interval is not less than 5 seconds. For video tasks, the expected completion time is approximately the duration of the media (about 1x speed). For image tasks, the expected completion time is within 5 minutes.</description></item>
        /// <item><description><b>Timeout mechanism</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. Tasks that are not completed within the timeout window are marked as failed, and corresponding error messages are returned.</description></item>
        /// <item><description>When the task status is <c>succeeded</c> or <c>failed</c>, the task reaches the desired state, and the result does not change afterwards.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkEmbedTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkEmbedTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkEmbedTaskResultResponse> GetWatermarkEmbedTaskResultAsync(GetWatermarkEmbedTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetWatermarkEmbedTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and extraction results of an invisible watermark extraction task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request notes</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. The task completion time is approximately equal to the media duration (about 1x speed).</description></item>
        /// <item><description><b>Timeout handling</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. If the task is not completed within this period, the task status changes to failed.</description></item>
        /// <item><description><b>Final state confirmation</b>: succeeded and failed are final states. The results do not change after a task reaches a final state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkExtractTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkExtractTaskResultResponse
        /// </returns>
        public GetWatermarkExtractTaskResultResponse GetWatermarkExtractTaskResultWithOptions(GetWatermarkExtractTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkExtractTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkExtractTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and extraction results of an invisible watermark extraction task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request notes</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. The task completion time is approximately equal to the media duration (about 1x speed).</description></item>
        /// <item><description><b>Timeout handling</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. If the task is not completed within this period, the task status changes to failed.</description></item>
        /// <item><description><b>Final state confirmation</b>: succeeded and failed are final states. The results do not change after a task reaches a final state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkExtractTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkExtractTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkExtractTaskResultResponse> GetWatermarkExtractTaskResultWithOptionsAsync(GetWatermarkExtractTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkExtractTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkExtractTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and extraction results of an invisible watermark extraction task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request notes</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. The task completion time is approximately equal to the media duration (about 1x speed).</description></item>
        /// <item><description><b>Timeout handling</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. If the task is not completed within this period, the task status changes to failed.</description></item>
        /// <item><description><b>Final state confirmation</b>: succeeded and failed are final states. The results do not change after a task reaches a final state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkExtractTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkExtractTaskResultResponse
        /// </returns>
        public GetWatermarkExtractTaskResultResponse GetWatermarkExtractTaskResult(GetWatermarkExtractTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetWatermarkExtractTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status and extraction results of an invisible watermark extraction task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request notes</h2>
        /// <list type="bullet">
        /// <item><description><b>Polling recommendation</b>: Set the polling interval to at least 5 seconds. The task completion time is approximately equal to the media duration (about 1x speed).</description></item>
        /// <item><description><b>Timeout handling</b>: The total timeout window is 10 minutes for video tasks and 5 minutes for image tasks. If the task is not completed within this period, the task status changes to failed.</description></item>
        /// <item><description><b>Final state confirmation</b>: succeeded and failed are final states. The results do not change after a task reaches a final state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkExtractTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkExtractTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkExtractTaskResultResponse> GetWatermarkExtractTaskResultAsync(GetWatermarkExtractTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetWatermarkExtractTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a merged node for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a merged task submitted by CreateWatermarkSignTask, and returns the current processing stage (watermark embedding or C2PA signing) and the URL of the final output.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkSignTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkSignTaskResultResponse
        /// </returns>
        public GetWatermarkSignTaskResultResponse GetWatermarkSignTaskResultWithOptions(GetWatermarkSignTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkSignTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkSignTaskResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a merged node for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a merged task submitted by CreateWatermarkSignTask, and returns the current processing stage (watermark embedding or C2PA signing) and the URL of the final output.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkSignTaskResultRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkSignTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkSignTaskResultResponse> GetWatermarkSignTaskResultWithOptionsAsync(GetWatermarkSignTaskResultRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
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
                Action = "GetWatermarkSignTaskResult",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWatermarkSignTaskResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a merged node for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a merged task submitted by CreateWatermarkSignTask, and returns the current processing stage (watermark embedding or C2PA signing) and the URL of the final output.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkSignTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkSignTaskResultResponse
        /// </returns>
        public GetWatermarkSignTaskResultResponse GetWatermarkSignTaskResult(GetWatermarkSignTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetWatermarkSignTaskResultWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the task result of a merged node for invisible watermark embedding and C2PA signing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a merged task submitted by CreateWatermarkSignTask, and returns the current processing stage (watermark embedding or C2PA signing) and the URL of the final output.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWatermarkSignTaskResultRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWatermarkSignTaskResultResponse
        /// </returns>
        public async Task<GetWatermarkSignTaskResultResponse> GetWatermarkSignTaskResultAsync(GetWatermarkSignTaskResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetWatermarkSignTaskResultWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation pauses the parent batch trusted signing task for a bucket that is owned and controlled by the current authenticated account.</description></item>
        /// <item><description>The paused state is persisted to the database and remains valid after a service restart.</description></item>
        /// <item><description>If no files have been submitted to the trusted signing service, the task directly enters the <c>PAUSED</c> state. If files have been submitted, the task first enters the <c>PAUSING</c> state, stops scanning and submitting new files, and continues to query the actual results of these files. After all queries converge, the task enters the <c>PAUSED</c> state.</description></item>
        /// <item><description>Pausing the task does not interrupt ongoing individual OSS or trusted signing service invocations, nor does it revoke completed signatures or metering.</description></item>
        /// <item><description>If you invoke this operation repeatedly for a task that is already in the <c>PAUSING</c> or <c>PAUSED</c> state, the operation is idempotent and succeeds.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be paused.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PauseC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PauseC2paBucketSignTaskResponse
        /// </returns>
        public PauseC2paBucketSignTaskResponse PauseC2paBucketSignTaskWithOptions(PauseC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "PauseC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PauseC2paBucketSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation pauses the parent batch trusted signing task for a bucket that is owned and controlled by the current authenticated account.</description></item>
        /// <item><description>The paused state is persisted to the database and remains valid after a service restart.</description></item>
        /// <item><description>If no files have been submitted to the trusted signing service, the task directly enters the <c>PAUSED</c> state. If files have been submitted, the task first enters the <c>PAUSING</c> state, stops scanning and submitting new files, and continues to query the actual results of these files. After all queries converge, the task enters the <c>PAUSED</c> state.</description></item>
        /// <item><description>Pausing the task does not interrupt ongoing individual OSS or trusted signing service invocations, nor does it revoke completed signatures or metering.</description></item>
        /// <item><description>If you invoke this operation repeatedly for a task that is already in the <c>PAUSING</c> or <c>PAUSED</c> state, the operation is idempotent and succeeds.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be paused.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PauseC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PauseC2paBucketSignTaskResponse
        /// </returns>
        public async Task<PauseC2paBucketSignTaskResponse> PauseC2paBucketSignTaskWithOptionsAsync(PauseC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "PauseC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PauseC2paBucketSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation pauses the parent batch trusted signing task for a bucket that is owned and controlled by the current authenticated account.</description></item>
        /// <item><description>The paused state is persisted to the database and remains valid after a service restart.</description></item>
        /// <item><description>If no files have been submitted to the trusted signing service, the task directly enters the <c>PAUSED</c> state. If files have been submitted, the task first enters the <c>PAUSING</c> state, stops scanning and submitting new files, and continues to query the actual results of these files. After all queries converge, the task enters the <c>PAUSED</c> state.</description></item>
        /// <item><description>Pausing the task does not interrupt ongoing individual OSS or trusted signing service invocations, nor does it revoke completed signatures or metering.</description></item>
        /// <item><description>If you invoke this operation repeatedly for a task that is already in the <c>PAUSING</c> or <c>PAUSED</c> state, the operation is idempotent and succeeds.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be paused.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PauseC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// PauseC2paBucketSignTaskResponse
        /// </returns>
        public PauseC2paBucketSignTaskResponse PauseC2paBucketSignTask(PauseC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return PauseC2paBucketSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses the batch C2PA trusted signing task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation pauses the parent batch trusted signing task for a bucket that is owned and controlled by the current authenticated account.</description></item>
        /// <item><description>The paused state is persisted to the database and remains valid after a service restart.</description></item>
        /// <item><description>If no files have been submitted to the trusted signing service, the task directly enters the <c>PAUSED</c> state. If files have been submitted, the task first enters the <c>PAUSING</c> state, stops scanning and submitting new files, and continues to query the actual results of these files. After all queries converge, the task enters the <c>PAUSED</c> state.</description></item>
        /// <item><description>Pausing the task does not interrupt ongoing individual OSS or trusted signing service invocations, nor does it revoke completed signatures or metering.</description></item>
        /// <item><description>If you invoke this operation repeatedly for a task that is already in the <c>PAUSING</c> or <c>PAUSED</c> state, the operation is idempotent and succeeds.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be paused.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PauseC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// PauseC2paBucketSignTaskResponse
        /// </returns>
        public async Task<PauseC2paBucketSignTaskResponse> PauseC2paBucketSignTaskAsync(PauseC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await PauseC2paBucketSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a paused or pausing batch C2PA trusted signing task for an OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation resumes a batch trusted signing parent task for a bucket owned by the current authenticated account.</description></item>
        /// <item><description>After resumption, the task continues from the saved scan cursor and file-by-file stage. It does not rebuild the object inventory or resubmit persisted trusted signing service tasks.</description></item>
        /// <item><description>This operation supports resumption from the <c>PAUSED</c> or <c>PAUSING</c> state. Repeated calls for tasks already in the <c>PROCESSING</c> state are idempotent and succeed.</description></item>
        /// <item><description>If the task was previously auto-paused due to shared dependency failures such as user OSS, internal OSS, or the trusted signing service, the pause errors recorded on the parent task are cleared upon resumption. If the dependencies remain unresolved, the task may re-enter the <c>PAUSING</c> or <c>PAUSED</c> state and record a new cause.</description></item>
        /// <item><description>Before resuming a task paused due to permission issues, restore the OSS permissions of <c>AliyunServiceRoleForAIDeepSign</c> for the source and output prefixes. Otherwise, the task will be auto-paused again.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be resumed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ResumeC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResumeC2paBucketSignTaskResponse
        /// </returns>
        public ResumeC2paBucketSignTaskResponse ResumeC2paBucketSignTaskWithOptions(ResumeC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "ResumeC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResumeC2paBucketSignTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a paused or pausing batch C2PA trusted signing task for an OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation resumes a batch trusted signing parent task for a bucket owned by the current authenticated account.</description></item>
        /// <item><description>After resumption, the task continues from the saved scan cursor and file-by-file stage. It does not rebuild the object inventory or resubmit persisted trusted signing service tasks.</description></item>
        /// <item><description>This operation supports resumption from the <c>PAUSED</c> or <c>PAUSING</c> state. Repeated calls for tasks already in the <c>PROCESSING</c> state are idempotent and succeed.</description></item>
        /// <item><description>If the task was previously auto-paused due to shared dependency failures such as user OSS, internal OSS, or the trusted signing service, the pause errors recorded on the parent task are cleared upon resumption. If the dependencies remain unresolved, the task may re-enter the <c>PAUSING</c> or <c>PAUSED</c> state and record a new cause.</description></item>
        /// <item><description>Before resuming a task paused due to permission issues, restore the OSS permissions of <c>AliyunServiceRoleForAIDeepSign</c> for the source and output prefixes. Otherwise, the task will be auto-paused again.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be resumed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ResumeC2paBucketSignTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResumeC2paBucketSignTaskResponse
        /// </returns>
        public async Task<ResumeC2paBucketSignTaskResponse> ResumeC2paBucketSignTaskWithOptionsAsync(ResumeC2paBucketSignTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "ResumeC2paBucketSignTask",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResumeC2paBucketSignTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a paused or pausing batch C2PA trusted signing task for an OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation resumes a batch trusted signing parent task for a bucket owned by the current authenticated account.</description></item>
        /// <item><description>After resumption, the task continues from the saved scan cursor and file-by-file stage. It does not rebuild the object inventory or resubmit persisted trusted signing service tasks.</description></item>
        /// <item><description>This operation supports resumption from the <c>PAUSED</c> or <c>PAUSING</c> state. Repeated calls for tasks already in the <c>PROCESSING</c> state are idempotent and succeed.</description></item>
        /// <item><description>If the task was previously auto-paused due to shared dependency failures such as user OSS, internal OSS, or the trusted signing service, the pause errors recorded on the parent task are cleared upon resumption. If the dependencies remain unresolved, the task may re-enter the <c>PAUSING</c> or <c>PAUSED</c> state and record a new cause.</description></item>
        /// <item><description>Before resuming a task paused due to permission issues, restore the OSS permissions of <c>AliyunServiceRoleForAIDeepSign</c> for the source and output prefixes. Otherwise, the task will be auto-paused again.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be resumed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ResumeC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// ResumeC2paBucketSignTaskResponse
        /// </returns>
        public ResumeC2paBucketSignTaskResponse ResumeC2paBucketSignTask(ResumeC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ResumeC2paBucketSignTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resumes a paused or pausing batch C2PA trusted signing task for an OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation resumes a batch trusted signing parent task for a bucket owned by the current authenticated account.</description></item>
        /// <item><description>After resumption, the task continues from the saved scan cursor and file-by-file stage. It does not rebuild the object inventory or resubmit persisted trusted signing service tasks.</description></item>
        /// <item><description>This operation supports resumption from the <c>PAUSED</c> or <c>PAUSING</c> state. Repeated calls for tasks already in the <c>PROCESSING</c> state are idempotent and succeed.</description></item>
        /// <item><description>If the task was previously auto-paused due to shared dependency failures such as user OSS, internal OSS, or the trusted signing service, the pause errors recorded on the parent task are cleared upon resumption. If the dependencies remain unresolved, the task may re-enter the <c>PAUSING</c> or <c>PAUSED</c> state and record a new cause.</description></item>
        /// <item><description>Before resuming a task paused due to permission issues, restore the OSS permissions of <c>AliyunServiceRoleForAIDeepSign</c> for the source and output prefixes. Otherwise, the task will be auto-paused again.</description></item>
        /// <item><description>Tasks in the <c>SUCCEEDED</c>, <c>FAILED</c>, <c>CANCELING</c>, or <c>CANCELED</c> state cannot be resumed.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ResumeC2paBucketSignTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// ResumeC2paBucketSignTaskResponse
        /// </returns>
        public async Task<ResumeC2paBucketSignTaskResponse> ResumeC2paBucketSignTaskAsync(ResumeC2paBucketSignTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ResumeC2paBucketSignTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Signs an image with a basic C2PA signature by using a platform-owned certificate, supports content integrity verification, and returns the download URL of the signed image.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Signs with a platform-owned certificate and supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.
        /// This operation provides basic signing. For trusted signing, call <c>CreateC2paSignTask</c> to create a task and call <c>GetC2paSignResult</c> to query the result.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External image URLs are not currently supported. Only image URLs that are publicly accessible within the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>Supported image formats: JPEG and PNG. Unsupported formats return the C2PA_FORMAT_UNSUPPORTED fault.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SignUserImageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SignUserImageResponse
        /// </returns>
        public SignUserImageResponse SignUserImageWithOptions(SignUserImageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SignUserImage",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SignUserImageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Signs an image with a basic C2PA signature by using a platform-owned certificate, supports content integrity verification, and returns the download URL of the signed image.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Signs with a platform-owned certificate and supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.
        /// This operation provides basic signing. For trusted signing, call <c>CreateC2paSignTask</c> to create a task and call <c>GetC2paSignResult</c> to query the result.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External image URLs are not currently supported. Only image URLs that are publicly accessible within the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>Supported image formats: JPEG and PNG. Unsupported formats return the C2PA_FORMAT_UNSUPPORTED fault.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SignUserImageRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SignUserImageResponse
        /// </returns>
        public async Task<SignUserImageResponse> SignUserImageWithOptionsAsync(SignUserImageRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SignUserImage",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SignUserImageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Signs an image with a basic C2PA signature by using a platform-owned certificate, supports content integrity verification, and returns the download URL of the signed image.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Signs with a platform-owned certificate and supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.
        /// This operation provides basic signing. For trusted signing, call <c>CreateC2paSignTask</c> to create a task and call <c>GetC2paSignResult</c> to query the result.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External image URLs are not currently supported. Only image URLs that are publicly accessible within the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>Supported image formats: JPEG and PNG. Unsupported formats return the C2PA_FORMAT_UNSUPPORTED fault.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SignUserImageRequest
        /// </param>
        /// 
        /// <returns>
        /// SignUserImageResponse
        /// </returns>
        public SignUserImageResponse SignUserImage(SignUserImageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SignUserImageWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Signs an image with a basic C2PA signature by using a platform-owned certificate, supports content integrity verification, and returns the download URL of the signed image.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Signs with a platform-owned certificate and supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.
        /// This operation provides basic signing. For trusted signing, call <c>CreateC2paSignTask</c> to create a task and call <c>GetC2paSignResult</c> to query the result.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description><c>ImageUrl</c> is required and must be a publicly accessible HTTP/HTTPS URL.</description></item>
        /// <item><description>External image URLs are not currently supported. Only image URLs that are publicly accessible within the Chinese mainland are supported. Upload the image to an Alibaba Cloud OSS bucket in a region within the Chinese mainland first, and then use the pre-signed URL of the image as the input parameter of this operation. References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How to obtain the URL of a single file or the URLs of multiple files</a>.</description></item>
        /// <item><description>Supported image formats: JPEG and PNG. Unsupported formats return the C2PA_FORMAT_UNSUPPORTED fault.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SignUserImageRequest
        /// </param>
        /// 
        /// <returns>
        /// SignUserImageResponse
        /// </returns>
        public async Task<SignUserImageResponse> SignUserImageAsync(SignUserImageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SignUserImageWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the C2PA signature in an image and returns the content integrity verification status and issuer certificate trust information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Uses the platform\&quot;s own certificate for signing. Supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.</description></item>
        /// </list>
        /// <h2>Verification result description</h2>
        /// <list type="bullet">
        /// <item><description>Content integrity verification checks whether the image and its signature-protected provenance information remain consistent with the state at the time of signing. It does not indicate that the visual content itself is authentic.</description></item>
        /// <item><description><c>VerificationState=Valid</c> indicates that the signature and data hash are valid and content integrity verification has passed. This alone cannot be used to determine that the signature is a trusted signature.</description></item>
        /// <item><description><c>VerificationState=Trusted</c> and <c>IssuerTrusted</c> present the certificate trust verification results. Whether a signature qualifies as a trusted signature as defined in this topic depends on whether the signing certificate chain can be verified through the C2PA official trust list, not solely on the certificate issuer name.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation verifies the C2PA (Coalition for Content Provenance and Authenticity) digital signature embedded in a specified image.</description></item>
        /// <item><description><c>ImageUrl</c> <b>does not currently support images from external networks. Only image URLs accessible over the China public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a China region first, and then use the presigned URL of the image as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// VerifyImageSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VerifyImageSignatureResponse
        /// </returns>
        public VerifyImageSignatureResponse VerifyImageSignatureWithOptions(VerifyImageSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VerifyImageSignature",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VerifyImageSignatureResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the C2PA signature in an image and returns the content integrity verification status and issuer certificate trust information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Uses the platform\&quot;s own certificate for signing. Supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.</description></item>
        /// </list>
        /// <h2>Verification result description</h2>
        /// <list type="bullet">
        /// <item><description>Content integrity verification checks whether the image and its signature-protected provenance information remain consistent with the state at the time of signing. It does not indicate that the visual content itself is authentic.</description></item>
        /// <item><description><c>VerificationState=Valid</c> indicates that the signature and data hash are valid and content integrity verification has passed. This alone cannot be used to determine that the signature is a trusted signature.</description></item>
        /// <item><description><c>VerificationState=Trusted</c> and <c>IssuerTrusted</c> present the certificate trust verification results. Whether a signature qualifies as a trusted signature as defined in this topic depends on whether the signing certificate chain can be verified through the C2PA official trust list, not solely on the certificate issuer name.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation verifies the C2PA (Coalition for Content Provenance and Authenticity) digital signature embedded in a specified image.</description></item>
        /// <item><description><c>ImageUrl</c> <b>does not currently support images from external networks. Only image URLs accessible over the China public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a China region first, and then use the presigned URL of the image as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// VerifyImageSignatureRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VerifyImageSignatureResponse
        /// </returns>
        public async Task<VerifyImageSignatureResponse> VerifyImageSignatureWithOptionsAsync(VerifyImageSignatureRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImageUrl))
            {
                query["ImageUrl"] = request.ImageUrl;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VerifyImageSignature",
                Version = "2026-05-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VerifyImageSignatureResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the C2PA signature in an image and returns the content integrity verification status and issuer certificate trust information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Uses the platform\&quot;s own certificate for signing. Supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.</description></item>
        /// </list>
        /// <h2>Verification result description</h2>
        /// <list type="bullet">
        /// <item><description>Content integrity verification checks whether the image and its signature-protected provenance information remain consistent with the state at the time of signing. It does not indicate that the visual content itself is authentic.</description></item>
        /// <item><description><c>VerificationState=Valid</c> indicates that the signature and data hash are valid and content integrity verification has passed. This alone cannot be used to determine that the signature is a trusted signature.</description></item>
        /// <item><description><c>VerificationState=Trusted</c> and <c>IssuerTrusted</c> present the certificate trust verification results. Whether a signature qualifies as a trusted signature as defined in this topic depends on whether the signing certificate chain can be verified through the C2PA official trust list, not solely on the certificate issuer name.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation verifies the C2PA (Coalition for Content Provenance and Authenticity) digital signature embedded in a specified image.</description></item>
        /// <item><description><c>ImageUrl</c> <b>does not currently support images from external networks. Only image URLs accessible over the China public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a China region first, and then use the presigned URL of the image as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// VerifyImageSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// VerifyImageSignatureResponse
        /// </returns>
        public VerifyImageSignatureResponse VerifyImageSignature(VerifyImageSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return VerifyImageSignatureWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Verifies the C2PA signature in an image and returns the content integrity verification status and issuer certificate trust information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Signature types</h2>
        /// <list type="bullet">
        /// <item><description><b>Basic signature</b>: Uses the platform\&quot;s own certificate for signing. Supports content integrity verification.</description></item>
        /// <item><description><b>Trusted signature</b>: In addition to integrity verification, the signing certificate chain can be verified through the C2PA official trust list.</description></item>
        /// </list>
        /// <h2>Verification result description</h2>
        /// <list type="bullet">
        /// <item><description>Content integrity verification checks whether the image and its signature-protected provenance information remain consistent with the state at the time of signing. It does not indicate that the visual content itself is authentic.</description></item>
        /// <item><description><c>VerificationState=Valid</c> indicates that the signature and data hash are valid and content integrity verification has passed. This alone cannot be used to determine that the signature is a trusted signature.</description></item>
        /// <item><description><c>VerificationState=Trusted</c> and <c>IssuerTrusted</c> present the certificate trust verification results. Whether a signature qualifies as a trusted signature as defined in this topic depends on whether the signing certificate chain can be verified through the C2PA official trust list, not solely on the certificate issuer name.</description></item>
        /// </list>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation verifies the C2PA (Coalition for Content Provenance and Authenticity) digital signature embedded in a specified image.</description></item>
        /// <item><description><c>ImageUrl</c> <b>does not currently support images from external networks. Only image URLs accessible over the China public network are supported. Upload the image to an Alibaba Cloud OSS bucket in a China region first, and then use the presigned URL of the image as the input parameter for this operation.</b> References: <a href="https://www.alibabacloud.com/help/en/oss/user-guide/how-to-obtain-the-url-of-a-single-object-or-the-urls-of-multiple-objects">How do I obtain the URL of one or more objects?</a></description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// VerifyImageSignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// VerifyImageSignatureResponse
        /// </returns>
        public async Task<VerifyImageSignatureResponse> VerifyImageSignatureAsync(VerifyImageSignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await VerifyImageSignatureWithOptionsAsync(request, runtime);
        }

    }
}
