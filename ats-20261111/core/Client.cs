// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.ATS20261111.Models;

namespace AlibabaCloud.SDK.ATS20261111
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "ATS";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "";
            CheckConfig(config);
            this._endpoint = GetEndpoint("ats", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。返回本次观察到的 Data.Status。重复取消可沿用原标识。cancel_requested 表示已经受理，可用 GetSession(W,S,RunId) 读取 RequestedRun.Status 或接回流观察终态。例：取消当前 ActiveRunId 后查询其最终状态。后台测试另用测试任务操作。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelSessionRunRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelSessionRunResponse
        /// </returns>
        public CancelSessionRunResponse CancelSessionRunWithOptions(CancelSessionRunRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelSessionRun",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelSessionRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。返回本次观察到的 Data.Status。重复取消可沿用原标识。cancel_requested 表示已经受理，可用 GetSession(W,S,RunId) 读取 RequestedRun.Status 或接回流观察终态。例：取消当前 ActiveRunId 后查询其最终状态。后台测试另用测试任务操作。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelSessionRunRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelSessionRunResponse
        /// </returns>
        public async Task<CancelSessionRunResponse> CancelSessionRunWithOptionsAsync(CancelSessionRunRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelSessionRun",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelSessionRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。返回本次观察到的 Data.Status。重复取消可沿用原标识。cancel_requested 表示已经受理，可用 GetSession(W,S,RunId) 读取 RequestedRun.Status 或接回流观察终态。例：取消当前 ActiveRunId 后查询其最终状态。后台测试另用测试任务操作。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelSessionRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelSessionRunResponse
        /// </returns>
        public CancelSessionRunResponse CancelSessionRun(CancelSessionRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelSessionRunWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按 WorkspaceId、SessionId、RunId 取消指定轮。返回本次观察到的 Data.Status。重复取消可沿用原标识。cancel_requested 表示已经受理，可用 GetSession(W,S,RunId) 读取 RequestedRun.Status 或接回流观察终态。例：取消当前 ActiveRunId 后查询其最终状态。后台测试另用测试任务操作。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelSessionRunRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelSessionRunResponse
        /// </returns>
        public async Task<CancelSessionRunResponse> CancelSessionRunAsync(CancelSessionRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelSessionRunWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认已上传的文件并查询处理状态。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>确认已上传的文件并查询处理状态。使用 CreateUpload 返回的 UploadId 标识本次上传。上传记录不存在时返回 ResourceNotFound（HTTP 404）。上传凭证过期时返回 ResourceNotFound（HTTP 410），请重新申请上传凭证。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CompleteUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CompleteUploadResponse
        /// </returns>
        public CompleteUploadResponse CompleteUploadWithOptions(CompleteUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadId))
            {
                query["UploadId"] = request.UploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CompleteUpload",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CompleteUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认已上传的文件并查询处理状态。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>确认已上传的文件并查询处理状态。使用 CreateUpload 返回的 UploadId 标识本次上传。上传记录不存在时返回 ResourceNotFound（HTTP 404）。上传凭证过期时返回 ResourceNotFound（HTTP 410），请重新申请上传凭证。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CompleteUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CompleteUploadResponse
        /// </returns>
        public async Task<CompleteUploadResponse> CompleteUploadWithOptionsAsync(CompleteUploadRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadId))
            {
                query["UploadId"] = request.UploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CompleteUpload",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CompleteUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认已上传的文件并查询处理状态。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>确认已上传的文件并查询处理状态。使用 CreateUpload 返回的 UploadId 标识本次上传。上传记录不存在时返回 ResourceNotFound（HTTP 404）。上传凭证过期时返回 ResourceNotFound（HTTP 410），请重新申请上传凭证。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CompleteUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CompleteUploadResponse
        /// </returns>
        public CompleteUploadResponse CompleteUpload(CompleteUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CompleteUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>确认已上传的文件并查询处理状态。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>确认已上传的文件并查询处理状态。使用 CreateUpload 返回的 UploadId 标识本次上传。上传记录不存在时返回 ResourceNotFound（HTTP 404）。上传凭证过期时返回 ResourceNotFound（HTTP 410），请重新申请上传凭证。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CompleteUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CompleteUploadResponse
        /// </returns>
        public async Task<CompleteUploadResponse> CompleteUploadAsync(CompleteUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CompleteUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateKnowledgeFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateKnowledgeFileResponse
        /// </returns>
        public CreateKnowledgeFileResponse CreateKnowledgeFileWithOptions(CreateKnowledgeFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBaseId))
            {
                query["KnowledgeBaseId"] = request.KnowledgeBaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelativePath))
            {
                query["RelativePath"] = request.RelativePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadId))
            {
                query["UploadId"] = request.UploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateKnowledgeFile",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateKnowledgeFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateKnowledgeFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateKnowledgeFileResponse
        /// </returns>
        public async Task<CreateKnowledgeFileResponse> CreateKnowledgeFileWithOptionsAsync(CreateKnowledgeFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBaseId))
            {
                query["KnowledgeBaseId"] = request.KnowledgeBaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelativePath))
            {
                query["RelativePath"] = request.RelativePath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UploadId))
            {
                query["UploadId"] = request.UploadId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateKnowledgeFile",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateKnowledgeFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateKnowledgeFileRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateKnowledgeFileResponse
        /// </returns>
        public CreateKnowledgeFileResponse CreateKnowledgeFile(CreateKnowledgeFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateKnowledgeFileWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateKnowledgeFileRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateKnowledgeFileResponse
        /// </returns>
        public async Task<CreateKnowledgeFileResponse> CreateKnowledgeFileAsync(CreateKnowledgeFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateKnowledgeFileWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建空会话并返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建空会话并返回 Data.SessionId。每次新建生成一个 ClientToken，响应丢失时沿用该 token 和原始标题重试。IdempotencyConflict 表示同一 token 的输入已改变，请核对原请求。示例：以 WorkspaceId 和 ClientToken=&quot;create-login-001&quot; 创建，再调用 StartSessionRun。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public CreateSessionResponse CreateSessionWithOptions(CreateSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelTier))
            {
                query["ModelTier"] = request.ModelTier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThinkingOption))
            {
                query["ThinkingOption"] = request.ThinkingOption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建空会话并返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建空会话并返回 Data.SessionId。每次新建生成一个 ClientToken，响应丢失时沿用该 token 和原始标题重试。IdempotencyConflict 表示同一 token 的输入已改变，请核对原请求。示例：以 WorkspaceId 和 ClientToken=&quot;create-login-001&quot; 创建，再调用 StartSessionRun。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public async Task<CreateSessionResponse> CreateSessionWithOptionsAsync(CreateSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelTier))
            {
                query["ModelTier"] = request.ModelTier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThinkingOption))
            {
                query["ThinkingOption"] = request.ThinkingOption;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建空会话并返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建空会话并返回 Data.SessionId。每次新建生成一个 ClientToken，响应丢失时沿用该 token 和原始标题重试。IdempotencyConflict 表示同一 token 的输入已改变，请核对原请求。示例：以 WorkspaceId 和 ClientToken=&quot;create-login-001&quot; 创建，再调用 StartSessionRun。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public CreateSessionResponse CreateSession(CreateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建空会话并返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建空会话并返回 Data.SessionId。每次新建生成一个 ClientToken，响应丢失时沿用该 token 和原始标题重试。IdempotencyConflict 表示同一 token 的输入已改变，请核对原请求。示例：以 WorkspaceId 和 ClientToken=&quot;create-login-001&quot; 创建，再调用 StartSessionRun。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionResponse
        /// </returns>
        public async Task<CreateSessionResponse> CreateSessionAsync(CreateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件上传授权。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>申请文件上传授权。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadResponse
        /// </returns>
        public CreateUploadResponse CreateUploadWithOptions(CreateUploadRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateUploadShrinkRequest request = new CreateUploadShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TargetRef))
            {
                request.TargetRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TargetRef, "TargetRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Purpose))
            {
                query["Purpose"] = request.Purpose;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sha256))
            {
                query["Sha256"] = request.Sha256;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SizeBytes))
            {
                query["SizeBytes"] = request.SizeBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetRefShrink))
            {
                query["TargetRef"] = request.TargetRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUpload",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUploadResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件上传授权。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>申请文件上传授权。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateUploadRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadResponse
        /// </returns>
        public async Task<CreateUploadResponse> CreateUploadWithOptionsAsync(CreateUploadRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateUploadShrinkRequest request = new CreateUploadShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TargetRef))
            {
                request.TargetRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TargetRef, "TargetRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["FileName"] = request.FileName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Purpose))
            {
                query["Purpose"] = request.Purpose;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sha256))
            {
                query["Sha256"] = request.Sha256;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SizeBytes))
            {
                query["SizeBytes"] = request.SizeBytes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetRefShrink))
            {
                query["TargetRef"] = request.TargetRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUpload",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUploadResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件上传授权。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>申请文件上传授权。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadResponse
        /// </returns>
        public CreateUploadResponse CreateUpload(CreateUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateUploadWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>申请文件上传授权。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>申请文件上传授权。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadResponse
        /// </returns>
        public async Task<CreateUploadResponse> CreateUploadAsync(CreateUploadRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateUploadWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建归属已认证云主账号的 ATS 工作空间及默认知识库。同主体、地域和 ClientToken 重试返回相同结果；不同参数复用 token 返回冲突。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public CreateWorkspaceResponse CreateWorkspaceWithOptions(CreateWorkspaceRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateWorkspaceShrinkRequest request = new CreateWorkspaceShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CustomerVSwitchIds))
            {
                request.CustomerVSwitchIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CustomerVSwitchIds, "CustomerVSwitchIds", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ProbeTargets))
            {
                request.ProbeTargetsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ProbeTargets, "ProbeTargets", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SecurityGroupHintIds))
            {
                request.SecurityGroupHintIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SecurityGroupHintIds, "SecurityGroupHintIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVSwitchIdsShrink))
            {
                query["CustomerVSwitchIds"] = request.CustomerVSwitchIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVpcId))
            {
                query["CustomerVpcId"] = request.CustomerVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVpcRegion))
            {
                query["CustomerVpcRegion"] = request.CustomerVpcRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProbeTargetsShrink))
            {
                query["ProbeTargets"] = request.ProbeTargetsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupHintIdsShrink))
            {
                query["SecurityGroupHintIds"] = request.SecurityGroupHintIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestSubnetMode))
            {
                query["TestSubnetMode"] = request.TestSubnetMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWorkspaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建归属已认证云主账号的 ATS 工作空间及默认知识库。同主体、地域和 ClientToken 重试返回相同结果；不同参数复用 token 返回冲突。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public async Task<CreateWorkspaceResponse> CreateWorkspaceWithOptionsAsync(CreateWorkspaceRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateWorkspaceShrinkRequest request = new CreateWorkspaceShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CustomerVSwitchIds))
            {
                request.CustomerVSwitchIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CustomerVSwitchIds, "CustomerVSwitchIds", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ProbeTargets))
            {
                request.ProbeTargetsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ProbeTargets, "ProbeTargets", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SecurityGroupHintIds))
            {
                request.SecurityGroupHintIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SecurityGroupHintIds, "SecurityGroupHintIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVSwitchIdsShrink))
            {
                query["CustomerVSwitchIds"] = request.CustomerVSwitchIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVpcId))
            {
                query["CustomerVpcId"] = request.CustomerVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerVpcRegion))
            {
                query["CustomerVpcRegion"] = request.CustomerVpcRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProbeTargetsShrink))
            {
                query["ProbeTargets"] = request.ProbeTargetsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupHintIdsShrink))
            {
                query["SecurityGroupHintIds"] = request.SecurityGroupHintIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestSubnetMode))
            {
                query["TestSubnetMode"] = request.TestSubnetMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWorkspaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建归属已认证云主账号的 ATS 工作空间及默认知识库。同主体、地域和 ClientToken 重试返回相同结果；不同参数复用 token 返回冲突。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public CreateWorkspaceResponse CreateWorkspace(CreateWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateWorkspaceWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>创建工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>创建归属已认证云主账号的 ATS 工作空间及默认知识库。同主体、地域和 ClientToken 重试返回相同结果；不同参数复用 token 返回冲突。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public async Task<CreateWorkspaceResponse> CreateWorkspaceAsync(CreateWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateWorkspaceWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。同一授权范围内可原样重试。示例：归档后把 UpdateSession 返回的 LifecycleETag 原样作为 ExpectedLifecycleETag。SessionNotArchived（409）时先归档。SessionBusy（409）时等待运行、任务或清理完成。SessionActivityUnknown（409）时检查关联任务。RevisionConflict（412）时刷新状态和 ETag。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public DeleteSessionResponse DeleteSessionWithOptions(DeleteSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedLifecycleETag))
            {
                query["ExpectedLifecycleETag"] = request.ExpectedLifecycleETag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。同一授权范围内可原样重试。示例：归档后把 UpdateSession 返回的 LifecycleETag 原样作为 ExpectedLifecycleETag。SessionNotArchived（409）时先归档。SessionBusy（409）时等待运行、任务或清理完成。SessionActivityUnknown（409）时检查关联任务。RevisionConflict（412）时刷新状态和 ETag。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public async Task<DeleteSessionResponse> DeleteSessionWithOptionsAsync(DeleteSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedLifecycleETag))
            {
                query["ExpectedLifecycleETag"] = request.ExpectedLifecycleETag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。同一授权范围内可原样重试。示例：归档后把 UpdateSession 返回的 LifecycleETag 原样作为 ExpectedLifecycleETag。SessionNotArchived（409）时先归档。SessionBusy（409）时等待运行、任务或清理完成。SessionActivityUnknown（409）时检查关联任务。RevisionConflict（412）时刷新状态和 ETag。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public DeleteSessionResponse DeleteSession(DeleteSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除已归档且空闲的会话，返回 Data.SessionId。同一授权范围内可原样重试。示例：归档后把 UpdateSession 返回的 LifecycleETag 原样作为 ExpectedLifecycleETag。SessionNotArchived（409）时先归档。SessionBusy（409）时等待运行、任务或清理完成。SessionActivityUnknown（409）时检查关联任务。RevisionConflict（412）时刷新状态和 ETag。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionResponse
        /// </returns>
        public async Task<DeleteSessionResponse> DeleteSessionAsync(DeleteSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetKnowledgeFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetKnowledgeFileResponse
        /// </returns>
        public GetKnowledgeFileResponse GetKnowledgeFileWithOptions(GetKnowledgeFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileId))
            {
                query["FileId"] = request.FileId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetKnowledgeFile",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetKnowledgeFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetKnowledgeFileRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetKnowledgeFileResponse
        /// </returns>
        public async Task<GetKnowledgeFileResponse> GetKnowledgeFileWithOptionsAsync(GetKnowledgeFileRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileId))
            {
                query["FileId"] = request.FileId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetKnowledgeFile",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetKnowledgeFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetKnowledgeFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetKnowledgeFileResponse
        /// </returns>
        public GetKnowledgeFileResponse GetKnowledgeFile(GetKnowledgeFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetKnowledgeFileWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetKnowledgeFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetKnowledgeFileResponse
        /// </returns>
        public async Task<GetKnowledgeFileResponse> GetKnowledgeFileAsync(GetKnowledgeFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetKnowledgeFileWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询报告。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询报告。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public GetReportResponse GetReportWithOptions(GetReportRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetReportShrinkRequest request = new GetReportShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TaskRef))
            {
                request.TaskRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TaskRef, "TaskRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                query["ReportId"] = request.ReportId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Revision))
            {
                query["Revision"] = request.Revision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskRefShrink))
            {
                query["TaskRef"] = request.TaskRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReport",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询报告。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询报告。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public async Task<GetReportResponse> GetReportWithOptionsAsync(GetReportRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetReportShrinkRequest request = new GetReportShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TaskRef))
            {
                request.TaskRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TaskRef, "TaskRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                query["ReportId"] = request.ReportId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Revision))
            {
                query["Revision"] = request.Revision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskRefShrink))
            {
                query["TaskRef"] = request.TaskRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReport",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询报告。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询报告。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReportRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public GetReportResponse GetReport(GetReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetReportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询报告。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询报告。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetReportRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public async Task<GetReportResponse> GetReportAsync(GetReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetReportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取会话和最近消息。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取会话和最近消息。传 RunId 取得指定轮的状态及与快照一致的 RequestedRun.LastSequence。顶层 LastSequence 是会话水位。空会话返回 Messages=[]，无值的活动轮、最近轮、指定轮、待确认项及分页游标省略。示例：用 WorkspaceId、SessionId、RunId 和 MessageLimit=10 核对首包丢失的轮次。仅在确认本会话且原轮尚未找到时原样重提。PayloadTooLarge 时减小 MessageLimit，最小页仍超限时报告错误及 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public GetSessionResponse GetSessionWithOptions(GetSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageLimit))
            {
                query["MessageLimit"] = request.MessageLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取会话和最近消息。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取会话和最近消息。传 RunId 取得指定轮的状态及与快照一致的 RequestedRun.LastSequence。顶层 LastSequence 是会话水位。空会话返回 Messages=[]，无值的活动轮、最近轮、指定轮、待确认项及分页游标省略。示例：用 WorkspaceId、SessionId、RunId 和 MessageLimit=10 核对首包丢失的轮次。仅在确认本会话且原轮尚未找到时原样重提。PayloadTooLarge 时减小 MessageLimit，最小页仍超限时报告错误及 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public async Task<GetSessionResponse> GetSessionWithOptionsAsync(GetSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageLimit))
            {
                query["MessageLimit"] = request.MessageLimit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取会话和最近消息。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取会话和最近消息。传 RunId 取得指定轮的状态及与快照一致的 RequestedRun.LastSequence。顶层 LastSequence 是会话水位。空会话返回 Messages=[]，无值的活动轮、最近轮、指定轮、待确认项及分页游标省略。示例：用 WorkspaceId、SessionId、RunId 和 MessageLimit=10 核对首包丢失的轮次。仅在确认本会话且原轮尚未找到时原样重提。PayloadTooLarge 时减小 MessageLimit，最小页仍超限时报告错误及 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public GetSessionResponse GetSession(GetSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取会话和最近消息。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取会话和最近消息。传 RunId 取得指定轮的状态及与快照一致的 RequestedRun.LastSequence。顶层 LastSequence 是会话水位。空会话返回 Messages=[]，无值的活动轮、最近轮、指定轮、待确认项及分页游标省略。示例：用 WorkspaceId、SessionId、RunId 和 MessageLimit=10 核对首包丢失的轮次。仅在确认本会话且原轮尚未找到时原样重提。PayloadTooLarge 时减小 MessageLimit，最小页仍超限时报告错误及 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionResponse
        /// </returns>
        public async Task<GetSessionResponse> GetSessionAsync(GetSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSessionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>只读回放指定轮并接回活跃事件流。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只读回放指定轮并接回活跃事件流。已结束的轮回放至业务终态。示例：传 WorkspaceId、原 SessionId、原 RunId 和 AfterSequence=&quot;42&quot;，只读大于 42 的帧。无已消费数据帧时省略 AfterSequence。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRunEventStreamRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionRunEventStreamResponse
        /// </returns>
        public GetSessionRunEventStreamResponse GetSessionRunEventStreamWithOptions(GetSessionRunEventStreamRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AfterSequence))
            {
                query["AfterSequence"] = request.AfterSequence;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSessionRunEventStream",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionRunEventStreamResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>只读回放指定轮并接回活跃事件流。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只读回放指定轮并接回活跃事件流。已结束的轮回放至业务终态。示例：传 WorkspaceId、原 SessionId、原 RunId 和 AfterSequence=&quot;42&quot;，只读大于 42 的帧。无已消费数据帧时省略 AfterSequence。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRunEventStreamRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionRunEventStreamResponse
        /// </returns>
        public async Task<GetSessionRunEventStreamResponse> GetSessionRunEventStreamWithOptionsAsync(GetSessionRunEventStreamRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AfterSequence))
            {
                query["AfterSequence"] = request.AfterSequence;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSessionRunEventStream",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionRunEventStreamResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>只读回放指定轮并接回活跃事件流。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只读回放指定轮并接回活跃事件流。已结束的轮回放至业务终态。示例：传 WorkspaceId、原 SessionId、原 RunId 和 AfterSequence=&quot;42&quot;，只读大于 42 的帧。无已消费数据帧时省略 AfterSequence。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRunEventStreamRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionRunEventStreamResponse
        /// </returns>
        public GetSessionRunEventStreamResponse GetSessionRunEventStream(GetSessionRunEventStreamRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSessionRunEventStreamWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>只读回放指定轮并接回活跃事件流。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>只读回放指定轮并接回活跃事件流。已结束的轮回放至业务终态。示例：传 WorkspaceId、原 SessionId、原 RunId 和 AfterSequence=&quot;42&quot;，只读大于 42 的帧。无已消费数据帧时省略 AfterSequence。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetSessionRunEventStreamRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSessionRunEventStreamResponse
        /// </returns>
        public async Task<GetSessionRunEventStreamResponse> GetSessionRunEventStreamAsync(GetSessionRunEventStreamRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSessionRunEventStreamWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。先通过 ListTestObjects 取得 TestObjectRef，再原样传入。当前对象返回测试范围和接入配置摘要，智能体快照返回关联的知识引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTestObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectResponse
        /// </returns>
        public GetTestObjectResponse GetTestObjectWithOptions(GetTestObjectRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTestObjectShrinkRequest request = new GetTestObjectShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeOverviewMetrics))
            {
                query["IncludeOverviewMetrics"] = request.IncludeOverviewMetrics;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestObject",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestObjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。先通过 ListTestObjects 取得 TestObjectRef，再原样传入。当前对象返回测试范围和接入配置摘要，智能体快照返回关联的知识引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTestObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectResponse
        /// </returns>
        public async Task<GetTestObjectResponse> GetTestObjectWithOptionsAsync(GetTestObjectRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTestObjectShrinkRequest request = new GetTestObjectShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeOverviewMetrics))
            {
                query["IncludeOverviewMetrics"] = request.IncludeOverviewMetrics;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestObject",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestObjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。先通过 ListTestObjects 取得 TestObjectRef，再原样传入。当前对象返回测试范围和接入配置摘要，智能体快照返回关联的知识引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectResponse
        /// </returns>
        public GetTestObjectResponse GetTestObject(GetTestObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTestObjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中当前测试对象或指定版本的智能体快照。先通过 ListTestObjects 取得 TestObjectRef，再原样传入。当前对象返回测试范围和接入配置摘要，智能体快照返回关联的知识引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectResponse
        /// </returns>
        public async Task<GetTestObjectResponse> GetTestObjectAsync(GetTestObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTestObjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取测试对象的固定版本用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取对象管理用例的指定版本，ContentDigest 可用于核对。返回 Git 提交、正文与脚本相对引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTestObjectCaseRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectCaseResponse
        /// </returns>
        public GetTestObjectCaseResponse GetTestObjectCaseWithOptions(GetTestObjectCaseRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTestObjectCaseShrinkRequest request = new GetTestObjectCaseShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseId))
            {
                query["CaseId"] = request.CaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseVersion))
            {
                query["CaseVersion"] = request.CaseVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentDigest))
            {
                query["ContentDigest"] = request.ContentDigest;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestObjectCase",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestObjectCaseResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取测试对象的固定版本用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取对象管理用例的指定版本，ContentDigest 可用于核对。返回 Git 提交、正文与脚本相对引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTestObjectCaseRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectCaseResponse
        /// </returns>
        public async Task<GetTestObjectCaseResponse> GetTestObjectCaseWithOptionsAsync(GetTestObjectCaseRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTestObjectCaseShrinkRequest request = new GetTestObjectCaseShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseId))
            {
                query["CaseId"] = request.CaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseVersion))
            {
                query["CaseVersion"] = request.CaseVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContentDigest))
            {
                query["ContentDigest"] = request.ContentDigest;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestObjectCase",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestObjectCaseResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取测试对象的固定版本用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取对象管理用例的指定版本，ContentDigest 可用于核对。返回 Git 提交、正文与脚本相对引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestObjectCaseRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectCaseResponse
        /// </returns>
        public GetTestObjectCaseResponse GetTestObjectCase(GetTestObjectCaseRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTestObjectCaseWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>读取测试对象的固定版本用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>读取对象管理用例的指定版本，ContentDigest 可用于核对。返回 Git 提交、正文与脚本相对引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestObjectCaseRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestObjectCaseResponse
        /// </returns>
        public async Task<GetTestObjectCaseResponse> GetTestObjectCaseAsync(GetTestObjectCaseRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTestObjectCaseWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询测试任务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询测试任务。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestingTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestingTaskResponse
        /// </returns>
        public GetTestingTaskResponse GetTestingTaskWithOptions(GetTestingTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestingTask",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestingTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询测试任务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询测试任务。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestingTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTestingTaskResponse
        /// </returns>
        public async Task<GetTestingTaskResponse> GetTestingTaskWithOptionsAsync(GetTestingTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskId))
            {
                query["TaskId"] = request.TaskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTestingTask",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTestingTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询测试任务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询测试任务。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestingTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestingTaskResponse
        /// </returns>
        public GetTestingTaskResponse GetTestingTask(GetTestingTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetTestingTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询测试任务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询测试任务。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTestingTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTestingTaskResponse
        /// </returns>
        public async Task<GetTestingTaskResponse> GetTestingTaskAsync(GetTestingTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetTestingTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceResponse
        /// </returns>
        public GetWorkspaceResponse GetWorkspaceWithOptions(GetWorkspaceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshRuntime))
            {
                query["RefreshRuntime"] = request.RefreshRuntime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkspace",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkspaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceResponse
        /// </returns>
        public async Task<GetWorkspaceResponse> GetWorkspaceWithOptionsAsync(GetWorkspaceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshRuntime))
            {
                query["RefreshRuntime"] = request.RefreshRuntime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetWorkspace",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetWorkspaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceResponse
        /// </returns>
        public GetWorkspaceResponse GetWorkspace(GetWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetWorkspaceWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetWorkspaceResponse
        /// </returns>
        public async Task<GetWorkspaceResponse> GetWorkspaceAsync(GetWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetWorkspaceWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的设计用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按已存储的明确设计关联查询功能点对应的有效当前用例版本。仅在关联版本和目标匹配时返回。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListFeatureDesignCasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureDesignCasesResponse
        /// </returns>
        public ListFeatureDesignCasesResponse ListFeatureDesignCasesWithOptions(ListFeatureDesignCasesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListFeatureDesignCasesShrinkRequest request = new ListFeatureDesignCasesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeatureId))
            {
                query["FeatureId"] = request.FeatureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFeatureDesignCases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFeatureDesignCasesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的设计用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按已存储的明确设计关联查询功能点对应的有效当前用例版本。仅在关联版本和目标匹配时返回。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListFeatureDesignCasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureDesignCasesResponse
        /// </returns>
        public async Task<ListFeatureDesignCasesResponse> ListFeatureDesignCasesWithOptionsAsync(ListFeatureDesignCasesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListFeatureDesignCasesShrinkRequest request = new ListFeatureDesignCasesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeatureId))
            {
                query["FeatureId"] = request.FeatureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFeatureDesignCases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFeatureDesignCasesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的设计用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按已存储的明确设计关联查询功能点对应的有效当前用例版本。仅在关联版本和目标匹配时返回。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListFeatureDesignCasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureDesignCasesResponse
        /// </returns>
        public ListFeatureDesignCasesResponse ListFeatureDesignCases(ListFeatureDesignCasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListFeatureDesignCasesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的设计用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按已存储的明确设计关联查询功能点对应的有效当前用例版本。仅在关联版本和目标匹配时返回。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListFeatureDesignCasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureDesignCasesResponse
        /// </returns>
        public async Task<ListFeatureDesignCasesResponse> ListFeatureDesignCasesAsync(ListFeatureDesignCasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListFeatureDesignCasesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的测试引用</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按类型读取已确认的任务范围或执行报告中冻结的功能引用。仅限当前可见会话中的同对象、同目标类型记录。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListFeatureTestingReferencesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureTestingReferencesResponse
        /// </returns>
        public ListFeatureTestingReferencesResponse ListFeatureTestingReferencesWithOptions(ListFeatureTestingReferencesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListFeatureTestingReferencesShrinkRequest request = new ListFeatureTestingReferencesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeatureId))
            {
                query["FeatureId"] = request.FeatureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceType))
            {
                query["ReferenceType"] = request.ReferenceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFeatureTestingReferences",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFeatureTestingReferencesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的测试引用</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按类型读取已确认的任务范围或执行报告中冻结的功能引用。仅限当前可见会话中的同对象、同目标类型记录。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListFeatureTestingReferencesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureTestingReferencesResponse
        /// </returns>
        public async Task<ListFeatureTestingReferencesResponse> ListFeatureTestingReferencesWithOptionsAsync(ListFeatureTestingReferencesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListFeatureTestingReferencesShrinkRequest request = new ListFeatureTestingReferencesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeatureId))
            {
                query["FeatureId"] = request.FeatureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceType))
            {
                query["ReferenceType"] = request.ReferenceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFeatureTestingReferences",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFeatureTestingReferencesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的测试引用</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按类型读取已确认的任务范围或执行报告中冻结的功能引用。仅限当前可见会话中的同对象、同目标类型记录。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListFeatureTestingReferencesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureTestingReferencesResponse
        /// </returns>
        public ListFeatureTestingReferencesResponse ListFeatureTestingReferences(ListFeatureTestingReferencesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListFeatureTestingReferencesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询功能点关联的测试引用</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按类型读取已确认的任务范围或执行报告中冻结的功能引用。仅限当前可见会话中的同对象、同目标类型记录。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListFeatureTestingReferencesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFeatureTestingReferencesResponse
        /// </returns>
        public async Task<ListFeatureTestingReferencesResponse> ListFeatureTestingReferencesAsync(ListFeatureTestingReferencesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListFeatureTestingReferencesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识库列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识库列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeBasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeBasesResponse
        /// </returns>
        public ListKnowledgeBasesResponse ListKnowledgeBasesWithOptions(ListKnowledgeBasesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListKnowledgeBases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListKnowledgeBasesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识库列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识库列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeBasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeBasesResponse
        /// </returns>
        public async Task<ListKnowledgeBasesResponse> ListKnowledgeBasesWithOptionsAsync(ListKnowledgeBasesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListKnowledgeBases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListKnowledgeBasesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识库列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识库列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeBasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeBasesResponse
        /// </returns>
        public ListKnowledgeBasesResponse ListKnowledgeBases(ListKnowledgeBasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListKnowledgeBasesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识库列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识库列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeBasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeBasesResponse
        /// </returns>
        public async Task<ListKnowledgeBasesResponse> ListKnowledgeBasesAsync(ListKnowledgeBasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListKnowledgeBasesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeFilesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeFilesResponse
        /// </returns>
        public ListKnowledgeFilesResponse ListKnowledgeFilesWithOptions(ListKnowledgeFilesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectoryPath))
            {
                query["DirectoryPath"] = request.DirectoryPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBaseId))
            {
                query["KnowledgeBaseId"] = request.KnowledgeBaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListKnowledgeFiles",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListKnowledgeFilesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeFilesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeFilesResponse
        /// </returns>
        public async Task<ListKnowledgeFilesResponse> ListKnowledgeFilesWithOptionsAsync(ListKnowledgeFilesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DirectoryPath))
            {
                query["DirectoryPath"] = request.DirectoryPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeBaseId))
            {
                query["KnowledgeBaseId"] = request.KnowledgeBaseId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListKnowledgeFiles",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListKnowledgeFilesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeFilesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeFilesResponse
        /// </returns>
        public ListKnowledgeFilesResponse ListKnowledgeFiles(ListKnowledgeFilesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListKnowledgeFilesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询知识文件列表。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询知识文件列表。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListKnowledgeFilesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListKnowledgeFilesResponse
        /// </returns>
        public async Task<ListKnowledgeFilesResponse> ListKnowledgeFilesAsync(ListKnowledgeFilesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListKnowledgeFilesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>省略 NextToken 从最近一页开始。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>省略 NextToken 从最近一页开始。页内按时间顺序展示，下一页包含更早的消息。示例：传 WorkspaceId、SessionId、MaxResults=10，或从 GetSession.Data.NextToken 续页。InvalidParameter 时检查目标会话、游标及分页大小，失效后重新取首页。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionMessagesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionMessagesResponse
        /// </returns>
        public ListSessionMessagesResponse ListSessionMessagesWithOptions(ListSessionMessagesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessionMessages",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionMessagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>省略 NextToken 从最近一页开始。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>省略 NextToken 从最近一页开始。页内按时间顺序展示，下一页包含更早的消息。示例：传 WorkspaceId、SessionId、MaxResults=10，或从 GetSession.Data.NextToken 续页。InvalidParameter 时检查目标会话、游标及分页大小，失效后重新取首页。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionMessagesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionMessagesResponse
        /// </returns>
        public async Task<ListSessionMessagesResponse> ListSessionMessagesWithOptionsAsync(ListSessionMessagesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessionMessages",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionMessagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>省略 NextToken 从最近一页开始。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>省略 NextToken 从最近一页开始。页内按时间顺序展示，下一页包含更早的消息。示例：传 WorkspaceId、SessionId、MaxResults=10，或从 GetSession.Data.NextToken 续页。InvalidParameter 时检查目标会话、游标及分页大小，失效后重新取首页。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionMessagesResponse
        /// </returns>
        public ListSessionMessagesResponse ListSessionMessages(ListSessionMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListSessionMessagesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>省略 NextToken 从最近一页开始。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>省略 NextToken 从最近一页开始。页内按时间顺序展示，下一页包含更早的消息。示例：传 WorkspaceId、SessionId、MaxResults=10，或从 GetSession.Data.NextToken 续页。InvalidParameter 时检查目标会话、游标及分页大小，失效后重新取首页。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionMessagesResponse
        /// </returns>
        public async Task<ListSessionMessagesResponse> ListSessionMessagesAsync(ListSessionMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListSessionMessagesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按归档状态或标题关键字分页列出会话。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按归档状态或标题关键字分页列出会话。示例：用 WorkspaceId、Archived=true、MaxResults=10 获取归档首页。HasMore 为 true 时携带其 NextToken 和原筛选条件。游标无效或过期返回 InvalidParameter，请从相同筛选的首页重新开始。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public ListSessionsResponse ListSessionsWithOptions(ListSessionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["Archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessions",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按归档状态或标题关键字分页列出会话。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按归档状态或标题关键字分页列出会话。示例：用 WorkspaceId、Archived=true、MaxResults=10 获取归档首页。HasMore 为 true 时携带其 NextToken 和原筛选条件。游标无效或过期返回 InvalidParameter，请从相同筛选的首页重新开始。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public async Task<ListSessionsResponse> ListSessionsWithOptionsAsync(ListSessionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["Archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessions",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按归档状态或标题关键字分页列出会话。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按归档状态或标题关键字分页列出会话。示例：用 WorkspaceId、Archived=true、MaxResults=10 获取归档首页。HasMore 为 true 时携带其 NextToken 和原筛选条件。游标无效或过期返回 InvalidParameter，请从相同筛选的首页重新开始。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public ListSessionsResponse ListSessions(ListSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListSessionsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按归档状态或标题关键字分页列出会话。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按归档状态或标题关键字分页列出会话。示例：用 WorkspaceId、Archived=true、MaxResults=10 获取归档首页。HasMore 为 true 时携带其 NextToken 和原筛选条件。游标无效或过期返回 InvalidParameter，请从相同筛选的首页重新开始。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSessionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSessionsResponse
        /// </returns>
        public async Task<ListSessionsResponse> ListSessionsAsync(ListSessionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListSessionsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例集</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象管理用例集及当前可见成员数。CaseSetId 可用于筛选 ListTestObjectCases。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectCaseSetsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCaseSetsResponse
        /// </returns>
        public ListTestObjectCaseSetsResponse ListTestObjectCaseSetsWithOptions(ListTestObjectCaseSetsRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectCaseSetsShrinkRequest request = new ListTestObjectCaseSetsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectCaseSets",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectCaseSetsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例集</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象管理用例集及当前可见成员数。CaseSetId 可用于筛选 ListTestObjectCases。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectCaseSetsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCaseSetsResponse
        /// </returns>
        public async Task<ListTestObjectCaseSetsResponse> ListTestObjectCaseSetsWithOptionsAsync(ListTestObjectCaseSetsRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectCaseSetsShrinkRequest request = new ListTestObjectCaseSetsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectCaseSets",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectCaseSetsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例集</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象管理用例集及当前可见成员数。CaseSetId 可用于筛选 ListTestObjectCases。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectCaseSetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCaseSetsResponse
        /// </returns>
        public ListTestObjectCaseSetsResponse ListTestObjectCaseSets(ListTestObjectCaseSetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTestObjectCaseSetsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例集</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象管理用例集及当前可见成员数。CaseSetId 可用于筛选 ListTestObjectCases。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectCaseSetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCaseSetsResponse
        /// </returns>
        public async Task<ListTestObjectCaseSetsResponse> ListTestObjectCaseSetsAsync(ListTestObjectCaseSetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTestObjectCaseSetsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象或指定用例集中的当前固定版本引用；CaseId、CaseVersion、ContentDigest 可传给 GetTestObjectCase。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectCasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCasesResponse
        /// </returns>
        public ListTestObjectCasesResponse ListTestObjectCasesWithOptions(ListTestObjectCasesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectCasesShrinkRequest request = new ListTestObjectCasesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseSetId))
            {
                query["CaseSetId"] = request.CaseSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectCases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectCasesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象或指定用例集中的当前固定版本引用；CaseId、CaseVersion、ContentDigest 可传给 GetTestObjectCase。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectCasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCasesResponse
        /// </returns>
        public async Task<ListTestObjectCasesResponse> ListTestObjectCasesWithOptionsAsync(ListTestObjectCasesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectCasesShrinkRequest request = new ListTestObjectCasesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CaseSetId))
            {
                query["CaseSetId"] = request.CaseSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectCases",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectCasesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象或指定用例集中的当前固定版本引用；CaseId、CaseVersion、ContentDigest 可传给 GetTestObjectCase。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectCasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCasesResponse
        /// </returns>
        public ListTestObjectCasesResponse ListTestObjectCases(ListTestObjectCasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTestObjectCasesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的用例</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页读取对象或指定用例集中的当前固定版本引用；CaseId、CaseVersion、ContentDigest 可传给 GetTestObjectCase。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectCasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectCasesResponse
        /// </returns>
        public async Task<ListTestObjectCasesResponse> ListTestObjectCasesAsync(ListTestObjectCasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTestObjectCasesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的功能目录</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按对象类型分页读取模块层级、功能修订与适用目标。FeatureMapStatus 返回地图可用性和新鲜度，missing 时仍可查询独立功能目录。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectFeaturesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectFeaturesResponse
        /// </returns>
        public ListTestObjectFeaturesResponse ListTestObjectFeaturesWithOptions(ListTestObjectFeaturesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectFeaturesShrinkRequest request = new ListTestObjectFeaturesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModuleId))
            {
                query["ModuleId"] = request.ModuleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetId))
            {
                query["TargetId"] = request.TargetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectFeatures",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectFeaturesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的功能目录</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按对象类型分页读取模块层级、功能修订与适用目标。FeatureMapStatus 返回地图可用性和新鲜度，missing 时仍可查询独立功能目录。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// ListTestObjectFeaturesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectFeaturesResponse
        /// </returns>
        public async Task<ListTestObjectFeaturesResponse> ListTestObjectFeaturesWithOptionsAsync(ListTestObjectFeaturesRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListTestObjectFeaturesShrinkRequest request = new ListTestObjectFeaturesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TestObjectRef))
            {
                request.TestObjectRefShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TestObjectRef, "TestObjectRef", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModuleId))
            {
                query["ModuleId"] = request.ModuleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetId))
            {
                query["TargetId"] = request.TargetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TestObjectRefShrink))
            {
                query["TestObjectRef"] = request.TestObjectRefShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjectFeatures",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectFeaturesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的功能目录</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按对象类型分页读取模块层级、功能修订与适用目标。FeatureMapStatus 返回地图可用性和新鲜度，missing 时仍可查询独立功能目录。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectFeaturesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectFeaturesResponse
        /// </returns>
        public ListTestObjectFeaturesResponse ListTestObjectFeatures(ListTestObjectFeaturesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTestObjectFeaturesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>分页查询测试对象的功能目录</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>按对象类型分页读取模块层级、功能修订与适用目标。FeatureMapStatus 返回地图可用性和新鲜度，missing 时仍可查询独立功能目录。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectFeaturesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectFeaturesResponse
        /// </returns>
        public async Task<ListTestObjectFeaturesResponse> ListTestObjectFeaturesAsync(ListTestObjectFeaturesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTestObjectFeaturesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中的测试对象及智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中的测试对象及智能体快照。可按引用类型、对象类型或关键词筛选，返回的 TestObjectRef 可直接传给 GetTestObject。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectsResponse
        /// </returns>
        public ListTestObjectsResponse ListTestObjectsWithOptions(ListTestObjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["ObjectType"] = request.ObjectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefType))
            {
                query["RefType"] = request.RefType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjects",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中的测试对象及智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中的测试对象及智能体快照。可按引用类型、对象类型或关键词筛选，返回的 TestObjectRef 可直接传给 GetTestObject。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectsResponse
        /// </returns>
        public async Task<ListTestObjectsResponse> ListTestObjectsWithOptionsAsync(ListTestObjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["ObjectType"] = request.ObjectType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefType))
            {
                query["RefType"] = request.RefType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTestObjects",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTestObjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中的测试对象及智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中的测试对象及智能体快照。可按引用类型、对象类型或关键词筛选，返回的 TestObjectRef 可直接传给 GetTestObject。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectsResponse
        /// </returns>
        public ListTestObjectsResponse ListTestObjects(ListTestObjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTestObjectsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询工作空间中的测试对象及智能体快照。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询工作空间中的测试对象及智能体快照。可按引用类型、对象类型或关键词筛选，返回的 TestObjectRef 可直接传给 GetTestObject。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTestObjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTestObjectsResponse
        /// </returns>
        public async Task<ListTestObjectsResponse> ListTestObjectsAsync(ListTestObjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTestObjectsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前阿里云主账号可用的 ATS 工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页列出当前云账号有权访问的 ATS 工作空间，首次查询省略 NextToken。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public ListWorkspacesResponse ListWorkspacesWithOptions(ListWorkspacesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspacesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前阿里云主账号可用的 ATS 工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页列出当前云账号有权访问的 ATS 工作空间，首次查询省略 NextToken。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public async Task<ListWorkspacesResponse> ListWorkspacesWithOptionsAsync(ListWorkspacesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspacesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前阿里云主账号可用的 ATS 工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页列出当前云账号有权访问的 ATS 工作空间，首次查询省略 NextToken。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public ListWorkspacesResponse ListWorkspaces(ListWorkspacesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListWorkspacesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询当前阿里云主账号可用的 ATS 工作空间</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页列出当前云账号有权访问的 ATS 工作空间，首次查询省略 NextToken。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public async Task<ListWorkspacesResponse> ListWorkspacesAsync(ListWorkspacesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListWorkspacesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。Message 和 Resume 恰选一项。每个新问题或中断回复先生成并保存新的 RunId。重试复用原 RunId 和完整输入。示例：传入 WorkspaceId、SessionId、RunId 和 Message={&quot;Text&quot;:&quot;生成登录测试用例&quot;}。此权限涵盖已启用的资源准备、材料采用、用例生成和测试编排。IdempotencyConflict 时核对原请求。SessionBusy 时查询 ActiveRunId。SessionArchived 时按需取消归档。InterruptExpired 或 ScopeChanged 时重新读取 PendingInterrupt。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// StartSessionRunRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSessionRunResponse
        /// </returns>
        public StartSessionRunResponse StartSessionRunWithOptions(StartSessionRunRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            StartSessionRunShrinkRequest request = new StartSessionRunShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Message))
            {
                request.MessageShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Message, "Message", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Resources))
            {
                request.ResourcesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Resources, "Resources", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Resume))
            {
                request.ResumeShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Resume, "Resume", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourcesShrink))
            {
                query["Resources"] = request.ResourcesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResumeShrink))
            {
                query["Resume"] = request.ResumeShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageShrink))
            {
                body["Message"] = request.MessageShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSessionRun",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSessionRunResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。Message 和 Resume 恰选一项。每个新问题或中断回复先生成并保存新的 RunId。重试复用原 RunId 和完整输入。示例：传入 WorkspaceId、SessionId、RunId 和 Message={&quot;Text&quot;:&quot;生成登录测试用例&quot;}。此权限涵盖已启用的资源准备、材料采用、用例生成和测试编排。IdempotencyConflict 时核对原请求。SessionBusy 时查询 ActiveRunId。SessionArchived 时按需取消归档。InterruptExpired 或 ScopeChanged 时重新读取 PendingInterrupt。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// StartSessionRunRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSessionRunResponse
        /// </returns>
        public async Task<StartSessionRunResponse> StartSessionRunWithOptionsAsync(StartSessionRunRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            StartSessionRunShrinkRequest request = new StartSessionRunShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Message))
            {
                request.MessageShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Message, "Message", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Resources))
            {
                request.ResourcesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Resources, "Resources", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Resume))
            {
                request.ResumeShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Resume, "Resume", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourcesShrink))
            {
                query["Resources"] = request.ResourcesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResumeShrink))
            {
                query["Resume"] = request.ResumeShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageShrink))
            {
                body["Message"] = request.MessageShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSessionRun",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSessionRunResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。Message 和 Resume 恰选一项。每个新问题或中断回复先生成并保存新的 RunId。重试复用原 RunId 和完整输入。示例：传入 WorkspaceId、SessionId、RunId 和 Message={&quot;Text&quot;:&quot;生成登录测试用例&quot;}。此权限涵盖已启用的资源准备、材料采用、用例生成和测试编排。IdempotencyConflict 时核对原请求。SessionBusy 时查询 ActiveRunId。SessionArchived 时按需取消归档。InterruptExpired 或 ScopeChanged 时重新读取 PendingInterrupt。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartSessionRunRequest
        /// </param>
        /// 
        /// <returns>
        /// StartSessionRunResponse
        /// </returns>
        public StartSessionRunResponse StartSessionRun(StartSessionRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StartSessionRunWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>在已有 SessionId 中提交一轮并接收 SSE。Message 和 Resume 恰选一项。每个新问题或中断回复先生成并保存新的 RunId。重试复用原 RunId 和完整输入。示例：传入 WorkspaceId、SessionId、RunId 和 Message={&quot;Text&quot;:&quot;生成登录测试用例&quot;}。此权限涵盖已启用的资源准备、材料采用、用例生成和测试编排。IdempotencyConflict 时核对原请求。SessionBusy 时查询 ActiveRunId。SessionArchived 时按需取消归档。InterruptExpired 或 ScopeChanged 时重新读取 PendingInterrupt。 建流前的错误按 POP 业务错误返回。收到心跳仅保持连接。RUN_FINISHED 或 RUN_ERROR 才表示业务终态。此前 EOF 用最后处理的 Sequence 调 GetSessionRunEventStream。EventCursorExpired 或 CUSTOM/ats.snapshot_required 时用 GetSession 指定同一 RunId 替换快照。该轮仍活跃则传 RequestedRun.LastSequence 续读。快照仍返回 PayloadTooLarge 时减小 MessageLimit。最小页仍超限时向调用方报告并保留 RequestId。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartSessionRunRequest
        /// </param>
        /// 
        /// <returns>
        /// StartSessionRunResponse
        /// </returns>
        public async Task<StartSessionRunResponse> StartSessionRunAsync(StartSessionRunRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StartSessionRunWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。每条补充由调用方分配 InputId，响应丢失时复用原 RunId、InputId 和全部输入原样重试。accepted 表示已受理。通过 GetSession、ListSessionMessages 或原轮 MESSAGES_SNAPSHOT 读取后续状态。IdempotencyConflict 时核对原始标识和内容。RunNotAcceptingInput 时刷新轮次并保留草稿。InputCapacityExceeded 时等待队列有空位再原样提交。CapabilityUnavailable 或 DependencyUnavailable 时查询当前能力。Forbidden 时核对此 Action 的 RAM 权限和工作空间授权。InvalidParameter 时核对字段、长度和知识引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitSessionRunInputRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSessionRunInputResponse
        /// </returns>
        public SubmitSessionRunInputResponse SubmitSessionRunInputWithOptions(SubmitSessionRunInputRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitSessionRunInputShrinkRequest request = new SubmitSessionRunInputShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.KnowledgeRefs))
            {
                request.KnowledgeRefsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.KnowledgeRefs, "KnowledgeRefs", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Message))
            {
                request.MessageShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Message, "Message", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputId))
            {
                query["InputId"] = request.InputId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeRefsShrink))
            {
                query["KnowledgeRefs"] = request.KnowledgeRefsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageShrink))
            {
                query["Message"] = request.MessageShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSessionRunInput",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSessionRunInputResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。每条补充由调用方分配 InputId，响应丢失时复用原 RunId、InputId 和全部输入原样重试。accepted 表示已受理。通过 GetSession、ListSessionMessages 或原轮 MESSAGES_SNAPSHOT 读取后续状态。IdempotencyConflict 时核对原始标识和内容。RunNotAcceptingInput 时刷新轮次并保留草稿。InputCapacityExceeded 时等待队列有空位再原样提交。CapabilityUnavailable 或 DependencyUnavailable 时查询当前能力。Forbidden 时核对此 Action 的 RAM 权限和工作空间授权。InvalidParameter 时核对字段、长度和知识引用。</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// SubmitSessionRunInputRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSessionRunInputResponse
        /// </returns>
        public async Task<SubmitSessionRunInputResponse> SubmitSessionRunInputWithOptionsAsync(SubmitSessionRunInputRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SubmitSessionRunInputShrinkRequest request = new SubmitSessionRunInputShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.KnowledgeRefs))
            {
                request.KnowledgeRefsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.KnowledgeRefs, "KnowledgeRefs", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Message))
            {
                request.MessageShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Message, "Message", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputId))
            {
                query["InputId"] = request.InputId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KnowledgeRefsShrink))
            {
                query["KnowledgeRefs"] = request.KnowledgeRefsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageShrink))
            {
                query["Message"] = request.MessageShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RunId))
            {
                query["RunId"] = request.RunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSessionRunInput",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSessionRunInputResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。每条补充由调用方分配 InputId，响应丢失时复用原 RunId、InputId 和全部输入原样重试。accepted 表示已受理。通过 GetSession、ListSessionMessages 或原轮 MESSAGES_SNAPSHOT 读取后续状态。IdempotencyConflict 时核对原始标识和内容。RunNotAcceptingInput 时刷新轮次并保留草稿。InputCapacityExceeded 时等待队列有空位再原样提交。CapabilityUnavailable 或 DependencyUnavailable 时查询当前能力。Forbidden 时核对此 Action 的 RAM 权限和工作空间授权。InvalidParameter 时核对字段、长度和知识引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitSessionRunInputRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSessionRunInputResponse
        /// </returns>
        public SubmitSessionRunInputResponse SubmitSessionRunInput(SubmitSessionRunInputRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitSessionRunInputWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>向当前仍接受补充的 RunId 提交用户消息和可选知识引用，返回 JSON 回执。每条补充由调用方分配 InputId，响应丢失时复用原 RunId、InputId 和全部输入原样重试。accepted 表示已受理。通过 GetSession、ListSessionMessages 或原轮 MESSAGES_SNAPSHOT 读取后续状态。IdempotencyConflict 时核对原始标识和内容。RunNotAcceptingInput 时刷新轮次并保留草稿。InputCapacityExceeded 时等待队列有空位再原样提交。CapabilityUnavailable 或 DependencyUnavailable 时查询当前能力。Forbidden 时核对此 Action 的 RAM 权限和工作空间授权。InvalidParameter 时核对字段、长度和知识引用。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitSessionRunInputRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSessionRunInputResponse
        /// </returns>
        public async Task<SubmitSessionRunInputResponse> SubmitSessionRunInputAsync(SubmitSessionRunInputRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitSessionRunInputWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>单次更新 Title 或 Archived，恰选一项。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>单次更新 Title 或 Archived，恰选一项。归档与取消归档须同时提供当前 ExpectedLifecycleETag。返回更新后的元数据。示例：以 GetSession 的 LifecycleETag 和 Archived=true 归档。重命名仅传 Title 和资源标识。InvalidParameter 时检查互斥和条件字段。RevisionConflict（412）时刷新并核对状态后再提交。SessionBusy（409）时等待会话及关联任务空闲。SessionActivityUnknown（409）时刷新关联任务状态后重试。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public UpdateSessionResponse UpdateSessionWithOptions(UpdateSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["Archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedLifecycleETag))
            {
                query["ExpectedLifecycleETag"] = request.ExpectedLifecycleETag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>单次更新 Title 或 Archived，恰选一项。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>单次更新 Title 或 Archived，恰选一项。归档与取消归档须同时提供当前 ExpectedLifecycleETag。返回更新后的元数据。示例：以 GetSession 的 LifecycleETag 和 Archived=true 归档。重命名仅传 Title 和资源标识。InvalidParameter 时检查互斥和条件字段。RevisionConflict（412）时刷新并核对状态后再提交。SessionBusy（409）时等待会话及关联任务空闲。SessionActivityUnknown（409）时刷新关联任务状态后重试。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public async Task<UpdateSessionResponse> UpdateSessionWithOptionsAsync(UpdateSessionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["Archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedLifecycleETag))
            {
                query["ExpectedLifecycleETag"] = request.ExpectedLifecycleETag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["SessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["WorkspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSession",
                Version = "2026-11-11",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>单次更新 Title 或 Archived，恰选一项。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>单次更新 Title 或 Archived，恰选一项。归档与取消归档须同时提供当前 ExpectedLifecycleETag。返回更新后的元数据。示例：以 GetSession 的 LifecycleETag 和 Archived=true 归档。重命名仅传 Title 和资源标识。InvalidParameter 时检查互斥和条件字段。RevisionConflict（412）时刷新并核对状态后再提交。SessionBusy（409）时等待会话及关联任务空闲。SessionActivityUnknown（409）时刷新关联任务状态后重试。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public UpdateSessionResponse UpdateSession(UpdateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSessionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>单次更新 Title 或 Archived，恰选一项。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>单次更新 Title 或 Archived，恰选一项。归档与取消归档须同时提供当前 ExpectedLifecycleETag。返回更新后的元数据。示例：以 GetSession 的 LifecycleETag 和 Archived=true 归档。重命名仅传 Title 和资源标识。InvalidParameter 时检查互斥和条件字段。RevisionConflict（412）时刷新并核对状态后再提交。SessionBusy（409）时等待会话及关联任务空闲。SessionActivityUnknown（409）时刷新关联任务状态后重试。 凭证和 RAM 校验失败时检查签名和该 Action 的授权（Unauthenticated、Forbidden）。ResourceNotFound 时核对当前账号、空间和资源标识。 InvalidParameter 时核对必填项、类型和值域。</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionResponse
        /// </returns>
        public async Task<UpdateSessionResponse> UpdateSessionAsync(UpdateSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSessionWithOptionsAsync(request, runtime);
        }

    }
}
