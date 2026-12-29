// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Yike20260707.Models;

namespace AlibabaCloud.SDK.Yike20260707
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Yike";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("yike", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds members to a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds users under the same Alibaba Cloud account to a specified project in the default workspace of the Alibaba Cloud account, and grants the Edit permission by default. ProjectId specifies the project ID. YikeUserIds specifies a comma-separated list of Yike user IDs, which are not Alibaba Cloud UIDs. Currently, only the default workspace of the Alibaba Cloud account is supported, and projects in newly created workspaces are not supported. This operation follows the behavior of the original member API operation: adding an existing member resets the project permissions. Regular members are assigned the Edit permission, and SuperAdmins of the default workspace retain the Manage permission. Only Alibaba Cloud accounts that have activated ProductionOpenAPI are supported. Default Alibaba Cloud account projects (pd_Alibaba Cloud account ID) are not supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddProjectMembersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddProjectMembersResponse
        /// </returns>
        public AddProjectMembersResponse AddProjectMembersWithOptions(AddProjectMembersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeUserIds))
            {
                query["YikeUserIds"] = request.YikeUserIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddProjectMembers",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddProjectMembersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds members to a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds users under the same Alibaba Cloud account to a specified project in the default workspace of the Alibaba Cloud account, and grants the Edit permission by default. ProjectId specifies the project ID. YikeUserIds specifies a comma-separated list of Yike user IDs, which are not Alibaba Cloud UIDs. Currently, only the default workspace of the Alibaba Cloud account is supported, and projects in newly created workspaces are not supported. This operation follows the behavior of the original member API operation: adding an existing member resets the project permissions. Regular members are assigned the Edit permission, and SuperAdmins of the default workspace retain the Manage permission. Only Alibaba Cloud accounts that have activated ProductionOpenAPI are supported. Default Alibaba Cloud account projects (pd_Alibaba Cloud account ID) are not supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddProjectMembersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddProjectMembersResponse
        /// </returns>
        public async Task<AddProjectMembersResponse> AddProjectMembersWithOptionsAsync(AddProjectMembersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeUserIds))
            {
                query["YikeUserIds"] = request.YikeUserIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddProjectMembers",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddProjectMembersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds members to a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds users under the same Alibaba Cloud account to a specified project in the default workspace of the Alibaba Cloud account, and grants the Edit permission by default. ProjectId specifies the project ID. YikeUserIds specifies a comma-separated list of Yike user IDs, which are not Alibaba Cloud UIDs. Currently, only the default workspace of the Alibaba Cloud account is supported, and projects in newly created workspaces are not supported. This operation follows the behavior of the original member API operation: adding an existing member resets the project permissions. Regular members are assigned the Edit permission, and SuperAdmins of the default workspace retain the Manage permission. Only Alibaba Cloud accounts that have activated ProductionOpenAPI are supported. Default Alibaba Cloud account projects (pd_Alibaba Cloud account ID) are not supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddProjectMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// AddProjectMembersResponse
        /// </returns>
        public AddProjectMembersResponse AddProjectMembers(AddProjectMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddProjectMembersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds members to a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds users under the same Alibaba Cloud account to a specified project in the default workspace of the Alibaba Cloud account, and grants the Edit permission by default. ProjectId specifies the project ID. YikeUserIds specifies a comma-separated list of Yike user IDs, which are not Alibaba Cloud UIDs. Currently, only the default workspace of the Alibaba Cloud account is supported, and projects in newly created workspaces are not supported. This operation follows the behavior of the original member API operation: adding an existing member resets the project permissions. Regular members are assigned the Edit permission, and SuperAdmins of the default workspace retain the Manage permission. Only Alibaba Cloud accounts that have activated ProductionOpenAPI are supported. Default Alibaba Cloud account projects (pd_Alibaba Cloud account ID) are not supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// AddProjectMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// AddProjectMembersResponse
        /// </returns>
        public async Task<AddProjectMembersResponse> AddProjectMembersAsync(AddProjectMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddProjectMembersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of multiple media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediasResponse
        /// </returns>
        public BatchGetMediasResponse BatchGetMediasWithOptions(BatchGetMediasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthTimeout))
            {
                query["AuthTimeout"] = request.AuthTimeout;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIds))
            {
                query["MediaIds"] = request.MediaIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceIds))
            {
                query["ReferenceIds"] = request.ReferenceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReturnDynamicMeta))
            {
                query["ReturnDynamicMeta"] = request.ReturnDynamicMeta;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetMedias",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetMediasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of multiple media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediasResponse
        /// </returns>
        public async Task<BatchGetMediasResponse> BatchGetMediasWithOptionsAsync(BatchGetMediasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthTimeout))
            {
                query["AuthTimeout"] = request.AuthTimeout;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIds))
            {
                query["MediaIds"] = request.MediaIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceIds))
            {
                query["ReferenceIds"] = request.ReferenceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReturnDynamicMeta))
            {
                query["ReturnDynamicMeta"] = request.ReturnDynamicMeta;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetMedias",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetMediasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of multiple media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediasRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediasResponse
        /// </returns>
        public BatchGetMediasResponse BatchGetMedias(BatchGetMediasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BatchGetMediasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of multiple media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetMediasRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetMediasResponse
        /// </returns>
        public async Task<BatchGetMediasResponse> BatchGetMediasAsync(BatchGetMediasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BatchGetMediasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries multiple video character replacement jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and results of multiple video character replacement jobs. JobIds is a comma-separated string of job IDs. The response includes a JobList. The input parameters for each job are located in the AppInputConfig field. For the single query operation GetVideoCharacterReplaceJob, the corresponding field is AppParams. When the Status is Finished, you can retrieve the output media assets from the Result field.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetVideoCharacterReplaceJobsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetVideoCharacterReplaceJobsResponse
        /// </returns>
        public BatchGetVideoCharacterReplaceJobsResponse BatchGetVideoCharacterReplaceJobsWithOptions(BatchGetVideoCharacterReplaceJobsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobIds))
            {
                query["JobIds"] = request.JobIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetVideoCharacterReplaceJobs",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetVideoCharacterReplaceJobsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries multiple video character replacement jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and results of multiple video character replacement jobs. JobIds is a comma-separated string of job IDs. The response includes a JobList. The input parameters for each job are located in the AppInputConfig field. For the single query operation GetVideoCharacterReplaceJob, the corresponding field is AppParams. When the Status is Finished, you can retrieve the output media assets from the Result field.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetVideoCharacterReplaceJobsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchGetVideoCharacterReplaceJobsResponse
        /// </returns>
        public async Task<BatchGetVideoCharacterReplaceJobsResponse> BatchGetVideoCharacterReplaceJobsWithOptionsAsync(BatchGetVideoCharacterReplaceJobsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobIds))
            {
                query["JobIds"] = request.JobIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchGetVideoCharacterReplaceJobs",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchGetVideoCharacterReplaceJobsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries multiple video character replacement jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and results of multiple video character replacement jobs. JobIds is a comma-separated string of job IDs. The response includes a JobList. The input parameters for each job are located in the AppInputConfig field. For the single query operation GetVideoCharacterReplaceJob, the corresponding field is AppParams. When the Status is Finished, you can retrieve the output media assets from the Result field.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetVideoCharacterReplaceJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetVideoCharacterReplaceJobsResponse
        /// </returns>
        public BatchGetVideoCharacterReplaceJobsResponse BatchGetVideoCharacterReplaceJobs(BatchGetVideoCharacterReplaceJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BatchGetVideoCharacterReplaceJobsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries multiple video character replacement jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and results of multiple video character replacement jobs. JobIds is a comma-separated string of job IDs. The response includes a JobList. The input parameters for each job are located in the AppInputConfig field. For the single query operation GetVideoCharacterReplaceJob, the corresponding field is AppParams. When the Status is Finished, you can retrieve the output media assets from the Result field.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// BatchGetVideoCharacterReplaceJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchGetVideoCharacterReplaceJobsResponse
        /// </returns>
        public async Task<BatchGetVideoCharacterReplaceJobsResponse> BatchGetVideoCharacterReplaceJobsAsync(BatchGetVideoCharacterReplaceJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BatchGetVideoCharacterReplaceJobsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelGenerationJobResponse
        /// </returns>
        public CancelGenerationJobResponse CancelGenerationJobWithOptions(CancelGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelGenerationJobResponse
        /// </returns>
        public async Task<CancelGenerationJobResponse> CancelGenerationJobWithOptionsAsync(CancelGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelGenerationJobResponse
        /// </returns>
        public CancelGenerationJobResponse CancelGenerationJob(CancelGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels a generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelGenerationJobResponse
        /// </returns>
        public async Task<CancelGenerationJobResponse> CancelGenerationJobAsync(CancelGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Categories support up to three levels of hierarchy, and each level supports up to 100 subcategories.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAssetCategoryResponse
        /// </returns>
        public CreateAssetCategoryResponse CreateAssetCategoryWithOptions(CreateAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryName))
            {
                query["CategoryName"] = request.CategoryName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                query["ParentId"] = request.ParentId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAssetCategoryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Categories support up to three levels of hierarchy, and each level supports up to 100 subcategories.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAssetCategoryResponse
        /// </returns>
        public async Task<CreateAssetCategoryResponse> CreateAssetCategoryWithOptionsAsync(CreateAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryName))
            {
                query["CategoryName"] = request.CategoryName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                query["ParentId"] = request.ParentId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAssetCategoryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Categories support up to three levels of hierarchy, and each level supports up to 100 subcategories.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAssetCategoryResponse
        /// </returns>
        public CreateAssetCategoryResponse CreateAssetCategory(CreateAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateAssetCategoryWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Categories support up to three levels of hierarchy, and each level supports up to 100 subcategories.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAssetCategoryResponse
        /// </returns>
        public async Task<CreateAssetCategoryResponse> CreateAssetCategoryAsync(CreateAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateAssetCategoryWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateInfiniteCanvasResponse
        /// </returns>
        public CreateInfiniteCanvasResponse CreateInfiniteCanvasWithOptions(CreateInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverUrl))
            {
                query["CoverUrl"] = request.CoverUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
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
                Action = "CreateInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateInfiniteCanvasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateInfiniteCanvasResponse
        /// </returns>
        public async Task<CreateInfiniteCanvasResponse> CreateInfiniteCanvasWithOptionsAsync(CreateInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverUrl))
            {
                query["CoverUrl"] = request.CoverUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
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
                Action = "CreateInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateInfiniteCanvasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateInfiniteCanvasResponse
        /// </returns>
        public CreateInfiniteCanvasResponse CreateInfiniteCanvas(CreateInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateInfiniteCanvasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateInfiniteCanvasResponse
        /// </returns>
        public async Task<CreateInfiniteCanvasResponse> CreateInfiniteCanvasAsync(CreateInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateInfiniteCanvasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates Object Storage Service (OSS) upload credentials for client-side direct upload without registering media assets or creating media asset records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation generates temporary OSS upload credentials to allow clients to upload files directly to a specified OSS bucket.</description></item>
        /// <item><description>The FileExt parameter is required. It specifies the extension of the file to upload, such as mp4 or wav. Do not include a period.</description></item>
        /// <item><description>The FileType parameter is optional. The default value is Media. It affects the path segment in the returned ObjectKey.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                query["CredentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExt))
            {
                query["FileExt"] = request.FileExt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucket))
            {
                query["TargetBucket"] = request.TargetBucket;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOssUpload",
                Version = "2026-07-07",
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
        /// <para>Generates Object Storage Service (OSS) upload credentials for client-side direct upload without registering media assets or creating media asset records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation generates temporary OSS upload credentials to allow clients to upload files directly to a specified OSS bucket.</description></item>
        /// <item><description>The FileExt parameter is required. It specifies the extension of the file to upload, such as mp4 or wav. Do not include a period.</description></item>
        /// <item><description>The FileType parameter is optional. The default value is Media. It affects the path segment in the returned ObjectKey.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                query["CredentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileExt))
            {
                query["FileExt"] = request.FileExt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileType))
            {
                query["FileType"] = request.FileType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetBucket))
            {
                query["TargetBucket"] = request.TargetBucket;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOssUpload",
                Version = "2026-07-07",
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
        /// <para>Generates Object Storage Service (OSS) upload credentials for client-side direct upload without registering media assets or creating media asset records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation generates temporary OSS upload credentials to allow clients to upload files directly to a specified OSS bucket.</description></item>
        /// <item><description>The FileExt parameter is required. It specifies the extension of the file to upload, such as mp4 or wav. Do not include a period.</description></item>
        /// <item><description>The FileType parameter is optional. The default value is Media. It affects the path segment in the returned ObjectKey.</description></item>
        /// </list>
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
        /// <para>Generates Object Storage Service (OSS) upload credentials for client-side direct upload without registering media assets or creating media asset records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation generates temporary OSS upload credentials to allow clients to upload files directly to a specified OSS bucket.</description></item>
        /// <item><description>The FileExt parameter is required. It specifies the extension of the file to upload, such as mp4 or wav. Do not include a period.</description></item>
        /// <item><description>The FileType parameter is optional. The default value is Media. It affects the path segment in the returned ObjectKey.</description></item>
        /// </list>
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
        /// <para>Creates a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a project in a specified workspace and returns the project ID. If WorkspaceId is not specified, the default workspace of the current account is used. After the project is created, you can call GetProject to query the details or call ListProjects to list projects.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public CreateProjectResponse CreateProjectWithOptions(CreateProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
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
                Action = "CreateProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a project in a specified workspace and returns the project ID. If WorkspaceId is not specified, the default workspace of the current account is used. After the project is created, you can call GetProject to query the details or call ListProjects to list projects.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public async Task<CreateProjectResponse> CreateProjectWithOptionsAsync(CreateProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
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
                Action = "CreateProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a project in a specified workspace and returns the project ID. If WorkspaceId is not specified, the default workspace of the current account is used. After the project is created, you can call GetProject to query the details or call ListProjects to list projects.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public CreateProjectResponse CreateProject(CreateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateProjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a project in a specified workspace and returns the project ID. If WorkspaceId is not specified, the default workspace of the current account is used. After the project is created, you can call GetProject to query the details or call ListProjects to list projects.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public async Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateProjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a storyboard and saves it to the database. A storyboard serves as a container for the entire video production workflow, storing basic information such as the type, name, resolution, aspect ratio, style, and description, along with material lists, shot lists, and status nodes for script generation and final video synthesis. Upon successful creation, a storyboard ID is returned as the unique credential for all subsequent operations, including script generation, shot generation, synthesis, and querying.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStoryboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateStoryboardResponse
        /// </returns>
        public CreateStoryboardResponse CreateStoryboardWithOptions(CreateStoryboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomParams))
            {
                query["CustomParams"] = request.CustomParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["Language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptType))
            {
                query["ScriptType"] = request.ScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptUrl))
            {
                query["ScriptUrl"] = request.ScriptUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardType))
            {
                query["StoryboardType"] = request.StoryboardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Style))
            {
                query["Style"] = request.Style;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VideoModel))
            {
                query["VideoModel"] = request.VideoModel;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateStoryboard",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateStoryboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a storyboard and saves it to the database. A storyboard serves as a container for the entire video production workflow, storing basic information such as the type, name, resolution, aspect ratio, style, and description, along with material lists, shot lists, and status nodes for script generation and final video synthesis. Upon successful creation, a storyboard ID is returned as the unique credential for all subsequent operations, including script generation, shot generation, synthesis, and querying.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStoryboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateStoryboardResponse
        /// </returns>
        public async Task<CreateStoryboardResponse> CreateStoryboardWithOptionsAsync(CreateStoryboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomParams))
            {
                query["CustomParams"] = request.CustomParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["Language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptType))
            {
                query["ScriptType"] = request.ScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptUrl))
            {
                query["ScriptUrl"] = request.ScriptUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardType))
            {
                query["StoryboardType"] = request.StoryboardType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Style))
            {
                query["Style"] = request.Style;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VideoModel))
            {
                query["VideoModel"] = request.VideoModel;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateStoryboard",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateStoryboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a storyboard and saves it to the database. A storyboard serves as a container for the entire video production workflow, storing basic information such as the type, name, resolution, aspect ratio, style, and description, along with material lists, shot lists, and status nodes for script generation and final video synthesis. Upon successful creation, a storyboard ID is returned as the unique credential for all subsequent operations, including script generation, shot generation, synthesis, and querying.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStoryboardRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateStoryboardResponse
        /// </returns>
        public CreateStoryboardResponse CreateStoryboard(CreateStoryboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateStoryboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a storyboard and saves it to the database. A storyboard serves as a container for the entire video production workflow, storing basic information such as the type, name, resolution, aspect ratio, style, and description, along with material lists, shot lists, and status nodes for script generation and final video synthesis. Upon successful creation, a storyboard ID is returned as the unique credential for all subsequent operations, including script generation, shot generation, synthesis, and querying.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateStoryboardRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateStoryboardResponse
        /// </returns>
        public async Task<CreateStoryboardResponse> CreateStoryboardAsync(CreateStoryboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateStoryboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or overwrites a media asset for upload and retrieves upload credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports two modes: creating a new media asset and overwriting an existing one.</description></item>
        /// <item><description>When creating a new media asset, the FileInfo and MediaMetaData parameters are required.</description></item>
        /// <item><description>When overwriting an existing media asset, set Overwrite to true and provide MediaId.</description></item>
        /// <item><description>You can specify the credential type by using CredentialType. The default value is STS_TOKEN.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadMediaResponse
        /// </returns>
        public CreateUploadMediaResponse CreateUploadMediaWithOptions(CreateUploadMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                query["CredentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityId))
            {
                query["EntityId"] = request.EntityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileInfo))
            {
                query["FileInfo"] = request.FileInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMetaData))
            {
                query["MediaMetaData"] = request.MediaMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Overwrite))
            {
                query["Overwrite"] = request.Overwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageLocation))
            {
                query["StorageLocation"] = request.StorageLocation;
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
                Action = "CreateUploadMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUploadMediaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or overwrites a media asset for upload and retrieves upload credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports two modes: creating a new media asset and overwriting an existing one.</description></item>
        /// <item><description>When creating a new media asset, the FileInfo and MediaMetaData parameters are required.</description></item>
        /// <item><description>When overwriting an existing media asset, set Overwrite to true and provide MediaId.</description></item>
        /// <item><description>You can specify the credential type by using CredentialType. The default value is STS_TOKEN.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadMediaResponse
        /// </returns>
        public async Task<CreateUploadMediaResponse> CreateUploadMediaWithOptionsAsync(CreateUploadMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                query["CredentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityId))
            {
                query["EntityId"] = request.EntityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileInfo))
            {
                query["FileInfo"] = request.FileInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaMetaData))
            {
                query["MediaMetaData"] = request.MediaMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Overwrite))
            {
                query["Overwrite"] = request.Overwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageLocation))
            {
                query["StorageLocation"] = request.StorageLocation;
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
                Action = "CreateUploadMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUploadMediaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or overwrites a media asset for upload and retrieves upload credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports two modes: creating a new media asset and overwriting an existing one.</description></item>
        /// <item><description>When creating a new media asset, the FileInfo and MediaMetaData parameters are required.</description></item>
        /// <item><description>When overwriting an existing media asset, set Overwrite to true and provide MediaId.</description></item>
        /// <item><description>You can specify the credential type by using CredentialType. The default value is STS_TOKEN.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadMediaResponse
        /// </returns>
        public CreateUploadMediaResponse CreateUploadMedia(CreateUploadMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateUploadMediaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates or overwrites a media asset for upload and retrieves upload credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation supports two modes: creating a new media asset and overwriting an existing one.</description></item>
        /// <item><description>When creating a new media asset, the FileInfo and MediaMetaData parameters are required.</description></item>
        /// <item><description>When overwriting an existing media asset, set Overwrite to true and provide MediaId.</description></item>
        /// <item><description>You can specify the credential type by using CredentialType. The default value is STS_TOKEN.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUploadMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUploadMediaResponse
        /// </returns>
        public async Task<CreateUploadMediaResponse> CreateUploadMediaAsync(CreateUploadMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateUploadMediaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a studio.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a studio and triggers the automatic creation of a default project for the studio. Returns the WorkspaceId and the ProjectId of the default project. You can use the ProjectId directly without creating the default project again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public CreateWorkspaceResponse CreateWorkspaceWithOptions(CreateWorkspaceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserCountLimit))
            {
                query["UserCountLimit"] = request.UserCountLimit;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-07-07",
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
        /// <para>Creates a studio.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a studio and triggers the automatic creation of a default project for the studio. Returns the WorkspaceId and the ProjectId of the default project. You can use the ProjectId directly without creating the default project again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public async Task<CreateWorkspaceResponse> CreateWorkspaceWithOptionsAsync(CreateWorkspaceRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserCountLimit))
            {
                query["UserCountLimit"] = request.UserCountLimit;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-07-07",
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
        /// <para>Creates a studio.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a studio and triggers the automatic creation of a default project for the studio. Returns the WorkspaceId and the ProjectId of the default project. You can use the ProjectId directly without creating the default project again.</para>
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
        /// <para>Creates a studio.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a studio and triggers the automatic creation of a default project for the studio. Returns the WorkspaceId and the ProjectId of the default project. You can use the ProjectId directly without creating the default project again.</para>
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
        /// <para>Deletes a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation also deletes its subcategories, including level-2 and level-3 subcategories. Proceed with caution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAssetCategoryResponse
        /// </returns>
        public DeleteAssetCategoryResponse DeleteAssetCategoryWithOptions(DeleteAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAssetCategoryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation also deletes its subcategories, including level-2 and level-3 subcategories. Proceed with caution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAssetCategoryResponse
        /// </returns>
        public async Task<DeleteAssetCategoryResponse> DeleteAssetCategoryWithOptionsAsync(DeleteAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAssetCategoryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation also deletes its subcategories, including level-2 and level-3 subcategories. Proceed with caution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAssetCategoryResponse
        /// </returns>
        public DeleteAssetCategoryResponse DeleteAssetCategory(DeleteAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteAssetCategoryWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation also deletes its subcategories, including level-2 and level-3 subcategories. Proceed with caution.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAssetCategoryResponse
        /// </returns>
        public async Task<DeleteAssetCategoryResponse> DeleteAssetCategoryAsync(DeleteAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteAssetCategoryWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteInfiniteCanvasResponse
        /// </returns>
        public DeleteInfiniteCanvasResponse DeleteInfiniteCanvasWithOptions(DeleteInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteInfiniteCanvasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteInfiniteCanvasResponse
        /// </returns>
        public async Task<DeleteInfiniteCanvasResponse> DeleteInfiniteCanvasWithOptionsAsync(DeleteInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteInfiniteCanvasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteInfiniteCanvasResponse
        /// </returns>
        public DeleteInfiniteCanvasResponse DeleteInfiniteCanvas(DeleteInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteInfiniteCanvasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteInfiniteCanvasResponse
        /// </returns>
        public async Task<DeleteInfiniteCanvasResponse> DeleteInfiniteCanvasAsync(DeleteInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteInfiniteCanvasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes media asset information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteMediasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMediasResponse
        /// </returns>
        public DeleteMediasResponse DeleteMediasWithOptions(DeleteMediasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletePhysicalFiles))
            {
                query["DeletePhysicalFiles"] = request.DeletePhysicalFiles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURLs))
            {
                query["InputURLs"] = request.InputURLs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIds))
            {
                query["MediaIds"] = request.MediaIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMedias",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMediasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes media asset information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteMediasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMediasResponse
        /// </returns>
        public async Task<DeleteMediasResponse> DeleteMediasWithOptionsAsync(DeleteMediasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletePhysicalFiles))
            {
                query["DeletePhysicalFiles"] = request.DeletePhysicalFiles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURLs))
            {
                query["InputURLs"] = request.InputURLs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaIds))
            {
                query["MediaIds"] = request.MediaIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMedias",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMediasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes media asset information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteMediasRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteMediasResponse
        /// </returns>
        public DeleteMediasResponse DeleteMedias(DeleteMediasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteMediasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes media asset information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteMediasRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteMediasResponse
        /// </returns>
        public async Task<DeleteMediasResponse> DeleteMediasAsync(DeleteMediasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteMediasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project by ProjectId. The caller must have project management permissions.
        /// Default projects cannot be deleted. If you attempt to delete a default project, DefaultProductionNotSupported is returned. This operation marks the project as deleted and does not physically delete all assets in the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public DeleteProjectResponse DeleteProjectWithOptions(DeleteProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project by ProjectId. The caller must have project management permissions.
        /// Default projects cannot be deleted. If you attempt to delete a default project, DefaultProductionNotSupported is returned. This operation marks the project as deleted and does not physically delete all assets in the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public async Task<DeleteProjectResponse> DeleteProjectWithOptionsAsync(DeleteProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project by ProjectId. The caller must have project management permissions.
        /// Default projects cannot be deleted. If you attempt to delete a default project, DefaultProductionNotSupported is returned. This operation marks the project as deleted and does not physically delete all assets in the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public DeleteProjectResponse DeleteProject(DeleteProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteProjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a project by ProjectId. The caller must have project management permissions.
        /// Default projects cannot be deleted. If you attempt to delete a default project, DefaultProductionNotSupported is returned. This operation marks the project as deleted and does not physically delete all assets in the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public async Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteProjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the logon token for an enterprise account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice:  The AI generation-related API operations in the current 2026-03-19 API version will be retired soon. Upgrade to the 2026-07-07 API version.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateYikeLoginTokenRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateYikeLoginTokenResponse
        /// </returns>
        public GenerateYikeLoginTokenResponse GenerateYikeLoginTokenWithOptions(GenerateYikeLoginTokenRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateProduction))
            {
                query["AutoCreateProduction"] = request.AutoCreateProduction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expires))
            {
                query["Expires"] = request.Expires;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NickName))
            {
                query["NickName"] = request.NickName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionAuth))
            {
                query["ProductionAuth"] = request.ProductionAuth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubUserCredit))
            {
                query["SubUserCredit"] = request.SubUserCredit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tenant))
            {
                query["Tenant"] = request.Tenant;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserName))
            {
                query["UserName"] = request.UserName;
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
                Action = "GenerateYikeLoginToken",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateYikeLoginTokenResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the logon token for an enterprise account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice:  The AI generation-related API operations in the current 2026-03-19 API version will be retired soon. Upgrade to the 2026-07-07 API version.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateYikeLoginTokenRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateYikeLoginTokenResponse
        /// </returns>
        public async Task<GenerateYikeLoginTokenResponse> GenerateYikeLoginTokenWithOptionsAsync(GenerateYikeLoginTokenRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateProduction))
            {
                query["AutoCreateProduction"] = request.AutoCreateProduction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expires))
            {
                query["Expires"] = request.Expires;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NickName))
            {
                query["NickName"] = request.NickName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionAuth))
            {
                query["ProductionAuth"] = request.ProductionAuth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubUserCredit))
            {
                query["SubUserCredit"] = request.SubUserCredit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tenant))
            {
                query["Tenant"] = request.Tenant;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserName))
            {
                query["UserName"] = request.UserName;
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
                Action = "GenerateYikeLoginToken",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateYikeLoginTokenResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the logon token for an enterprise account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice:  The AI generation-related API operations in the current 2026-03-19 API version will be retired soon. Upgrade to the 2026-07-07 API version.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateYikeLoginTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateYikeLoginTokenResponse
        /// </returns>
        public GenerateYikeLoginTokenResponse GenerateYikeLoginToken(GenerateYikeLoginTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GenerateYikeLoginTokenWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the logon token for an enterprise account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice:  The AI generation-related API operations in the current 2026-03-19 API version will be retired soon. Upgrade to the 2026-07-07 API version.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateYikeLoginTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateYikeLoginTokenResponse
        /// </returns>
        public async Task<GenerateYikeLoginTokenResponse> GenerateYikeLoginTokenAsync(GenerateYikeLoginTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GenerateYikeLoginTokenWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an intelligent workflow task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAIAppJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAIAppJobResponse
        /// </returns>
        public GetAIAppJobResponse GetAIAppJobWithOptions(GetAIAppJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OnlyOutputs))
            {
                query["OnlyOutputs"] = request.OnlyOutputs;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAIAppJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAIAppJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an intelligent workflow task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAIAppJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAIAppJobResponse
        /// </returns>
        public async Task<GetAIAppJobResponse> GetAIAppJobWithOptionsAsync(GetAIAppJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OnlyOutputs))
            {
                query["OnlyOutputs"] = request.OnlyOutputs;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAIAppJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAIAppJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an intelligent workflow task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAIAppJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAIAppJobResponse
        /// </returns>
        public GetAIAppJobResponse GetAIAppJob(GetAIAppJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAIAppJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves an intelligent workflow task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAIAppJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAIAppJobResponse
        /// </returns>
        public async Task<GetAIAppJobResponse> GetAIAppJobAsync(GetAIAppJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAIAppJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an asynchronous task of the agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentJobResponse
        /// </returns>
        public GetAgentJobResponse GetAgentJobWithOptions(GetAgentJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an asynchronous task of the agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAgentJobResponse
        /// </returns>
        public async Task<GetAgentJobResponse> GetAgentJobWithOptionsAsync(GetAgentJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAgentJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAgentJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an asynchronous task of the agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentJobResponse
        /// </returns>
        public GetAgentJobResponse GetAgentJob(GetAgentJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAgentJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an asynchronous task of the agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAgentJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAgentJobResponse
        /// </returns>
        public async Task<GetAgentJobResponse> GetAgentJobAsync(GetAgentJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAgentJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified category and a list of its subcategories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAssetCategoryResponse
        /// </returns>
        public GetAssetCategoryResponse GetAssetCategoryWithOptions(GetAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAssetCategoryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified category and a list of its subcategories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAssetCategoryResponse
        /// </returns>
        public async Task<GetAssetCategoryResponse> GetAssetCategoryWithOptionsAsync(GetAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAssetCategoryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified category and a list of its subcategories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAssetCategoryResponse
        /// </returns>
        public GetAssetCategoryResponse GetAssetCategory(GetAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetAssetCategoryWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified category and a list of its subcategories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAssetCategoryResponse
        /// </returns>
        public async Task<GetAssetCategoryResponse> GetAssetCategoryAsync(GetAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetAssetCategoryWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetImageGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageGenerationJobResponse
        /// </returns>
        public GetImageGenerationJobResponse GetImageGenerationJobWithOptions(GetImageGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetImageGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetImageGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetImageGenerationJobResponse
        /// </returns>
        public async Task<GetImageGenerationJobResponse> GetImageGenerationJobWithOptionsAsync(GetImageGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetImageGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetImageGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetImageGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageGenerationJobResponse
        /// </returns>
        public GetImageGenerationJobResponse GetImageGenerationJob(GetImageGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetImageGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetImageGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetImageGenerationJobResponse
        /// </returns>
        public async Task<GetImageGenerationJobResponse> GetImageGenerationJobAsync(GetImageGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetImageGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetInfiniteCanvasResponse
        /// </returns>
        public GetInfiniteCanvasResponse GetInfiniteCanvasWithOptions(GetInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetInfiniteCanvasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetInfiniteCanvasResponse
        /// </returns>
        public async Task<GetInfiniteCanvasResponse> GetInfiniteCanvasWithOptionsAsync(GetInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetInfiniteCanvasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// GetInfiniteCanvasResponse
        /// </returns>
        public GetInfiniteCanvasResponse GetInfiniteCanvas(GetInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetInfiniteCanvasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// GetInfiniteCanvasResponse
        /// </returns>
        public async Task<GetInfiniteCanvasResponse> GetInfiniteCanvasAsync(GetInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetInfiniteCanvasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResponse
        /// </returns>
        public GetMediaResponse GetMediaWithOptions(GetMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthTimeout))
            {
                query["AuthTimeout"] = request.AuthTimeout;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceId))
            {
                query["ReferenceId"] = request.ReferenceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResponse
        /// </returns>
        public async Task<GetMediaResponse> GetMediaWithOptionsAsync(GetMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthTimeout))
            {
                query["AuthTimeout"] = request.AuthTimeout;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceId))
            {
                query["ReferenceId"] = request.ReferenceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResponse
        /// </returns>
        public GetMediaResponse GetMedia(GetMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetMediaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaResponse
        /// </returns>
        public async Task<GetMediaResponse> GetMediaAsync(GetMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetMediaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media content comprehension jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content comprehension jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaComprehensionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaComprehensionJobResponse
        /// </returns>
        public GetMediaComprehensionJobResponse GetMediaComprehensionJobWithOptions(GetMediaComprehensionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaComprehensionJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaComprehensionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media content comprehension jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content comprehension jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaComprehensionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMediaComprehensionJobResponse
        /// </returns>
        public async Task<GetMediaComprehensionJobResponse> GetMediaComprehensionJobWithOptionsAsync(GetMediaComprehensionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMediaComprehensionJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMediaComprehensionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media content comprehension jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content comprehension jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaComprehensionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaComprehensionJobResponse
        /// </returns>
        public GetMediaComprehensionJobResponse GetMediaComprehensionJob(GetMediaComprehensionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetMediaComprehensionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries media content comprehension jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content comprehension jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMediaComprehensionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMediaComprehensionJobResponse
        /// </returns>
        public async Task<GetMediaComprehensionJobResponse> GetMediaComprehensionJobAsync(GetMediaComprehensionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetMediaComprehensionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an intelligent video montage task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The IDs in the examples are masked. When querying, use the complete JobId returned when the task is submitted. Do not pass example values that contain <c>****</c>. Pass the JobId returned by SubmitMontageJob to query the task progress and delivery results. Query the task every 5 to 10 seconds until the task succeeds or fails.</para>
        /// <h3>Determine task status</h3>
        /// <list type="bullet">
        /// <item><description>When MontageJob.Status is Queued or Running, the task is queued or running. You can check the current stage through MontageJob.Stage. ShotsScript indicates generating the shot script, MaterialSupplement indicates supplementing materials, EditAssemble indicates assembling the timeline and rendering based on the configuration, and Completed indicates completion.</description></item>
        /// <item><description>When Status is Succeeded, you can obtain the results. When Status is Failed, stop polling. When troubleshooting a failed task, keep the JobId, RequestId, and Stage.</description></item>
        /// </list>
        /// <h3>Obtain results</h3>
        /// <para>The following fields show examples of two delivery modes. The actual return depends on the configuration during submission.</para>
        /// <list type="bullet">
        /// <item><description>By default, a final video is generated. Parse MontageJob.ResultUrls from a JSON string into an array, and read the Url of each item to obtain the final video. MediaId indicates the media asset ID of the final video, and Duration indicates the duration of the final video in seconds.</description></item>
        /// <item><description>If you set Config.Assemble.RenderEnabled to false during submission, only the timeline is output. Parse MontageJob.Timelines from a JSON string into an array, and read TimelineId and DownloadURL.
        /// If the download URL expires, you can use the same JobId to query again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMontageJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMontageJobResponse
        /// </returns>
        public GetMontageJobResponse GetMontageJobWithOptions(GetMontageJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMontageJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMontageJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an intelligent video montage task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The IDs in the examples are masked. When querying, use the complete JobId returned when the task is submitted. Do not pass example values that contain <c>****</c>. Pass the JobId returned by SubmitMontageJob to query the task progress and delivery results. Query the task every 5 to 10 seconds until the task succeeds or fails.</para>
        /// <h3>Determine task status</h3>
        /// <list type="bullet">
        /// <item><description>When MontageJob.Status is Queued or Running, the task is queued or running. You can check the current stage through MontageJob.Stage. ShotsScript indicates generating the shot script, MaterialSupplement indicates supplementing materials, EditAssemble indicates assembling the timeline and rendering based on the configuration, and Completed indicates completion.</description></item>
        /// <item><description>When Status is Succeeded, you can obtain the results. When Status is Failed, stop polling. When troubleshooting a failed task, keep the JobId, RequestId, and Stage.</description></item>
        /// </list>
        /// <h3>Obtain results</h3>
        /// <para>The following fields show examples of two delivery modes. The actual return depends on the configuration during submission.</para>
        /// <list type="bullet">
        /// <item><description>By default, a final video is generated. Parse MontageJob.ResultUrls from a JSON string into an array, and read the Url of each item to obtain the final video. MediaId indicates the media asset ID of the final video, and Duration indicates the duration of the final video in seconds.</description></item>
        /// <item><description>If you set Config.Assemble.RenderEnabled to false during submission, only the timeline is output. Parse MontageJob.Timelines from a JSON string into an array, and read TimelineId and DownloadURL.
        /// If the download URL expires, you can use the same JobId to query again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMontageJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMontageJobResponse
        /// </returns>
        public async Task<GetMontageJobResponse> GetMontageJobWithOptionsAsync(GetMontageJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMontageJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMontageJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an intelligent video montage task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The IDs in the examples are masked. When querying, use the complete JobId returned when the task is submitted. Do not pass example values that contain <c>****</c>. Pass the JobId returned by SubmitMontageJob to query the task progress and delivery results. Query the task every 5 to 10 seconds until the task succeeds or fails.</para>
        /// <h3>Determine task status</h3>
        /// <list type="bullet">
        /// <item><description>When MontageJob.Status is Queued or Running, the task is queued or running. You can check the current stage through MontageJob.Stage. ShotsScript indicates generating the shot script, MaterialSupplement indicates supplementing materials, EditAssemble indicates assembling the timeline and rendering based on the configuration, and Completed indicates completion.</description></item>
        /// <item><description>When Status is Succeeded, you can obtain the results. When Status is Failed, stop polling. When troubleshooting a failed task, keep the JobId, RequestId, and Stage.</description></item>
        /// </list>
        /// <h3>Obtain results</h3>
        /// <para>The following fields show examples of two delivery modes. The actual return depends on the configuration during submission.</para>
        /// <list type="bullet">
        /// <item><description>By default, a final video is generated. Parse MontageJob.ResultUrls from a JSON string into an array, and read the Url of each item to obtain the final video. MediaId indicates the media asset ID of the final video, and Duration indicates the duration of the final video in seconds.</description></item>
        /// <item><description>If you set Config.Assemble.RenderEnabled to false during submission, only the timeline is output. Parse MontageJob.Timelines from a JSON string into an array, and read TimelineId and DownloadURL.
        /// If the download URL expires, you can use the same JobId to query again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMontageJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMontageJobResponse
        /// </returns>
        public GetMontageJobResponse GetMontageJob(GetMontageJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetMontageJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries an intelligent video montage task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The IDs in the examples are masked. When querying, use the complete JobId returned when the task is submitted. Do not pass example values that contain <c>****</c>. Pass the JobId returned by SubmitMontageJob to query the task progress and delivery results. Query the task every 5 to 10 seconds until the task succeeds or fails.</para>
        /// <h3>Determine task status</h3>
        /// <list type="bullet">
        /// <item><description>When MontageJob.Status is Queued or Running, the task is queued or running. You can check the current stage through MontageJob.Stage. ShotsScript indicates generating the shot script, MaterialSupplement indicates supplementing materials, EditAssemble indicates assembling the timeline and rendering based on the configuration, and Completed indicates completion.</description></item>
        /// <item><description>When Status is Succeeded, you can obtain the results. When Status is Failed, stop polling. When troubleshooting a failed task, keep the JobId, RequestId, and Stage.</description></item>
        /// </list>
        /// <h3>Obtain results</h3>
        /// <para>The following fields show examples of two delivery modes. The actual return depends on the configuration during submission.</para>
        /// <list type="bullet">
        /// <item><description>By default, a final video is generated. Parse MontageJob.ResultUrls from a JSON string into an array, and read the Url of each item to obtain the final video. MediaId indicates the media asset ID of the final video, and Duration indicates the duration of the final video in seconds.</description></item>
        /// <item><description>If you set Config.Assemble.RenderEnabled to false during submission, only the timeline is output. Parse MontageJob.Timelines from a JSON string into an array, and read TimelineId and DownloadURL.
        /// If the download URL expires, you can use the same JobId to query again.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetMontageJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMontageJobResponse
        /// </returns>
        public async Task<GetMontageJobResponse> GetMontageJobAsync(GetMontageJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetMontageJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the basic information of a project and the permissions of the current caller on the project based on the ProjectId. The project information is contained in the Project object of the response and does not include the list of project assets.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public GetProjectResponse GetProjectWithOptions(GetProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the basic information of a project and the permissions of the current caller on the project based on the ProjectId. The project information is contained in the Project object of the response and does not include the list of project assets.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public async Task<GetProjectResponse> GetProjectWithOptionsAsync(GetProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the basic information of a project and the permissions of the current caller on the project based on the ProjectId. The project information is contained in the Project object of the response and does not include the list of project assets.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public GetProjectResponse GetProject(GetProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetProjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the basic information of a project and the permissions of the current caller on the project based on the ProjectId. The project information is contained in the Project object of the response and does not include the list of project assets.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public async Task<GetProjectResponse> GetProjectAsync(GetProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetProjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the complete JSON of a storyboard, including the latest generation status (init, generating, completed, or failed) of each node such as materials, shots, final video composition, and script generation, as well as the exact echo of the UserData provided during creation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardResponse
        /// </returns>
        public GetStoryboardResponse GetStoryboardWithOptions(GetStoryboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStoryboard",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStoryboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the complete JSON of a storyboard, including the latest generation status (init, generating, completed, or failed) of each node such as materials, shots, final video composition, and script generation, as well as the exact echo of the UserData provided during creation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardResponse
        /// </returns>
        public async Task<GetStoryboardResponse> GetStoryboardWithOptionsAsync(GetStoryboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStoryboard",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStoryboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the complete JSON of a storyboard, including the latest generation status (init, generating, completed, or failed) of each node such as materials, shots, final video composition, and script generation, as well as the exact echo of the UserData provided during creation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardResponse
        /// </returns>
        public GetStoryboardResponse GetStoryboard(GetStoryboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetStoryboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the complete JSON of a storyboard, including the latest generation status (init, generating, completed, or failed) of each node such as materials, shots, final video composition, and script generation, as well as the exact echo of the UserData provided during creation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardResponse
        /// </returns>
        public async Task<GetStoryboardResponse> GetStoryboardAsync(GetStoryboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetStoryboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of storyboard generation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardTaskStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardTaskStatusResponse
        /// </returns>
        public GetStoryboardTaskStatusResponse GetStoryboardTaskStatusWithOptions(GetStoryboardTaskStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStoryboardTaskStatus",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStoryboardTaskStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of storyboard generation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardTaskStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardTaskStatusResponse
        /// </returns>
        public async Task<GetStoryboardTaskStatusResponse> GetStoryboardTaskStatusWithOptionsAsync(GetStoryboardTaskStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStoryboardTaskStatus",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStoryboardTaskStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of storyboard generation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardTaskStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardTaskStatusResponse
        /// </returns>
        public GetStoryboardTaskStatusResponse GetStoryboardTaskStatus(GetStoryboardTaskStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetStoryboardTaskStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of storyboard generation tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStoryboardTaskStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStoryboardTaskStatusResponse
        /// </returns>
        public async Task<GetStoryboardTaskStatusResponse> GetStoryboardTaskStatusAsync(GetStoryboardTaskStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetStoryboardTaskStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a single task by using the JobId returned by the submit operation. When the Status is Finished, you can read the output media assets in Result. Executing indicates that the task is still running.
        /// This operation uses AppParams to return the task input parameters. The corresponding field name in the batch query operation is AppInputConfig. The output results are categorized into ImageResult, VideoResult, and AudioResult. Each category contains MediaId and OutputUrl.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCharacterReplaceJobResponse
        /// </returns>
        public GetVideoCharacterReplaceJobResponse GetVideoCharacterReplaceJobWithOptions(GetVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoCharacterReplaceJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a single task by using the JobId returned by the submit operation. When the Status is Finished, you can read the output media assets in Result. Executing indicates that the task is still running.
        /// This operation uses AppParams to return the task input parameters. The corresponding field name in the batch query operation is AppInputConfig. The output results are categorized into ImageResult, VideoResult, and AudioResult. Each category contains MediaId and OutputUrl.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<GetVideoCharacterReplaceJobResponse> GetVideoCharacterReplaceJobWithOptionsAsync(GetVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoCharacterReplaceJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a single task by using the JobId returned by the submit operation. When the Status is Finished, you can read the output media assets in Result. Executing indicates that the task is still running.
        /// This operation uses AppParams to return the task input parameters. The corresponding field name in the batch query operation is AppInputConfig. The output results are categorized into ImageResult, VideoResult, and AudioResult. Each category contains MediaId and OutputUrl.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCharacterReplaceJobResponse
        /// </returns>
        public GetVideoCharacterReplaceJobResponse GetVideoCharacterReplaceJob(GetVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoCharacterReplaceJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status and result of a single task by using the JobId returned by the submit operation. When the Status is Finished, you can read the output media assets in Result. Executing indicates that the task is still running.
        /// This operation uses AppParams to return the task input parameters. The corresponding field name in the batch query operation is AppInputConfig. The output results are categorized into ImageResult, VideoResult, and AudioResult. Each category contains MediaId and OutputUrl.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<GetVideoCharacterReplaceJobResponse> GetVideoCharacterReplaceJobAsync(GetVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoCharacterReplaceJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoCreativeGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCreativeGenerationJobResponse
        /// </returns>
        public GetVideoCreativeGenerationJobResponse GetVideoCreativeGenerationJobWithOptions(GetVideoCreativeGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoCreativeGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoCreativeGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoCreativeGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCreativeGenerationJobResponse
        /// </returns>
        public async Task<GetVideoCreativeGenerationJobResponse> GetVideoCreativeGenerationJobWithOptionsAsync(GetVideoCreativeGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoCreativeGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoCreativeGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoCreativeGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCreativeGenerationJobResponse
        /// </returns>
        public GetVideoCreativeGenerationJobResponse GetVideoCreativeGenerationJob(GetVideoCreativeGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoCreativeGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoCreativeGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoCreativeGenerationJobResponse
        /// </returns>
        public async Task<GetVideoCreativeGenerationJobResponse> GetVideoCreativeGenerationJobAsync(GetVideoCreativeGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoCreativeGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and video results of a video text removal job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video text removal job based on the <c>JobId</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoDetextJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoDetextJobResponse
        /// </returns>
        public GetVideoDetextJobResponse GetVideoDetextJobWithOptions(GetVideoDetextJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoDetextJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoDetextJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and video results of a video text removal job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video text removal job based on the <c>JobId</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoDetextJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoDetextJobResponse
        /// </returns>
        public async Task<GetVideoDetextJobResponse> GetVideoDetextJobWithOptionsAsync(GetVideoDetextJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoDetextJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoDetextJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and video results of a video text removal job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video text removal job based on the <c>JobId</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoDetextJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoDetextJobResponse
        /// </returns>
        public GetVideoDetextJobResponse GetVideoDetextJob(GetVideoDetextJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoDetextJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and video results of a video text removal job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video text removal job based on the <c>JobId</c>.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoDetextJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoDetextJobResponse
        /// </returns>
        public async Task<GetVideoDetextJobResponse> GetVideoDetextJobAsync(GetVideoDetextJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoDetextJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoEnhanceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoEnhanceJobResponse
        /// </returns>
        public GetVideoEnhanceJobResponse GetVideoEnhanceJobWithOptions(GetVideoEnhanceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoEnhanceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoEnhanceJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoEnhanceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoEnhanceJobResponse
        /// </returns>
        public async Task<GetVideoEnhanceJobResponse> GetVideoEnhanceJobWithOptionsAsync(GetVideoEnhanceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoEnhanceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoEnhanceJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoEnhanceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoEnhanceJobResponse
        /// </returns>
        public GetVideoEnhanceJobResponse GetVideoEnhanceJob(GetVideoEnhanceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoEnhanceJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoEnhanceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoEnhanceJobResponse
        /// </returns>
        public async Task<GetVideoEnhanceJobResponse> GetVideoEnhanceJobAsync(GetVideoEnhanceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoEnhanceJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoGenerationJobResponse
        /// </returns>
        public GetVideoGenerationJobResponse GetVideoGenerationJobWithOptions(GetVideoGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoGenerationJobResponse
        /// </returns>
        public async Task<GetVideoGenerationJobResponse> GetVideoGenerationJobWithOptionsAsync(GetVideoGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoGenerationJobResponse
        /// </returns>
        public GetVideoGenerationJobResponse GetVideoGenerationJob(GetVideoGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a video generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetVideoGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoGenerationJobResponse
        /// </returns>
        public async Task<GetVideoGenerationJobResponse> GetVideoGenerationJobAsync(GetVideoGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoRemakeRenderJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoRemakeRenderJobResponse
        /// </returns>
        public GetVideoRemakeRenderJobResponse GetVideoRemakeRenderJobWithOptions(GetVideoRemakeRenderJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoRemakeRenderJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoRemakeRenderJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoRemakeRenderJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoRemakeRenderJobResponse
        /// </returns>
        public async Task<GetVideoRemakeRenderJobResponse> GetVideoRemakeRenderJobWithOptionsAsync(GetVideoRemakeRenderJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoRemakeRenderJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoRemakeRenderJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoRemakeRenderJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoRemakeRenderJobResponse
        /// </returns>
        public GetVideoRemakeRenderJobResponse GetVideoRemakeRenderJob(GetVideoRemakeRenderJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoRemakeRenderJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries a viral video remake job by using the job ID returned by SubmitVideoRemakeRenderJob, and returns the job status, current stage, content comprehension result, creative script, and rendered video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoRemakeRenderJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoRemakeRenderJobResponse
        /// </returns>
        public async Task<GetVideoRemakeRenderJobResponse> GetVideoRemakeRenderJobAsync(GetVideoRemakeRenderJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoRemakeRenderJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and multilingual outputs of a video translation job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video translation job based on JobId.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTranslationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTranslationJobResponse
        /// </returns>
        public GetVideoTranslationJobResponse GetVideoTranslationJobWithOptions(GetVideoTranslationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoTranslationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoTranslationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and multilingual outputs of a video translation job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video translation job based on JobId.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTranslationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTranslationJobResponse
        /// </returns>
        public async Task<GetVideoTranslationJobResponse> GetVideoTranslationJobWithOptionsAsync(GetVideoTranslationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetVideoTranslationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetVideoTranslationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and multilingual outputs of a video translation job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video translation job based on JobId.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTranslationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTranslationJobResponse
        /// </returns>
        public GetVideoTranslationJobResponse GetVideoTranslationJob(GetVideoTranslationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetVideoTranslationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status, input parameters, and multilingual outputs of a video translation job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the status, input, parameters, and final results of a video translation job based on JobId.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetVideoTranslationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// GetVideoTranslationJobResponse
        /// </returns>
        public async Task<GetVideoTranslationJobResponse> GetVideoTranslationJobAsync(GetVideoTranslationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetVideoTranslationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the membership plan and credit information of the Yike main account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeAccountCreditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetYikeAccountCreditResponse
        /// </returns>
        public GetYikeAccountCreditResponse GetYikeAccountCreditWithOptions(GetYikeAccountCreditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetYikeAccountCredit",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetYikeAccountCreditResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the membership plan and credit information of the Yike main account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeAccountCreditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetYikeAccountCreditResponse
        /// </returns>
        public async Task<GetYikeAccountCreditResponse> GetYikeAccountCreditWithOptionsAsync(GetYikeAccountCreditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetYikeAccountCredit",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetYikeAccountCreditResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the membership plan and credit information of the Yike main account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeAccountCreditRequest
        /// </param>
        /// 
        /// <returns>
        /// GetYikeAccountCreditResponse
        /// </returns>
        public GetYikeAccountCreditResponse GetYikeAccountCredit(GetYikeAccountCreditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetYikeAccountCreditWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the membership plan and credit information of the Yike main account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeAccountCreditRequest
        /// </param>
        /// 
        /// <returns>
        /// GetYikeAccountCreditResponse
        /// </returns>
        public async Task<GetYikeAccountCreditResponse> GetYikeAccountCreditAsync(GetYikeAccountCreditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetYikeAccountCreditWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the actual credits consumed by a task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeJobCreditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetYikeJobCreditResponse
        /// </returns>
        public GetYikeJobCreditResponse GetYikeJobCreditWithOptions(GetYikeJobCreditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetYikeJobCredit",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetYikeJobCreditResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the actual credits consumed by a task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeJobCreditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetYikeJobCreditResponse
        /// </returns>
        public async Task<GetYikeJobCreditResponse> GetYikeJobCreditWithOptionsAsync(GetYikeJobCreditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                body["JobId"] = request.JobId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetYikeJobCredit",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetYikeJobCreditResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the actual credits consumed by a task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeJobCreditRequest
        /// </param>
        /// 
        /// <returns>
        /// GetYikeJobCreditResponse
        /// </returns>
        public GetYikeJobCreditResponse GetYikeJobCredit(GetYikeJobCreditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetYikeJobCreditWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the actual credits consumed by a task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetYikeJobCreditRequest
        /// </param>
        /// 
        /// <returns>
        /// GetYikeJobCreditResponse
        /// </returns>
        public async Task<GetYikeJobCreditResponse> GetYikeJobCreditAsync(GetYikeJobCreditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetYikeJobCreditWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Imports media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ImportMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ImportMediaResponse
        /// </returns>
        public ImportMediaResponse ImportMediaWithOptions(ImportMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverURL))
            {
                query["CoverURL"] = request.CoverURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DynamicMetaData))
            {
                query["DynamicMetaData"] = request.DynamicMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityId))
            {
                query["EntityId"] = request.EntityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImportSource))
            {
                query["ImportSource"] = request.ImportSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaTags))
            {
                query["MediaTags"] = request.MediaTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaType))
            {
                query["MediaType"] = request.MediaType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Overwrite))
            {
                query["Overwrite"] = request.Overwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceId))
            {
                query["ReferenceId"] = request.ReferenceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegisterConfig))
            {
                query["RegisterConfig"] = request.RegisterConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeAssetConfig))
            {
                query["YikeAssetConfig"] = request.YikeAssetConfig;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ImportMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ImportMediaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Imports media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ImportMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ImportMediaResponse
        /// </returns>
        public async Task<ImportMediaResponse> ImportMediaWithOptionsAsync(ImportMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverURL))
            {
                query["CoverURL"] = request.CoverURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DynamicMetaData))
            {
                query["DynamicMetaData"] = request.DynamicMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityId))
            {
                query["EntityId"] = request.EntityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ImportSource))
            {
                query["ImportSource"] = request.ImportSource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaTags))
            {
                query["MediaTags"] = request.MediaTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaType))
            {
                query["MediaType"] = request.MediaType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Overwrite))
            {
                query["Overwrite"] = request.Overwrite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReferenceId))
            {
                query["ReferenceId"] = request.ReferenceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegisterConfig))
            {
                query["RegisterConfig"] = request.RegisterConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YikeAssetConfig))
            {
                query["YikeAssetConfig"] = request.YikeAssetConfig;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ImportMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ImportMediaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Imports media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ImportMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// ImportMediaResponse
        /// </returns>
        public ImportMediaResponse ImportMedia(ImportMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ImportMediaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Imports media assets.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ImportMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// ImportMediaResponse
        /// </returns>
        public async Task<ImportMediaResponse> ImportMediaAsync(ImportMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ImportMediaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a paginated list of categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAssetCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAssetCategoriesResponse
        /// </returns>
        public ListAssetCategoriesResponse ListAssetCategoriesWithOptions(ListAssetCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAssetCategories",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAssetCategoriesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a paginated list of categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAssetCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAssetCategoriesResponse
        /// </returns>
        public async Task<ListAssetCategoriesResponse> ListAssetCategoriesWithOptionsAsync(ListAssetCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAssetCategories",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAssetCategoriesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a paginated list of categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAssetCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAssetCategoriesResponse
        /// </returns>
        public ListAssetCategoriesResponse ListAssetCategories(ListAssetCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListAssetCategoriesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a paginated list of categories.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAssetCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAssetCategoriesResponse
        /// </returns>
        public async Task<ListAssetCategoriesResponse> ListAssetCategoriesAsync(ListAssetCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListAssetCategoriesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of infinite canvases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInfiniteCanvasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListInfiniteCanvasesResponse
        /// </returns>
        public ListInfiniteCanvasesResponse ListInfiniteCanvasesWithOptions(ListInfiniteCanvasesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["SortOrder"] = request.SortOrder;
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
                Action = "ListInfiniteCanvases",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListInfiniteCanvasesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of infinite canvases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInfiniteCanvasesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListInfiniteCanvasesResponse
        /// </returns>
        public async Task<ListInfiniteCanvasesResponse> ListInfiniteCanvasesWithOptionsAsync(ListInfiniteCanvasesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["Keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["SortOrder"] = request.SortOrder;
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
                Action = "ListInfiniteCanvases",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListInfiniteCanvasesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of infinite canvases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInfiniteCanvasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListInfiniteCanvasesResponse
        /// </returns>
        public ListInfiniteCanvasesResponse ListInfiniteCanvases(ListInfiniteCanvasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListInfiniteCanvasesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of infinite canvases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This operation queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInfiniteCanvasesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListInfiniteCanvasesResponse
        /// </returns>
        public async Task<ListInfiniteCanvasesResponse> ListInfiniteCanvasesAsync(ListInfiniteCanvasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListInfiniteCanvasesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the media folders in a specified project. Pagination is supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation retrieves all media folders in a specified project (<c>ProductionId</c>). Pagination is supported by using the <c>PageNo</c> and <c>PageSize</c> parameters.</description></item>
        /// <item><description>If <c>ProductionId</c> is not provided, the default project of the current account is used.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMediaFoldersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMediaFoldersResponse
        /// </returns>
        public ListMediaFoldersResponse ListMediaFoldersWithOptions(ListMediaFoldersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMediaFolders",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMediaFoldersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the media folders in a specified project. Pagination is supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation retrieves all media folders in a specified project (<c>ProductionId</c>). Pagination is supported by using the <c>PageNo</c> and <c>PageSize</c> parameters.</description></item>
        /// <item><description>If <c>ProductionId</c> is not provided, the default project of the current account is used.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMediaFoldersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMediaFoldersResponse
        /// </returns>
        public async Task<ListMediaFoldersResponse> ListMediaFoldersWithOptionsAsync(ListMediaFoldersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductionId))
            {
                query["ProductionId"] = request.ProductionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMediaFolders",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMediaFoldersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the media folders in a specified project. Pagination is supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation retrieves all media folders in a specified project (<c>ProductionId</c>). Pagination is supported by using the <c>PageNo</c> and <c>PageSize</c> parameters.</description></item>
        /// <item><description>If <c>ProductionId</c> is not provided, the default project of the current account is used.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMediaFoldersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMediaFoldersResponse
        /// </returns>
        public ListMediaFoldersResponse ListMediaFolders(ListMediaFoldersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListMediaFoldersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the media folders in a specified project. Pagination is supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation retrieves all media folders in a specified project (<c>ProductionId</c>). Pagination is supported by using the <c>PageNo</c> and <c>PageSize</c> parameters.</description></item>
        /// <item><description>If <c>ProductionId</c> is not provided, the default project of the current account is used.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMediaFoldersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMediaFoldersResponse
        /// </returns>
        public async Task<ListMediaFoldersResponse> ListMediaFoldersAsync(ListMediaFoldersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListMediaFoldersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of projects accessible to the current caller. You can use WorkspaceId to filter projects by workspace. For pagination, specify both PageNo and PageSize as positive integers starting from 1. If valid values are not provided for both parameters, the query defaults to page 1 with 10 entries per page. The response includes ProjectList but does not include TotalCount. MaxResults and NextToken are retained for backward compatibility and are not used for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public ListProjectsResponse ListProjectsWithOptions(ListProjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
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
                Action = "ListProjects",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of projects accessible to the current caller. You can use WorkspaceId to filter projects by workspace. For pagination, specify both PageNo and PageSize as positive integers starting from 1. If valid values are not provided for both parameters, the query defaults to page 1 with 10 entries per page. The response includes ProjectList but does not include TotalCount. MaxResults and NextToken are retained for backward compatibility and are not used for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public async Task<ListProjectsResponse> ListProjectsWithOptionsAsync(ListProjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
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
                Action = "ListProjects",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of projects accessible to the current caller. You can use WorkspaceId to filter projects by workspace. For pagination, specify both PageNo and PageSize as positive integers starting from 1. If valid values are not provided for both parameters, the query defaults to page 1 with 10 entries per page. The response includes ProjectList but does not include TotalCount. MaxResults and NextToken are retained for backward compatibility and are not used for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public ListProjectsResponse ListProjects(ListProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListProjectsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of projects.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of projects accessible to the current caller. You can use WorkspaceId to filter projects by workspace. For pagination, specify both PageNo and PageSize as positive integers starting from 1. If valid values are not provided for both parameters, the query defaults to page 1 with 10 entries per page. The response includes ProjectList but does not include TotalCount. MaxResults and NextToken are retained for backward compatibility and are not used for pagination.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public async Task<ListProjectsResponse> ListProjectsAsync(ListProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListProjectsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of workspaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of workspaces accessible to the current caller. You can use PageNo and PageSize to paginate the results. The default page number is 1, and the default page size is 10. The response includes WorkspaceList and TotalCount. The ID of the default project for a workspace is returned in the DefaultProjectId field.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-07-07",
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
        /// <para>Queries a list of workspaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of workspaces accessible to the current caller. You can use PageNo and PageSize to paginate the results. The default page number is 1, and the default page size is 10. The response includes WorkspaceList and TotalCount. The ID of the default project for a workspace is returned in the DefaultProjectId field.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-07-07",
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
        /// <para>Queries a list of workspaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of workspaces accessible to the current caller. You can use PageNo and PageSize to paginate the results. The default page number is 1, and the default page size is 10. The response includes WorkspaceList and TotalCount. The ID of the default project for a workspace is returned in the DefaultProjectId field.</para>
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
        /// <para>Queries a list of workspaces.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of workspaces accessible to the current caller. You can use PageNo and PageSize to paginate the results. The default page number is 1, and the default page size is 10. The response includes WorkspaceList and TotalCount. The ID of the default project for a workspace is returned in the DefaultProjectId field.</para>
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
        /// <para>Pre-validates a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before submitting a task, validates the input materials for a specified application. AppParams is a JSON-serialized string. The field names must match the input definition of the application corresponding to the AppId. Image, audio, and video materials must match the input types and be accessible.
        /// If Status is Success, the validation passes and Result is an empty array. If Status is Failed, Result returns the failed parameter keys and error codes for each item. This operation does not create a task. After the validation passes, call SubmitVideoCharacterReplaceJob to submit the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PrecheckVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PrecheckVideoCharacterReplaceJobResponse
        /// </returns>
        public PrecheckVideoCharacterReplaceJobResponse PrecheckVideoCharacterReplaceJobWithOptions(PrecheckVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppParams))
            {
                query["AppParams"] = request.AppParams;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PrecheckVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PrecheckVideoCharacterReplaceJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pre-validates a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before submitting a task, validates the input materials for a specified application. AppParams is a JSON-serialized string. The field names must match the input definition of the application corresponding to the AppId. Image, audio, and video materials must match the input types and be accessible.
        /// If Status is Success, the validation passes and Result is an empty array. If Status is Failed, Result returns the failed parameter keys and error codes for each item. This operation does not create a task. After the validation passes, call SubmitVideoCharacterReplaceJob to submit the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PrecheckVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PrecheckVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<PrecheckVideoCharacterReplaceJobResponse> PrecheckVideoCharacterReplaceJobWithOptionsAsync(PrecheckVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppParams))
            {
                query["AppParams"] = request.AppParams;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PrecheckVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PrecheckVideoCharacterReplaceJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pre-validates a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before submitting a task, validates the input materials for a specified application. AppParams is a JSON-serialized string. The field names must match the input definition of the application corresponding to the AppId. Image, audio, and video materials must match the input types and be accessible.
        /// If Status is Success, the validation passes and Result is an empty array. If Status is Failed, Result returns the failed parameter keys and error codes for each item. This operation does not create a task. After the validation passes, call SubmitVideoCharacterReplaceJob to submit the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PrecheckVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// PrecheckVideoCharacterReplaceJobResponse
        /// </returns>
        public PrecheckVideoCharacterReplaceJobResponse PrecheckVideoCharacterReplaceJob(PrecheckVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return PrecheckVideoCharacterReplaceJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pre-validates a video character replacement task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before submitting a task, validates the input materials for a specified application. AppParams is a JSON-serialized string. The field names must match the input definition of the application corresponding to the AppId. Image, audio, and video materials must match the input types and be accessible.
        /// If Status is Success, the validation passes and Result is an empty array. If Status is Failed, Result returns the failed parameter keys and error codes for each item. This operation does not create a task. After the validation passes, call SubmitVideoCharacterReplaceJob to submit the task.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PrecheckVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// PrecheckVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<PrecheckVideoCharacterReplaceJobResponse> PrecheckVideoCharacterReplaceJobAsync(PrecheckVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await PrecheckVideoCharacterReplaceJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves media asset information that matches the specified parameters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SearchMediaResponse
        /// </returns>
        public SearchMediaResponse SearchMediaWithOptions(SearchMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Match))
            {
                query["Match"] = request.Match;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScrollToken))
            {
                query["ScrollToken"] = request.ScrollToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SearchMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SearchMediaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves media asset information that matches the specified parameters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SearchMediaResponse
        /// </returns>
        public async Task<SearchMediaResponse> SearchMediaWithOptionsAsync(SearchMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsPublicAsset))
            {
                query["IsPublicAsset"] = request.IsPublicAsset;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Match))
            {
                query["Match"] = request.Match;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScrollToken))
            {
                query["ScrollToken"] = request.ScrollToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SearchMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SearchMediaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves media asset information that matches the specified parameters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// SearchMediaResponse
        /// </returns>
        public SearchMediaResponse SearchMedia(SearchMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SearchMediaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves media asset information that matches the specified parameters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SearchMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// SearchMediaResponse
        /// </returns>
        public async Task<SearchMediaResponse> SearchMediaAsync(SearchMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SearchMediaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts an AI application task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAIAppJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAIAppJobResponse
        /// </returns>
        public SubmitAIAppJobResponse SubmitAIAppJobWithOptions(SubmitAIAppJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppVersion))
            {
                query["AppVersion"] = request.AppVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Inputs))
            {
                body["Inputs"] = request.Inputs;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitAIAppJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAIAppJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts an AI application task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAIAppJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAIAppJobResponse
        /// </returns>
        public async Task<SubmitAIAppJobResponse> SubmitAIAppJobWithOptionsAsync(SubmitAIAppJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppVersion))
            {
                query["AppVersion"] = request.AppVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Inputs))
            {
                body["Inputs"] = request.Inputs;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitAIAppJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAIAppJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts an AI application task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAIAppJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAIAppJobResponse
        /// </returns>
        public SubmitAIAppJobResponse SubmitAIAppJob(SubmitAIAppJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitAIAppJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts an AI application task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAIAppJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAIAppJobResponse
        /// </returns>
        public async Task<SubmitAIAppJobResponse> SubmitAIAppJobAsync(SubmitAIAppJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitAIAppJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous task for an agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAgentJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAgentJobResponse
        /// </returns>
        public SubmitAgentJobResponse SubmitAgentJobWithOptions(SubmitAgentJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NotifyUrl))
            {
                query["NotifyUrl"] = request.NotifyUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skill))
            {
                query["Skill"] = request.Skill;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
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
                Action = "SubmitAgentJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAgentJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous task for an agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAgentJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitAgentJobResponse
        /// </returns>
        public async Task<SubmitAgentJobResponse> SubmitAgentJobWithOptionsAsync(SubmitAgentJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NotifyUrl))
            {
                query["NotifyUrl"] = request.NotifyUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["Prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skill))
            {
                query["Skill"] = request.Skill;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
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
                Action = "SubmitAgentJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitAgentJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous task for an agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAgentJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAgentJobResponse
        /// </returns>
        public SubmitAgentJobResponse SubmitAgentJob(SubmitAgentJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitAgentJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous task for an agent node.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitAgentJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitAgentJobResponse
        /// </returns>
        public async Task<SubmitAgentJobResponse> SubmitAgentJobAsync(SubmitAgentJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitAgentJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitImageGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitImageGenerationJobResponse
        /// </returns>
        public SubmitImageGenerationJobResponse SubmitImageGenerationJobWithOptions(SubmitImageGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                query["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scene))
            {
                query["Scene"] = request.Scene;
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
                Action = "SubmitImageGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitImageGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitImageGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitImageGenerationJobResponse
        /// </returns>
        public async Task<SubmitImageGenerationJobResponse> SubmitImageGenerationJobWithOptionsAsync(SubmitImageGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                query["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scene))
            {
                query["Scene"] = request.Scene;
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
                Action = "SubmitImageGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitImageGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitImageGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitImageGenerationJobResponse
        /// </returns>
        public SubmitImageGenerationJobResponse SubmitImageGenerationJob(SubmitImageGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitImageGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an image generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitImageGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitImageGenerationJobResponse
        /// </returns>
        public async Task<SubmitImageGenerationJobResponse> SubmitImageGenerationJobAsync(SubmitImageGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitImageGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a media content understanding job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation performs content understanding based on provided media files, such as video URLs. Additionally, you can pass custom parameters through the <c>UserData</c> field, which are returned as-is in the callback.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMediaComprehensionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitMediaComprehensionJobResponse
        /// </returns>
        public SubmitMediaComprehensionJobResponse SubmitMediaComprehensionJobWithOptions(SubmitMediaComprehensionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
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
                Action = "SubmitMediaComprehensionJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitMediaComprehensionJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a media content understanding job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation performs content understanding based on provided media files, such as video URLs. Additionally, you can pass custom parameters through the <c>UserData</c> field, which are returned as-is in the callback.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMediaComprehensionJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitMediaComprehensionJobResponse
        /// </returns>
        public async Task<SubmitMediaComprehensionJobResponse> SubmitMediaComprehensionJobWithOptionsAsync(SubmitMediaComprehensionJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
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
                Action = "SubmitMediaComprehensionJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitMediaComprehensionJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a media content understanding job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation performs content understanding based on provided media files, such as video URLs. Additionally, you can pass custom parameters through the <c>UserData</c> field, which are returned as-is in the callback.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMediaComprehensionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitMediaComprehensionJobResponse
        /// </returns>
        public SubmitMediaComprehensionJobResponse SubmitMediaComprehensionJob(SubmitMediaComprehensionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitMediaComprehensionJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a media content understanding job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API operation performs content understanding based on provided media files, such as video URLs. Additionally, you can pass custom parameters through the <c>UserData</c> field, which are returned as-is in the callback.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMediaComprehensionJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitMediaComprehensionJobResponse
        /// </returns>
        public async Task<SubmitMediaComprehensionJobResponse> SubmitMediaComprehensionJobAsync(SubmitMediaComprehensionJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitMediaComprehensionJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an intelligent video montage job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submit a single request to generate storyboards, supplement media, and complete editing. The job runs asynchronously and generates a vertical video with voiceover and no automatic subtitles by default.
        /// <b>The IDs in the examples are masked.</b> When making a call, replace values containing **** with actual IDs that you have permission to use. When using the default voice, omit VoiceId.
        /// <b>Quick configuration guide</b></para>
        /// <list type="bullet">
        /// <item><description>To provide only media and requirements, fill in Input.Media and Input.Prompt, and set Config to {}.</description></item>
        /// <item><description>To fix the voiceover script and duration, fill in Input.CreativeScript and Config.DurationTarget. For deduplication across multiple plans, refer to Config.Shots.</description></item>
        /// <item><description>To select a voice or adjust the synthesis speed, refer to Config.Voiceover and Config.Supplement.Voiceover respectively.</description></item>
        /// <item><description>To retrieve only the timeline, adjust the pacing, or add background music, refer to Config.Assemble. To borrow the style of a reference video, refer to the reference editing section at the end.</description></item>
        /// </list>
        /// <h3>First invocation</h3>
        /// <ol>
        /// <item><description>Prepare 1 to 50 videos or images that you have permission to use. Replace the media IDs and URLs in the examples with your own values.</description></item>
        /// <item><description>Paste the corresponding JSON into the <b>Input</b> and <b>Config</b> input boxes in the OpenAPI Explorer. You can leave ProjectId empty for the first creation. When using an SDK, convert each object into a sequence once and pass them to the string parameters with the same names.</description></item>
        /// <item><description>After a successful commit, save the returned JobId and ProjectId. Use the JobId to invoke <a href="https://api.aliyun.com/api/Yike/2026-07-07/GetMontageJob">GetMontageJob</a>. Query the status every 5 to 10 seconds. Queued and Running indicate that the job is still being processed. When the status is Succeeded, parse the JSON array string in MontageJob.ResultUrls to obtain the final video. When the status is Failed, stop polling. For troubleshooting, keep the RequestId, JobId, and MontageJob.Stage.
        /// <b>Simplest request</b>
        /// Fill in the media and editing requirements in Input.</description></item>
        /// </ol>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit a hoodie showcase video, highlight fabric details, and add a Chinese voiceover.&quot;
        /// }
        /// </c></pre>
        /// <para>Config is required. To use the default configurations, set it to {}.</para>
        /// <h3>Example 1: Generate a 10-second vertical video with voiceover based on the original script</h3>
        /// <para><b>Input</b>: The following example uses a mix of media IDs and video URLs. Place the original voiceover script in CreativeScript and the shot requirements in Prompt.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Full-body shot of the hoodie&quot;
        ///     },
        ///     {
        ///       &quot;MediaUrl&quot;: &quot;https://example-bucket.oss-cn-shanghai.aliyuncs.com/sleeve.mp4&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Close-up of cuffs and fabric&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit according to the original voiceover script. First show the full-body effect, then cut to close-ups of the fabric and cuffs. Use only the provided footage.&quot;,
        ///   &quot;CreativeScript&quot;: &quot;This hoodie has a loose fit, allowing you to raise your arms freely. The fabric is soft and skin-friendly, and the cuffs are gently gathered, making it simple and comfortable for daily wear.&quot;
        /// }
        /// </c></pre>
        /// <para><b>Config</b>: Outputs a 1080 × 1920 video at 30 frames per second. Disabling automatic subtitles preserves the existing text in the original media.</para>
        /// <pre><code class="language-json">{
        ///   &quot;DurationTarget&quot;: 10,
        ///   &quot;AspectRatio&quot;: &quot;9:16&quot;,
        ///   &quot;Voiceover&quot;: {
        ///     &quot;VoiceId&quot;: &quot;long****yue&quot;
        ///   },
        ///   &quot;SubtitleEnabled&quot;: false,
        ///   &quot;OutputMediaConfig&quot;: {
        ///     &quot;Width&quot;: 1080,
        ///     &quot;Height&quot;: 1920,
        ///     &quot;Fps&quot;: 30
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Example 2: Preserve the original audio and retrieve only the editing timeline</h3>
        /// <para>Provide videos with audio in Input.Media, set Input.Prompt to &quot;Preserve the original on-site audio and edit the complete operation process&quot;, and omit CreativeScript. Fill the following object into Config. After the job succeeds, parse MontageJob.Timelines. You do not need to wait for the final video URL.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Voiceover&quot;: {
        ///     &quot;Enabled&quot;: false
        ///   },
        ///   &quot;PreserveOriginalAudio&quot;: true,
        ///   &quot;Assemble&quot;: {
        ///     &quot;RenderEnabled&quot;: false
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Request parameter quick reference</h3>
        /// <para>The following tables list subfields by object. A dot indicates a nested level. For example, Voiceover.Enabled is written as {&quot;Voiceover&quot;:{&quot;Enabled&quot;:false}}. Field names and enum values are case-sensitive. Omit optional fields that are not used, and do not pass null. Write Boolean values as true or false, and do not enclose numbers in quotes.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and method</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Input</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for media and creation requirements. It must include Media and Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Config</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for editing configuration. Set it to {} for the default configurations. Do not leave it empty.</td>
        /// </tr>
        /// <tr>
        /// <td>ProjectId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an existing editing project. It must be 1 to 64 characters in length. If omitted, automatic creation is performed. Use JobId to query the node.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Input: Media and creation requirements</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Media</td>
        /// <td>Object[]</td>
        /// <td>Yes</td>
        /// <td>1 to 50 videos or images. You can use a mix of both. Do not pass the same media repeatedly.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaId</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaUrl</td>
        /// <td>The registered media ID that you have permission to use. It must be 1 to 128 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaUrl</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaId</td>
        /// <td>A readable HTTP or HTTPS direct link to the media. It can be up to 4,096 characters in length. MediaURL is also supported, but the two spellings cannot be used at the same time. HTTPS is recommended. The service imports the media before editing.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Type</td>
        /// <td>String</td>
        /// <td>Required when MediaUrl is passed</td>
        /// <td>Set to video for videos and image for images. It can be omitted when MediaId is used.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Description</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Describes the footage. It can be up to 2,000 characters in length. For example, &quot;Model raises arm, close-up of cuffs&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Prompt</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>1 to 20,000 characters. Specifies the purpose, shot sequence, and pacing. The storyboard, media supplementation, and editing stages all receive this requirement.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeScript</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Specifies the original voiceover script. It must be 1 to 20,000 characters in length. If omitted, the voiceover can be planned based on the Prompt. When a script is provided, Prompt is still required, and ScriptCount can only be 1.</td>
        /// </tr>
        /// <tr>
        /// <td>StructureDescription</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>1 to 20,000 characters. For example, &quot;First demonstrate the pain point, then show the operation, and finally summarize the effect&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Products</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Product information. Up to 1 item. For example, [{&quot;Title&quot;:&quot;Hooded sweatshirt&quot;,&quot;SellingPoints&quot;:[&quot;Soft&quot;,&quot;Loose fit&quot;]}].</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].Title</td>
        /// <td>String</td>
        /// <td>Required when product is provided</td>
        /// <td>The product name. It must be 1 to 100 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].SellingPoints</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>A list of selling points. Up to 20 items, each 1 to 200 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>The reference video and sampling range. For details, see the &quot;Reference editing&quot; section below.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When using media URLs</b>, make sure that the URL import capability is enabled in the current region. Use direct links that include the domain name and file path, without ports, fragment identifiers, or encoded path separators. Private media must have read permissions, and temporary URLs must remain valid during the import period. Use registered MediaIds whenever possible.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config: Duration, audio, and output specifications</h3>
        /// <para>Default values are used when the fields in the following table are not specified. Advanced configurations for storyboards, media supplementation, and editing are placed in the Shots, Supplement, and Assemble objects respectively.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>DurationTarget</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The target duration in seconds. Valid values: 1.5 to 600. Decimals are supported. When set, the system plans for a fixed duration by default. If omitted, the duration is planned based on the Prompt and media.</td>
        /// </tr>
        /// <tr>
        /// <td>AspectRatio</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The aspect ratio of the final video. Valid values: 9:16 for vertical (default), 16:9 for horizontal, and 1:1 for square.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to arrange a voiceover. Default value: true. Set to false if no voiceover is needed, and omit VoiceId at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.VoiceId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an available voice. It must be 1 to 160 characters in length. During automatic voiceover, if no voice, model, or intelligent voice selection is specified, the system uses the default voice.</td>
        /// </tr>
        /// <tr>
        /// <td>SubtitleEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to add voiceover subtitles. Default value: false. Set to true if subtitles are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveOriginalAudio</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to preserve the original audio of the media. Default value: false. When using only the original audio, disable Voiceover.Enabled at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Width</td>
        /// <td>Integer</td>
        /// <td>Required when Height is specified</td>
        /// <td>The output width in pixels. It must be an even number from 2 to 4,096.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Height</td>
        /// <td>Integer</td>
        /// <td>Required when Width is specified</td>
        /// <td>The output height in pixels. It must be an even number from 2 to 4,096. The aspect ratio must match AspectRatio.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Fps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The frames per second. Valid values: 1 to 60. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>When width and height are not specified, the resolution is 720 × 1280 for vertical, 1280 × 720 for horizontal, and 720 × 720 for square.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.AutoRepair: Automatic repair</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to attempt to repair recoverable issues. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxRounds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of repair rounds. Valid values: 0 to 5. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowReplaceVisual</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow reselecting footage. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRewriteNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow rewriting the voiceover. Default value: false. Keep it disabled when the original script must be preserved.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRegenerateVoiceover</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow regenerating the voiceover. Default value: false. When explicitly specifying a synthesis model and enabling regeneration, you must specify a matching VoiceId.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When specifying both duration and original script</b>, keep the default repair strategy and provide more available shots than the target duration requires. The job may still fail if the voiceover is too long, the footage is insufficient, or the speed adjustment exceeds the allowed range.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Shots: Storyboard planning</h3>
        /// <para>You can omit the entire Shots object when you only need to specify the duration, aspect ratio, and voice. The availability of the following advanced configurations depends on the current region and enabled capabilities.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ScriptCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of storyboard plans to generate. Valid values: 1 to 10. Default value: 1. It can only be 1 when CreativeScript is provided.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputLanguage</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The output language. Valid values: zh for Chinese (default) and en for English.</td>
        /// </tr>
        /// <tr>
        /// <td>Industry</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The industry name. Default value: &quot;General&quot;. For example, &quot;Apparel&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>CustomPrompt</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Supplementary requirements used only for the storyboard. It must be 1 to 20,000 characters in length. Place full-process requirements in Input.Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Structure</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Lists content segments in order. At least 1 item is required, and no duplicates are allowed. For example, [&quot;Show finished product&quot;,&quot;Operation process&quot;,&quot;Effect comparison&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>fixed sets a fixed target. Do not fill in Min or Max. flexible allows adjustment within a range. Fill in DurationTarget at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Min</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The minimum duration in seconds. When setting a range, ensure 1.5 ≤ Min ≤ DurationTarget ≤ Max ≤ 600.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Max</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The maximum duration in seconds. For example, if the target is 30 seconds, allow 28 to 32 seconds.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Speed</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The estimated voiceover speed for the storyboard. Valid values: Slow, Normal (default), and Fast.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.SpeechRate</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The estimated speech rate multiplier. Valid values: 0.5 to 2. It takes precedence over Speed. To adjust the actual synthesis speed, use Supplement.Voiceover.Speed.</td>
        /// </tr>
        /// <tr>
        /// <td>PlanningStrategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: auto (default), material_first, creative_first, and hybrid.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeFreedom</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The degree of creative freedom. Valid values: conservative, balanced (default), and exploratory.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowSupplement</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow the storyboard to request additional footage. Default value: false. Voiceovers can still be generated when this is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowedSources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Must include provided for your own media. You can add search for retrieval and generate for generation. By default, only your own media is used. When supplementation is enabled, retrieval is allowed by default. You must also configure the corresponding Supplement strategy.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.MediaId</td>
        /// <td>String</td>
        /// <td>Required when Background is set</td>
        /// <td>The media ID of the full-video background image. It cannot be used together with Assemble.BackgroundTemplate.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The scope of the background application. Only FullTimeline is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.FitMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: Contain to display fully (default) and Cover to fill and crop.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Set to Promo to use the promotional preset. If omitted, no preset is specified. EditorialPreset is set separately for each stage.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Deduplication rules for batch generation</b> are placed in Config.Shots.DiversityPolicy. It measures the overlap within the same job based on the time intervals of the source media.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable deduplication. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The effective scope. Only job is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxPairwiseOverlapRatio</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The maximum allowed overlap ratio between any two plans. Valid values: 0 to 1. Default value: 0.2.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxSourceIntervalUses</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of times the same source interval can be used. Valid values: 1 to 10. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>ExemptRequiredSegments</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to exempt required segments. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>OnInsufficient</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When media is insufficient, partial_failure allows some plans to fail (default), and best_effort tries to minimize overlap.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Candidate shot evaluation</b> is placed in Config.Shots.EditorialPolicy. All quantities and durations are integers.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to evaluate the editing suitability of candidate clips. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of candidates to evaluate. Valid values: 1 to 32. Default value: 12.</td>
        /// </tr>
        /// <tr>
        /// <td>InitialCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates to evaluate in the first round. Valid values: 1 to 16. Default value: 6. It cannot exceed MaxCandidates.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxReviewSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum total duration of media to evaluate. Valid values: 1 to 600 seconds. Default value: 180.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxClipSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum evaluation duration for a single candidate. Valid values: 1 to 60 seconds. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>SamplingFps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of frames extracted per second during evaluation. Valid values: 2 to 10. Default value: 4.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Supplement: Media supplementation and synthesized voiceover</h3>
        /// <para>By default, the system retrieves footage from the input media, reuses existing image overlays and music, and does not automatically generate new videos or images. To use a specified voice for the voiceover, simply fill in Config.Voiceover.VoiceId.</para>
        /// <h4>Voiceover: Actual voiceover</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Auto synthesizes on demand (default). ReuseOnly only reuses existing voiceovers. When reusing, pass only Mode and omit Config.Voiceover.VoiceId. You can omit the entire Supplement.Voiceover when voiceover is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>Preset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Adaptive automatically selects a voiceover scheme. It is only used for Auto. You cannot specify VoiceId, Model, Speed, Volume, or SampleRate at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>Required when manually adjusting synthesis parameters</td>
        /// <td>Select Wonder-TTS-2.0 or Wonder-TTS-3.0. It is only used for Auto. If a voice is specified, it must match the model.</td>
        /// </tr>
        /// <tr>
        /// <td>Speed</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis speed multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified. A value greater than 1 speeds up the voiceover.</td>
        /// </tr>
        /// <tr>
        /// <td>Volume</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis volume multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>SampleRate</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The sampling rate in Hz. Valid values: 8000, 16000, 22050, 24000, 32000, 44100, or 48000. Default value: 24000 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config estimates the voiceover duration at a 1.1× speech rate and synthesizes the voiceover. The first parameter is used for shot selection, and the second parameter affects the synthesized audio. The final video will also be adapted to the duration according to DurationFit.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;SpeechRate&quot;: 1.1
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;Mode&quot;: &quot;Auto&quot;,
        ///       &quot;Model&quot;: &quot;Wonder-TTS-3.0&quot;,
        ///       &quot;Speed&quot;: 1.1
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h4>Visual, ImageOverlay, and Music: Media supplementation strategies</h4>
        /// <para>Visual controls the main footage. The default is SearchOnly, with 3 candidates. ImageOverlay controls image overlays, and Music controls the background music in the storyboard. The default for both is ReuseOnly, with 1 candidate. The fields in the following table are written into the corresponding objects, such as Config.Supplement.Visual.Strategy.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Strategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>ReuseOnly reuses only, SearchOnly searches only, SearchThenGenerate searches first and then generates, and GenerateOnly generates only. Music only supports the first two.</td>
        /// </tr>
        /// <tr>
        /// <td>CandidateCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates. Valid values: 1 to 10.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.Sources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for search-only strategies. InputMedia uses input media (default), and SearchLibrary uses the media library. Both can be specified at the same time, but no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.SearchLibraryIds</td>
        /// <td>String[]</td>
        /// <td>Required when SearchLibrary is selected</td>
        /// <td>1 to 20 media library IDs that you have permission to search. No duplicates are allowed. Omit if no media library is selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.AllowedMediaTypes</td>
        /// <td>String[]</td>
        /// <td>Required for generation strategies</td>
        /// <td>Specifies the types that can be generated. For Visual, you can fill in [&quot;video&quot;,&quot;image&quot;] or one of them. For ImageOverlay, you can only fill in [&quot;image&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.ReferenceMediaIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for generation-only strategies. Up to 20 unique generation reference media IDs. Do not use the IDs from Input.ReferenceMedia.</td>
        /// </tr>
        /// </tbody></table>
        /// <h4>GenerationBudget: Generation quota</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>MaxVideoSeconds</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The total number of seconds of video that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxImages</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The total number of images that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxAttemptsPerSlot</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of attempts per media slot. Valid values: 1 to 3. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>When using a generation strategy, set a positive quota for at least one allowed media type. When no generation strategy is used, the video and image quotas must be 0 or omitted. Generation quotas do not apply to repair rounds.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config allows searching the input media when your own media is insufficient, and generates up to two images if footage is still lacking. If only original footage is allowed, omit this configuration.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;MaterialPolicy&quot;: {
        ///       &quot;AllowSupplement&quot;: true,
        ///       &quot;AllowedSources&quot;: [
        ///         &quot;provided&quot;,
        ///         &quot;search&quot;,
        ///         &quot;generate&quot;
        ///       ]
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Visual&quot;: {
        ///       &quot;Strategy&quot;: &quot;SearchThenGenerate&quot;,
        ///       &quot;Search&quot;: {
        ///         &quot;Sources&quot;: [
        ///           &quot;InputMedia&quot;
        ///         ]
        ///       },
        ///       &quot;Generation&quot;: {
        ///         &quot;AllowedMediaTypes&quot;: [
        ///           &quot;image&quot;
        ///         ]
        ///       }
        ///     },
        ///     &quot;GenerationBudget&quot;: {
        ///       &quot;MaxImages&quot;: 2
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Config.Assemble: Editing and output</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>SelectionMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>QualityFirst prioritizes candidates with better quality (default). PreferDiversity prioritizes diversity.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationFit</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>GlobalSpeed assembles first and then adjusts the overall time (default). Speed allows clip speed changes to fit the duration. Constraints edits according to existing duration constraints. When using a fixed duration and preserving the original script, use the default value first.</td>
        /// </tr>
        /// <tr>
        /// <td>RenderEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Default value: true, which renders the final video. Set to false to generate only the timeline. This field is placed in Assemble, while the subtitle switch is placed under Config.</td>
        /// </tr>
        /// <tr>
        /// <td>QualityFailurePolicy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When quality does not meet the standards, DeliverPreview returns a preview if deliverable (default), and Fail marks the job as failed. Errors such as the inability to assemble a timeline may still cause failure.</td>
        /// </tr>
        /// <tr>
        /// <td>PacingPolicy.Style</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The editing pacing. Natural (default) or Fast, which allows denser shot transitions.</td>
        /// </tr>
        /// <tr>
        /// <td>KenBurnsEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to apply slow zoom or pan effects to static images.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundTemplate</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>wanjingyike-v1 is a built-in background. It only supports horizontal and vertical formats. It cannot be used together with the full-video background in the storyboard.</td>
        /// </tr>
        /// <tr>
        /// <td>SourceFraming</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Specifies the framing range for original video intervals. Up to 100 items. Each item must fill in all fields listed below.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeEditing</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Configures visual packaging such as titles and transitions, as well as sound effects.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundMusic</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Specifies or generates background music for the entire video. Do not set this repeatedly if the storyboard has already arranged background music.</td>
        /// </tr>
        /// <tr>
        /// <td>SoundEffects</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Generates foley sounds for on-screen actions.</td>
        /// </tr>
        /// <tr>
        /// <td>EditingKnowledge</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Retrieves editing methods based on specified conditions.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Framing example</b>: In SourceFraming, each item uses MediaId to specify the original video. Start and End are the start and end seconds of the source video, satisfying 0 ≤ Start &lt; End. Intervals for the same media cannot overlap. X and Y are the coordinates of the upper-left corner, ranging from 0 to 1. Width and Height are the width and height ratios, ranging from 0.01 to 1. The rectangle must not exceed the frame. The following object crops the middle 80% width from the 2nd to the 6th second.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{&quot;MediaId&quot;:&quot;4a5f****e297&quot;,&quot;Start&quot;:2,&quot;End&quot;:6,&quot;X&quot;:0.1,&quot;Y&quot;:0,&quot;Width&quot;:0.8,&quot;Height&quot;:1}
        /// </c></pre>
        /// <h4>CreativeEditing: Creative packaging</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Set to true to enable autonomous packaging. If this object is passed but Enabled is omitted in non-reference editing, the default is false. Reference editing enables this by default.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Packaging requirements. Up to 2,000 characters. For example, &quot;Display a concise title only at the beginning&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowedEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Allowed effect categories. No duplicates. Select from the list below when only some effects are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>RequiredEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Required categories. Default is empty. Packaging must be enabled, and the selected items must be within the allowed range.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowVisualTransitions</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow visual transitions. Default is false for normal packaging. It must be enabled when Transition or GraphicTransition is required.</td>
        /// </tr>
        /// <tr>
        /// <td>RequireApplied</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to require the actual application of effects. Default value: false. When enabled, packaging must be enabled and at least one category of effects must be allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreferredEffectIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Preferred effect IDs. Up to 20 unique valid catalog IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Supported effect categories include Title, Motion, Music, SoundEffect, Transition, Sticker, TextMotion, Inset, GraphicTransition, Accent, Layout, LayerComposition, VFX, Filter, and Bubble.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>BackgroundMusic and SoundEffects: Background music and foley</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>Required when this object is specified</td>
        /// <td>Background music supports Reuse or Generate. Foley only supports Generate.</td>
        /// </tr>
        /// <tr>
        /// <td>MediaId</td>
        /// <td>String</td>
        /// <td>Required when reusing music</td>
        /// <td>The media ID of the music you have permission to use. When reusing, omit Model, Brief, and MaxGenerationJobs.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Used only for generation. Supports Wonder-Audio-1.5. If omitted, this model is used.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxGenerationJobs</td>
        /// <td>Integer</td>
        /// <td>Required for generation</td>
        /// <td>The maximum number of jobs for each audio type. The minimum is Shots.ScriptCount, and the maximum is 10. RenderEnabled must be enabled during generation, and MediaId cannot be passed.</td>
        /// </tr>
        /// <tr>
        /// <td>Required</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether this type of audio must be delivered. Default value: true for background music and false for foley.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Can be filled only when generating background music. Up to 1,000 characters. Describes the style of the background music.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowLoop</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to allow looping. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>DuckUnderSpeech</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to automatically lower the music volume during voiceovers. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>When autonomous packaging is enabled at the same time, the allowed effects must include the corresponding Music or SoundEffect. Use Required to control whether it is mandatory, and do not repeat the requirement in RequiredEffects.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>EditingKnowledge: Editing method retrieval</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable this feature. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Query</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The search query. Up to 2,000 characters.</td>
        /// </tr>
        /// <tr>
        /// <td>MethodIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Limits the editing methods. Up to 20 unique method IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Limit</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of returned items. Valid values: 1 to 10. Default value: 5.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Shared options for media supplementation and editing</h3>
        /// <para>The following fields are filled into Config.Supplement or Config.Assemble respectively, and only take effect in the respective stage.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ValidationMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Deferred defers some checks (default). Strict performs strict validation.</td>
        /// </tr>
        /// <tr>
        /// <td>ReviewMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Draft performs draft-level evaluation (default). Full performs full evaluation. It does not exempt media authorization and necessary format validation.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Promo for the promotional preset. The storyboard also supports specifying it separately under Config.Shots.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Reference editing</h3>
        /// <para>When you need to borrow the style of another video, specify the reference video in Input.ReferenceMedia. Do not use the reference video as production media, background, background music, or generation reference image. Keep creative packaging enabled, and do not enable AllowRewriteNarration.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ReferenceMedia.MediaId</td>
        /// <td>String</td>
        /// <td>Required when a reference video is provided</td>
        /// <td>The ID of an independent reference video. It must be 1 to 128 characters in length and contain only letters, numbers, underscores, or hyphens. URLs are not supported.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.StartTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling start time in seconds. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.EndTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling end time in seconds. Must be greater than StartTime.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.Crop</td>
        /// <td>Number[]</td>
        /// <td>No</td>
        /// <td>Fill in the relative frame ratios as [x,y,width,height]. Each value ranges from 0 to 1. Width and height must be greater than 0, and the area must not exceed the boundaries.</td>
        /// </tr>
        /// <tr>
        /// <td>Config.ReferenceEditing is only available when a reference video is provided. When this object is omitted, the system adaptively references all dimensions.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Only Adaptive is supported for adaptive referencing.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Preserves the original voiceover script. Only true is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Dimensions</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Controls each dimension with a Boolean value. When the entire object is omitted, all dimensions are enabled. After filling it in, only dimensions explicitly set to true are enabled. At least 1 item must be selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Priority</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>The dimensions to prioritize. You can only fill in enabled names, and no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Optional dimensions include Typography, VisualEffects, Transitions, Layout, ColorStyle, ShotRhythm, and CameraMotion.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, to borrow only the pacing and transitions, add {&quot;ReferenceMedia&quot;:{&quot;MediaId&quot;:&quot;reference_video_ID&quot;}} to Input, and add the following fields to Config.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;ReferenceEditing&quot;: {
        ///     &quot;Dimensions&quot;: {
        ///       &quot;ShotRhythm&quot;: true,
        ///       &quot;Transitions&quot;: true
        ///     },
        ///     &quot;Priority&quot;: [
        ///       &quot;ShotRhythm&quot;
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMontageJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitMontageJobResponse
        /// </returns>
        public SubmitMontageJobResponse SubmitMontageJobWithOptions(SubmitMontageJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                query["Config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitMontageJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitMontageJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an intelligent video montage job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submit a single request to generate storyboards, supplement media, and complete editing. The job runs asynchronously and generates a vertical video with voiceover and no automatic subtitles by default.
        /// <b>The IDs in the examples are masked.</b> When making a call, replace values containing **** with actual IDs that you have permission to use. When using the default voice, omit VoiceId.
        /// <b>Quick configuration guide</b></para>
        /// <list type="bullet">
        /// <item><description>To provide only media and requirements, fill in Input.Media and Input.Prompt, and set Config to {}.</description></item>
        /// <item><description>To fix the voiceover script and duration, fill in Input.CreativeScript and Config.DurationTarget. For deduplication across multiple plans, refer to Config.Shots.</description></item>
        /// <item><description>To select a voice or adjust the synthesis speed, refer to Config.Voiceover and Config.Supplement.Voiceover respectively.</description></item>
        /// <item><description>To retrieve only the timeline, adjust the pacing, or add background music, refer to Config.Assemble. To borrow the style of a reference video, refer to the reference editing section at the end.</description></item>
        /// </list>
        /// <h3>First invocation</h3>
        /// <ol>
        /// <item><description>Prepare 1 to 50 videos or images that you have permission to use. Replace the media IDs and URLs in the examples with your own values.</description></item>
        /// <item><description>Paste the corresponding JSON into the <b>Input</b> and <b>Config</b> input boxes in the OpenAPI Explorer. You can leave ProjectId empty for the first creation. When using an SDK, convert each object into a sequence once and pass them to the string parameters with the same names.</description></item>
        /// <item><description>After a successful commit, save the returned JobId and ProjectId. Use the JobId to invoke <a href="https://api.aliyun.com/api/Yike/2026-07-07/GetMontageJob">GetMontageJob</a>. Query the status every 5 to 10 seconds. Queued and Running indicate that the job is still being processed. When the status is Succeeded, parse the JSON array string in MontageJob.ResultUrls to obtain the final video. When the status is Failed, stop polling. For troubleshooting, keep the RequestId, JobId, and MontageJob.Stage.
        /// <b>Simplest request</b>
        /// Fill in the media and editing requirements in Input.</description></item>
        /// </ol>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit a hoodie showcase video, highlight fabric details, and add a Chinese voiceover.&quot;
        /// }
        /// </c></pre>
        /// <para>Config is required. To use the default configurations, set it to {}.</para>
        /// <h3>Example 1: Generate a 10-second vertical video with voiceover based on the original script</h3>
        /// <para><b>Input</b>: The following example uses a mix of media IDs and video URLs. Place the original voiceover script in CreativeScript and the shot requirements in Prompt.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Full-body shot of the hoodie&quot;
        ///     },
        ///     {
        ///       &quot;MediaUrl&quot;: &quot;https://example-bucket.oss-cn-shanghai.aliyuncs.com/sleeve.mp4&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Close-up of cuffs and fabric&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit according to the original voiceover script. First show the full-body effect, then cut to close-ups of the fabric and cuffs. Use only the provided footage.&quot;,
        ///   &quot;CreativeScript&quot;: &quot;This hoodie has a loose fit, allowing you to raise your arms freely. The fabric is soft and skin-friendly, and the cuffs are gently gathered, making it simple and comfortable for daily wear.&quot;
        /// }
        /// </c></pre>
        /// <para><b>Config</b>: Outputs a 1080 × 1920 video at 30 frames per second. Disabling automatic subtitles preserves the existing text in the original media.</para>
        /// <pre><code class="language-json">{
        ///   &quot;DurationTarget&quot;: 10,
        ///   &quot;AspectRatio&quot;: &quot;9:16&quot;,
        ///   &quot;Voiceover&quot;: {
        ///     &quot;VoiceId&quot;: &quot;long****yue&quot;
        ///   },
        ///   &quot;SubtitleEnabled&quot;: false,
        ///   &quot;OutputMediaConfig&quot;: {
        ///     &quot;Width&quot;: 1080,
        ///     &quot;Height&quot;: 1920,
        ///     &quot;Fps&quot;: 30
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Example 2: Preserve the original audio and retrieve only the editing timeline</h3>
        /// <para>Provide videos with audio in Input.Media, set Input.Prompt to &quot;Preserve the original on-site audio and edit the complete operation process&quot;, and omit CreativeScript. Fill the following object into Config. After the job succeeds, parse MontageJob.Timelines. You do not need to wait for the final video URL.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Voiceover&quot;: {
        ///     &quot;Enabled&quot;: false
        ///   },
        ///   &quot;PreserveOriginalAudio&quot;: true,
        ///   &quot;Assemble&quot;: {
        ///     &quot;RenderEnabled&quot;: false
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Request parameter quick reference</h3>
        /// <para>The following tables list subfields by object. A dot indicates a nested level. For example, Voiceover.Enabled is written as {&quot;Voiceover&quot;:{&quot;Enabled&quot;:false}}. Field names and enum values are case-sensitive. Omit optional fields that are not used, and do not pass null. Write Boolean values as true or false, and do not enclose numbers in quotes.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and method</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Input</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for media and creation requirements. It must include Media and Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Config</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for editing configuration. Set it to {} for the default configurations. Do not leave it empty.</td>
        /// </tr>
        /// <tr>
        /// <td>ProjectId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an existing editing project. It must be 1 to 64 characters in length. If omitted, automatic creation is performed. Use JobId to query the node.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Input: Media and creation requirements</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Media</td>
        /// <td>Object[]</td>
        /// <td>Yes</td>
        /// <td>1 to 50 videos or images. You can use a mix of both. Do not pass the same media repeatedly.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaId</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaUrl</td>
        /// <td>The registered media ID that you have permission to use. It must be 1 to 128 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaUrl</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaId</td>
        /// <td>A readable HTTP or HTTPS direct link to the media. It can be up to 4,096 characters in length. MediaURL is also supported, but the two spellings cannot be used at the same time. HTTPS is recommended. The service imports the media before editing.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Type</td>
        /// <td>String</td>
        /// <td>Required when MediaUrl is passed</td>
        /// <td>Set to video for videos and image for images. It can be omitted when MediaId is used.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Description</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Describes the footage. It can be up to 2,000 characters in length. For example, &quot;Model raises arm, close-up of cuffs&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Prompt</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>1 to 20,000 characters. Specifies the purpose, shot sequence, and pacing. The storyboard, media supplementation, and editing stages all receive this requirement.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeScript</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Specifies the original voiceover script. It must be 1 to 20,000 characters in length. If omitted, the voiceover can be planned based on the Prompt. When a script is provided, Prompt is still required, and ScriptCount can only be 1.</td>
        /// </tr>
        /// <tr>
        /// <td>StructureDescription</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>1 to 20,000 characters. For example, &quot;First demonstrate the pain point, then show the operation, and finally summarize the effect&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Products</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Product information. Up to 1 item. For example, [{&quot;Title&quot;:&quot;Hooded sweatshirt&quot;,&quot;SellingPoints&quot;:[&quot;Soft&quot;,&quot;Loose fit&quot;]}].</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].Title</td>
        /// <td>String</td>
        /// <td>Required when product is provided</td>
        /// <td>The product name. It must be 1 to 100 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].SellingPoints</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>A list of selling points. Up to 20 items, each 1 to 200 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>The reference video and sampling range. For details, see the &quot;Reference editing&quot; section below.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When using media URLs</b>, make sure that the URL import capability is enabled in the current region. Use direct links that include the domain name and file path, without ports, fragment identifiers, or encoded path separators. Private media must have read permissions, and temporary URLs must remain valid during the import period. Use registered MediaIds whenever possible.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config: Duration, audio, and output specifications</h3>
        /// <para>Default values are used when the fields in the following table are not specified. Advanced configurations for storyboards, media supplementation, and editing are placed in the Shots, Supplement, and Assemble objects respectively.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>DurationTarget</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The target duration in seconds. Valid values: 1.5 to 600. Decimals are supported. When set, the system plans for a fixed duration by default. If omitted, the duration is planned based on the Prompt and media.</td>
        /// </tr>
        /// <tr>
        /// <td>AspectRatio</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The aspect ratio of the final video. Valid values: 9:16 for vertical (default), 16:9 for horizontal, and 1:1 for square.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to arrange a voiceover. Default value: true. Set to false if no voiceover is needed, and omit VoiceId at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.VoiceId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an available voice. It must be 1 to 160 characters in length. During automatic voiceover, if no voice, model, or intelligent voice selection is specified, the system uses the default voice.</td>
        /// </tr>
        /// <tr>
        /// <td>SubtitleEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to add voiceover subtitles. Default value: false. Set to true if subtitles are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveOriginalAudio</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to preserve the original audio of the media. Default value: false. When using only the original audio, disable Voiceover.Enabled at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Width</td>
        /// <td>Integer</td>
        /// <td>Required when Height is specified</td>
        /// <td>The output width in pixels. It must be an even number from 2 to 4,096.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Height</td>
        /// <td>Integer</td>
        /// <td>Required when Width is specified</td>
        /// <td>The output height in pixels. It must be an even number from 2 to 4,096. The aspect ratio must match AspectRatio.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Fps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The frames per second. Valid values: 1 to 60. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>When width and height are not specified, the resolution is 720 × 1280 for vertical, 1280 × 720 for horizontal, and 720 × 720 for square.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.AutoRepair: Automatic repair</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to attempt to repair recoverable issues. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxRounds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of repair rounds. Valid values: 0 to 5. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowReplaceVisual</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow reselecting footage. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRewriteNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow rewriting the voiceover. Default value: false. Keep it disabled when the original script must be preserved.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRegenerateVoiceover</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow regenerating the voiceover. Default value: false. When explicitly specifying a synthesis model and enabling regeneration, you must specify a matching VoiceId.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When specifying both duration and original script</b>, keep the default repair strategy and provide more available shots than the target duration requires. The job may still fail if the voiceover is too long, the footage is insufficient, or the speed adjustment exceeds the allowed range.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Shots: Storyboard planning</h3>
        /// <para>You can omit the entire Shots object when you only need to specify the duration, aspect ratio, and voice. The availability of the following advanced configurations depends on the current region and enabled capabilities.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ScriptCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of storyboard plans to generate. Valid values: 1 to 10. Default value: 1. It can only be 1 when CreativeScript is provided.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputLanguage</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The output language. Valid values: zh for Chinese (default) and en for English.</td>
        /// </tr>
        /// <tr>
        /// <td>Industry</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The industry name. Default value: &quot;General&quot;. For example, &quot;Apparel&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>CustomPrompt</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Supplementary requirements used only for the storyboard. It must be 1 to 20,000 characters in length. Place full-process requirements in Input.Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Structure</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Lists content segments in order. At least 1 item is required, and no duplicates are allowed. For example, [&quot;Show finished product&quot;,&quot;Operation process&quot;,&quot;Effect comparison&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>fixed sets a fixed target. Do not fill in Min or Max. flexible allows adjustment within a range. Fill in DurationTarget at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Min</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The minimum duration in seconds. When setting a range, ensure 1.5 ≤ Min ≤ DurationTarget ≤ Max ≤ 600.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Max</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The maximum duration in seconds. For example, if the target is 30 seconds, allow 28 to 32 seconds.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Speed</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The estimated voiceover speed for the storyboard. Valid values: Slow, Normal (default), and Fast.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.SpeechRate</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The estimated speech rate multiplier. Valid values: 0.5 to 2. It takes precedence over Speed. To adjust the actual synthesis speed, use Supplement.Voiceover.Speed.</td>
        /// </tr>
        /// <tr>
        /// <td>PlanningStrategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: auto (default), material_first, creative_first, and hybrid.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeFreedom</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The degree of creative freedom. Valid values: conservative, balanced (default), and exploratory.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowSupplement</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow the storyboard to request additional footage. Default value: false. Voiceovers can still be generated when this is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowedSources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Must include provided for your own media. You can add search for retrieval and generate for generation. By default, only your own media is used. When supplementation is enabled, retrieval is allowed by default. You must also configure the corresponding Supplement strategy.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.MediaId</td>
        /// <td>String</td>
        /// <td>Required when Background is set</td>
        /// <td>The media ID of the full-video background image. It cannot be used together with Assemble.BackgroundTemplate.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The scope of the background application. Only FullTimeline is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.FitMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: Contain to display fully (default) and Cover to fill and crop.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Set to Promo to use the promotional preset. If omitted, no preset is specified. EditorialPreset is set separately for each stage.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Deduplication rules for batch generation</b> are placed in Config.Shots.DiversityPolicy. It measures the overlap within the same job based on the time intervals of the source media.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable deduplication. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The effective scope. Only job is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxPairwiseOverlapRatio</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The maximum allowed overlap ratio between any two plans. Valid values: 0 to 1. Default value: 0.2.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxSourceIntervalUses</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of times the same source interval can be used. Valid values: 1 to 10. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>ExemptRequiredSegments</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to exempt required segments. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>OnInsufficient</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When media is insufficient, partial_failure allows some plans to fail (default), and best_effort tries to minimize overlap.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Candidate shot evaluation</b> is placed in Config.Shots.EditorialPolicy. All quantities and durations are integers.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to evaluate the editing suitability of candidate clips. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of candidates to evaluate. Valid values: 1 to 32. Default value: 12.</td>
        /// </tr>
        /// <tr>
        /// <td>InitialCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates to evaluate in the first round. Valid values: 1 to 16. Default value: 6. It cannot exceed MaxCandidates.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxReviewSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum total duration of media to evaluate. Valid values: 1 to 600 seconds. Default value: 180.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxClipSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum evaluation duration for a single candidate. Valid values: 1 to 60 seconds. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>SamplingFps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of frames extracted per second during evaluation. Valid values: 2 to 10. Default value: 4.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Supplement: Media supplementation and synthesized voiceover</h3>
        /// <para>By default, the system retrieves footage from the input media, reuses existing image overlays and music, and does not automatically generate new videos or images. To use a specified voice for the voiceover, simply fill in Config.Voiceover.VoiceId.</para>
        /// <h4>Voiceover: Actual voiceover</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Auto synthesizes on demand (default). ReuseOnly only reuses existing voiceovers. When reusing, pass only Mode and omit Config.Voiceover.VoiceId. You can omit the entire Supplement.Voiceover when voiceover is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>Preset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Adaptive automatically selects a voiceover scheme. It is only used for Auto. You cannot specify VoiceId, Model, Speed, Volume, or SampleRate at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>Required when manually adjusting synthesis parameters</td>
        /// <td>Select Wonder-TTS-2.0 or Wonder-TTS-3.0. It is only used for Auto. If a voice is specified, it must match the model.</td>
        /// </tr>
        /// <tr>
        /// <td>Speed</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis speed multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified. A value greater than 1 speeds up the voiceover.</td>
        /// </tr>
        /// <tr>
        /// <td>Volume</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis volume multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>SampleRate</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The sampling rate in Hz. Valid values: 8000, 16000, 22050, 24000, 32000, 44100, or 48000. Default value: 24000 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config estimates the voiceover duration at a 1.1× speech rate and synthesizes the voiceover. The first parameter is used for shot selection, and the second parameter affects the synthesized audio. The final video will also be adapted to the duration according to DurationFit.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;SpeechRate&quot;: 1.1
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;Mode&quot;: &quot;Auto&quot;,
        ///       &quot;Model&quot;: &quot;Wonder-TTS-3.0&quot;,
        ///       &quot;Speed&quot;: 1.1
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h4>Visual, ImageOverlay, and Music: Media supplementation strategies</h4>
        /// <para>Visual controls the main footage. The default is SearchOnly, with 3 candidates. ImageOverlay controls image overlays, and Music controls the background music in the storyboard. The default for both is ReuseOnly, with 1 candidate. The fields in the following table are written into the corresponding objects, such as Config.Supplement.Visual.Strategy.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Strategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>ReuseOnly reuses only, SearchOnly searches only, SearchThenGenerate searches first and then generates, and GenerateOnly generates only. Music only supports the first two.</td>
        /// </tr>
        /// <tr>
        /// <td>CandidateCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates. Valid values: 1 to 10.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.Sources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for search-only strategies. InputMedia uses input media (default), and SearchLibrary uses the media library. Both can be specified at the same time, but no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.SearchLibraryIds</td>
        /// <td>String[]</td>
        /// <td>Required when SearchLibrary is selected</td>
        /// <td>1 to 20 media library IDs that you have permission to search. No duplicates are allowed. Omit if no media library is selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.AllowedMediaTypes</td>
        /// <td>String[]</td>
        /// <td>Required for generation strategies</td>
        /// <td>Specifies the types that can be generated. For Visual, you can fill in [&quot;video&quot;,&quot;image&quot;] or one of them. For ImageOverlay, you can only fill in [&quot;image&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.ReferenceMediaIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for generation-only strategies. Up to 20 unique generation reference media IDs. Do not use the IDs from Input.ReferenceMedia.</td>
        /// </tr>
        /// </tbody></table>
        /// <h4>GenerationBudget: Generation quota</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>MaxVideoSeconds</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The total number of seconds of video that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxImages</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The total number of images that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxAttemptsPerSlot</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of attempts per media slot. Valid values: 1 to 3. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>When using a generation strategy, set a positive quota for at least one allowed media type. When no generation strategy is used, the video and image quotas must be 0 or omitted. Generation quotas do not apply to repair rounds.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config allows searching the input media when your own media is insufficient, and generates up to two images if footage is still lacking. If only original footage is allowed, omit this configuration.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;MaterialPolicy&quot;: {
        ///       &quot;AllowSupplement&quot;: true,
        ///       &quot;AllowedSources&quot;: [
        ///         &quot;provided&quot;,
        ///         &quot;search&quot;,
        ///         &quot;generate&quot;
        ///       ]
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Visual&quot;: {
        ///       &quot;Strategy&quot;: &quot;SearchThenGenerate&quot;,
        ///       &quot;Search&quot;: {
        ///         &quot;Sources&quot;: [
        ///           &quot;InputMedia&quot;
        ///         ]
        ///       },
        ///       &quot;Generation&quot;: {
        ///         &quot;AllowedMediaTypes&quot;: [
        ///           &quot;image&quot;
        ///         ]
        ///       }
        ///     },
        ///     &quot;GenerationBudget&quot;: {
        ///       &quot;MaxImages&quot;: 2
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Config.Assemble: Editing and output</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>SelectionMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>QualityFirst prioritizes candidates with better quality (default). PreferDiversity prioritizes diversity.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationFit</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>GlobalSpeed assembles first and then adjusts the overall time (default). Speed allows clip speed changes to fit the duration. Constraints edits according to existing duration constraints. When using a fixed duration and preserving the original script, use the default value first.</td>
        /// </tr>
        /// <tr>
        /// <td>RenderEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Default value: true, which renders the final video. Set to false to generate only the timeline. This field is placed in Assemble, while the subtitle switch is placed under Config.</td>
        /// </tr>
        /// <tr>
        /// <td>QualityFailurePolicy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When quality does not meet the standards, DeliverPreview returns a preview if deliverable (default), and Fail marks the job as failed. Errors such as the inability to assemble a timeline may still cause failure.</td>
        /// </tr>
        /// <tr>
        /// <td>PacingPolicy.Style</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The editing pacing. Natural (default) or Fast, which allows denser shot transitions.</td>
        /// </tr>
        /// <tr>
        /// <td>KenBurnsEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to apply slow zoom or pan effects to static images.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundTemplate</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>wanjingyike-v1 is a built-in background. It only supports horizontal and vertical formats. It cannot be used together with the full-video background in the storyboard.</td>
        /// </tr>
        /// <tr>
        /// <td>SourceFraming</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Specifies the framing range for original video intervals. Up to 100 items. Each item must fill in all fields listed below.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeEditing</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Configures visual packaging such as titles and transitions, as well as sound effects.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundMusic</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Specifies or generates background music for the entire video. Do not set this repeatedly if the storyboard has already arranged background music.</td>
        /// </tr>
        /// <tr>
        /// <td>SoundEffects</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Generates foley sounds for on-screen actions.</td>
        /// </tr>
        /// <tr>
        /// <td>EditingKnowledge</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Retrieves editing methods based on specified conditions.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Framing example</b>: In SourceFraming, each item uses MediaId to specify the original video. Start and End are the start and end seconds of the source video, satisfying 0 ≤ Start &lt; End. Intervals for the same media cannot overlap. X and Y are the coordinates of the upper-left corner, ranging from 0 to 1. Width and Height are the width and height ratios, ranging from 0.01 to 1. The rectangle must not exceed the frame. The following object crops the middle 80% width from the 2nd to the 6th second.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{&quot;MediaId&quot;:&quot;4a5f****e297&quot;,&quot;Start&quot;:2,&quot;End&quot;:6,&quot;X&quot;:0.1,&quot;Y&quot;:0,&quot;Width&quot;:0.8,&quot;Height&quot;:1}
        /// </c></pre>
        /// <h4>CreativeEditing: Creative packaging</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Set to true to enable autonomous packaging. If this object is passed but Enabled is omitted in non-reference editing, the default is false. Reference editing enables this by default.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Packaging requirements. Up to 2,000 characters. For example, &quot;Display a concise title only at the beginning&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowedEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Allowed effect categories. No duplicates. Select from the list below when only some effects are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>RequiredEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Required categories. Default is empty. Packaging must be enabled, and the selected items must be within the allowed range.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowVisualTransitions</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow visual transitions. Default is false for normal packaging. It must be enabled when Transition or GraphicTransition is required.</td>
        /// </tr>
        /// <tr>
        /// <td>RequireApplied</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to require the actual application of effects. Default value: false. When enabled, packaging must be enabled and at least one category of effects must be allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreferredEffectIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Preferred effect IDs. Up to 20 unique valid catalog IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Supported effect categories include Title, Motion, Music, SoundEffect, Transition, Sticker, TextMotion, Inset, GraphicTransition, Accent, Layout, LayerComposition, VFX, Filter, and Bubble.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>BackgroundMusic and SoundEffects: Background music and foley</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>Required when this object is specified</td>
        /// <td>Background music supports Reuse or Generate. Foley only supports Generate.</td>
        /// </tr>
        /// <tr>
        /// <td>MediaId</td>
        /// <td>String</td>
        /// <td>Required when reusing music</td>
        /// <td>The media ID of the music you have permission to use. When reusing, omit Model, Brief, and MaxGenerationJobs.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Used only for generation. Supports Wonder-Audio-1.5. If omitted, this model is used.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxGenerationJobs</td>
        /// <td>Integer</td>
        /// <td>Required for generation</td>
        /// <td>The maximum number of jobs for each audio type. The minimum is Shots.ScriptCount, and the maximum is 10. RenderEnabled must be enabled during generation, and MediaId cannot be passed.</td>
        /// </tr>
        /// <tr>
        /// <td>Required</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether this type of audio must be delivered. Default value: true for background music and false for foley.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Can be filled only when generating background music. Up to 1,000 characters. Describes the style of the background music.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowLoop</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to allow looping. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>DuckUnderSpeech</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to automatically lower the music volume during voiceovers. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>When autonomous packaging is enabled at the same time, the allowed effects must include the corresponding Music or SoundEffect. Use Required to control whether it is mandatory, and do not repeat the requirement in RequiredEffects.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>EditingKnowledge: Editing method retrieval</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable this feature. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Query</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The search query. Up to 2,000 characters.</td>
        /// </tr>
        /// <tr>
        /// <td>MethodIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Limits the editing methods. Up to 20 unique method IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Limit</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of returned items. Valid values: 1 to 10. Default value: 5.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Shared options for media supplementation and editing</h3>
        /// <para>The following fields are filled into Config.Supplement or Config.Assemble respectively, and only take effect in the respective stage.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ValidationMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Deferred defers some checks (default). Strict performs strict validation.</td>
        /// </tr>
        /// <tr>
        /// <td>ReviewMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Draft performs draft-level evaluation (default). Full performs full evaluation. It does not exempt media authorization and necessary format validation.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Promo for the promotional preset. The storyboard also supports specifying it separately under Config.Shots.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Reference editing</h3>
        /// <para>When you need to borrow the style of another video, specify the reference video in Input.ReferenceMedia. Do not use the reference video as production media, background, background music, or generation reference image. Keep creative packaging enabled, and do not enable AllowRewriteNarration.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ReferenceMedia.MediaId</td>
        /// <td>String</td>
        /// <td>Required when a reference video is provided</td>
        /// <td>The ID of an independent reference video. It must be 1 to 128 characters in length and contain only letters, numbers, underscores, or hyphens. URLs are not supported.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.StartTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling start time in seconds. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.EndTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling end time in seconds. Must be greater than StartTime.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.Crop</td>
        /// <td>Number[]</td>
        /// <td>No</td>
        /// <td>Fill in the relative frame ratios as [x,y,width,height]. Each value ranges from 0 to 1. Width and height must be greater than 0, and the area must not exceed the boundaries.</td>
        /// </tr>
        /// <tr>
        /// <td>Config.ReferenceEditing is only available when a reference video is provided. When this object is omitted, the system adaptively references all dimensions.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Only Adaptive is supported for adaptive referencing.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Preserves the original voiceover script. Only true is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Dimensions</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Controls each dimension with a Boolean value. When the entire object is omitted, all dimensions are enabled. After filling it in, only dimensions explicitly set to true are enabled. At least 1 item must be selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Priority</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>The dimensions to prioritize. You can only fill in enabled names, and no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Optional dimensions include Typography, VisualEffects, Transitions, Layout, ColorStyle, ShotRhythm, and CameraMotion.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, to borrow only the pacing and transitions, add {&quot;ReferenceMedia&quot;:{&quot;MediaId&quot;:&quot;reference_video_ID&quot;}} to Input, and add the following fields to Config.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;ReferenceEditing&quot;: {
        ///     &quot;Dimensions&quot;: {
        ///       &quot;ShotRhythm&quot;: true,
        ///       &quot;Transitions&quot;: true
        ///     },
        ///     &quot;Priority&quot;: [
        ///       &quot;ShotRhythm&quot;
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMontageJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitMontageJobResponse
        /// </returns>
        public async Task<SubmitMontageJobResponse> SubmitMontageJobWithOptionsAsync(SubmitMontageJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                query["Config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitMontageJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitMontageJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an intelligent video montage job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submit a single request to generate storyboards, supplement media, and complete editing. The job runs asynchronously and generates a vertical video with voiceover and no automatic subtitles by default.
        /// <b>The IDs in the examples are masked.</b> When making a call, replace values containing **** with actual IDs that you have permission to use. When using the default voice, omit VoiceId.
        /// <b>Quick configuration guide</b></para>
        /// <list type="bullet">
        /// <item><description>To provide only media and requirements, fill in Input.Media and Input.Prompt, and set Config to {}.</description></item>
        /// <item><description>To fix the voiceover script and duration, fill in Input.CreativeScript and Config.DurationTarget. For deduplication across multiple plans, refer to Config.Shots.</description></item>
        /// <item><description>To select a voice or adjust the synthesis speed, refer to Config.Voiceover and Config.Supplement.Voiceover respectively.</description></item>
        /// <item><description>To retrieve only the timeline, adjust the pacing, or add background music, refer to Config.Assemble. To borrow the style of a reference video, refer to the reference editing section at the end.</description></item>
        /// </list>
        /// <h3>First invocation</h3>
        /// <ol>
        /// <item><description>Prepare 1 to 50 videos or images that you have permission to use. Replace the media IDs and URLs in the examples with your own values.</description></item>
        /// <item><description>Paste the corresponding JSON into the <b>Input</b> and <b>Config</b> input boxes in the OpenAPI Explorer. You can leave ProjectId empty for the first creation. When using an SDK, convert each object into a sequence once and pass them to the string parameters with the same names.</description></item>
        /// <item><description>After a successful commit, save the returned JobId and ProjectId. Use the JobId to invoke <a href="https://api.aliyun.com/api/Yike/2026-07-07/GetMontageJob">GetMontageJob</a>. Query the status every 5 to 10 seconds. Queued and Running indicate that the job is still being processed. When the status is Succeeded, parse the JSON array string in MontageJob.ResultUrls to obtain the final video. When the status is Failed, stop polling. For troubleshooting, keep the RequestId, JobId, and MontageJob.Stage.
        /// <b>Simplest request</b>
        /// Fill in the media and editing requirements in Input.</description></item>
        /// </ol>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit a hoodie showcase video, highlight fabric details, and add a Chinese voiceover.&quot;
        /// }
        /// </c></pre>
        /// <para>Config is required. To use the default configurations, set it to {}.</para>
        /// <h3>Example 1: Generate a 10-second vertical video with voiceover based on the original script</h3>
        /// <para><b>Input</b>: The following example uses a mix of media IDs and video URLs. Place the original voiceover script in CreativeScript and the shot requirements in Prompt.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Full-body shot of the hoodie&quot;
        ///     },
        ///     {
        ///       &quot;MediaUrl&quot;: &quot;https://example-bucket.oss-cn-shanghai.aliyuncs.com/sleeve.mp4&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Close-up of cuffs and fabric&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit according to the original voiceover script. First show the full-body effect, then cut to close-ups of the fabric and cuffs. Use only the provided footage.&quot;,
        ///   &quot;CreativeScript&quot;: &quot;This hoodie has a loose fit, allowing you to raise your arms freely. The fabric is soft and skin-friendly, and the cuffs are gently gathered, making it simple and comfortable for daily wear.&quot;
        /// }
        /// </c></pre>
        /// <para><b>Config</b>: Outputs a 1080 × 1920 video at 30 frames per second. Disabling automatic subtitles preserves the existing text in the original media.</para>
        /// <pre><code class="language-json">{
        ///   &quot;DurationTarget&quot;: 10,
        ///   &quot;AspectRatio&quot;: &quot;9:16&quot;,
        ///   &quot;Voiceover&quot;: {
        ///     &quot;VoiceId&quot;: &quot;long****yue&quot;
        ///   },
        ///   &quot;SubtitleEnabled&quot;: false,
        ///   &quot;OutputMediaConfig&quot;: {
        ///     &quot;Width&quot;: 1080,
        ///     &quot;Height&quot;: 1920,
        ///     &quot;Fps&quot;: 30
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Example 2: Preserve the original audio and retrieve only the editing timeline</h3>
        /// <para>Provide videos with audio in Input.Media, set Input.Prompt to &quot;Preserve the original on-site audio and edit the complete operation process&quot;, and omit CreativeScript. Fill the following object into Config. After the job succeeds, parse MontageJob.Timelines. You do not need to wait for the final video URL.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Voiceover&quot;: {
        ///     &quot;Enabled&quot;: false
        ///   },
        ///   &quot;PreserveOriginalAudio&quot;: true,
        ///   &quot;Assemble&quot;: {
        ///     &quot;RenderEnabled&quot;: false
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Request parameter quick reference</h3>
        /// <para>The following tables list subfields by object. A dot indicates a nested level. For example, Voiceover.Enabled is written as {&quot;Voiceover&quot;:{&quot;Enabled&quot;:false}}. Field names and enum values are case-sensitive. Omit optional fields that are not used, and do not pass null. Write Boolean values as true or false, and do not enclose numbers in quotes.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and method</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Input</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for media and creation requirements. It must include Media and Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Config</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for editing configuration. Set it to {} for the default configurations. Do not leave it empty.</td>
        /// </tr>
        /// <tr>
        /// <td>ProjectId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an existing editing project. It must be 1 to 64 characters in length. If omitted, automatic creation is performed. Use JobId to query the node.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Input: Media and creation requirements</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Media</td>
        /// <td>Object[]</td>
        /// <td>Yes</td>
        /// <td>1 to 50 videos or images. You can use a mix of both. Do not pass the same media repeatedly.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaId</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaUrl</td>
        /// <td>The registered media ID that you have permission to use. It must be 1 to 128 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaUrl</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaId</td>
        /// <td>A readable HTTP or HTTPS direct link to the media. It can be up to 4,096 characters in length. MediaURL is also supported, but the two spellings cannot be used at the same time. HTTPS is recommended. The service imports the media before editing.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Type</td>
        /// <td>String</td>
        /// <td>Required when MediaUrl is passed</td>
        /// <td>Set to video for videos and image for images. It can be omitted when MediaId is used.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Description</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Describes the footage. It can be up to 2,000 characters in length. For example, &quot;Model raises arm, close-up of cuffs&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Prompt</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>1 to 20,000 characters. Specifies the purpose, shot sequence, and pacing. The storyboard, media supplementation, and editing stages all receive this requirement.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeScript</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Specifies the original voiceover script. It must be 1 to 20,000 characters in length. If omitted, the voiceover can be planned based on the Prompt. When a script is provided, Prompt is still required, and ScriptCount can only be 1.</td>
        /// </tr>
        /// <tr>
        /// <td>StructureDescription</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>1 to 20,000 characters. For example, &quot;First demonstrate the pain point, then show the operation, and finally summarize the effect&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Products</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Product information. Up to 1 item. For example, [{&quot;Title&quot;:&quot;Hooded sweatshirt&quot;,&quot;SellingPoints&quot;:[&quot;Soft&quot;,&quot;Loose fit&quot;]}].</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].Title</td>
        /// <td>String</td>
        /// <td>Required when product is provided</td>
        /// <td>The product name. It must be 1 to 100 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].SellingPoints</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>A list of selling points. Up to 20 items, each 1 to 200 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>The reference video and sampling range. For details, see the &quot;Reference editing&quot; section below.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When using media URLs</b>, make sure that the URL import capability is enabled in the current region. Use direct links that include the domain name and file path, without ports, fragment identifiers, or encoded path separators. Private media must have read permissions, and temporary URLs must remain valid during the import period. Use registered MediaIds whenever possible.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config: Duration, audio, and output specifications</h3>
        /// <para>Default values are used when the fields in the following table are not specified. Advanced configurations for storyboards, media supplementation, and editing are placed in the Shots, Supplement, and Assemble objects respectively.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>DurationTarget</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The target duration in seconds. Valid values: 1.5 to 600. Decimals are supported. When set, the system plans for a fixed duration by default. If omitted, the duration is planned based on the Prompt and media.</td>
        /// </tr>
        /// <tr>
        /// <td>AspectRatio</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The aspect ratio of the final video. Valid values: 9:16 for vertical (default), 16:9 for horizontal, and 1:1 for square.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to arrange a voiceover. Default value: true. Set to false if no voiceover is needed, and omit VoiceId at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.VoiceId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an available voice. It must be 1 to 160 characters in length. During automatic voiceover, if no voice, model, or intelligent voice selection is specified, the system uses the default voice.</td>
        /// </tr>
        /// <tr>
        /// <td>SubtitleEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to add voiceover subtitles. Default value: false. Set to true if subtitles are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveOriginalAudio</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to preserve the original audio of the media. Default value: false. When using only the original audio, disable Voiceover.Enabled at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Width</td>
        /// <td>Integer</td>
        /// <td>Required when Height is specified</td>
        /// <td>The output width in pixels. It must be an even number from 2 to 4,096.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Height</td>
        /// <td>Integer</td>
        /// <td>Required when Width is specified</td>
        /// <td>The output height in pixels. It must be an even number from 2 to 4,096. The aspect ratio must match AspectRatio.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Fps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The frames per second. Valid values: 1 to 60. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>When width and height are not specified, the resolution is 720 × 1280 for vertical, 1280 × 720 for horizontal, and 720 × 720 for square.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.AutoRepair: Automatic repair</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to attempt to repair recoverable issues. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxRounds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of repair rounds. Valid values: 0 to 5. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowReplaceVisual</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow reselecting footage. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRewriteNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow rewriting the voiceover. Default value: false. Keep it disabled when the original script must be preserved.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRegenerateVoiceover</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow regenerating the voiceover. Default value: false. When explicitly specifying a synthesis model and enabling regeneration, you must specify a matching VoiceId.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When specifying both duration and original script</b>, keep the default repair strategy and provide more available shots than the target duration requires. The job may still fail if the voiceover is too long, the footage is insufficient, or the speed adjustment exceeds the allowed range.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Shots: Storyboard planning</h3>
        /// <para>You can omit the entire Shots object when you only need to specify the duration, aspect ratio, and voice. The availability of the following advanced configurations depends on the current region and enabled capabilities.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ScriptCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of storyboard plans to generate. Valid values: 1 to 10. Default value: 1. It can only be 1 when CreativeScript is provided.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputLanguage</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The output language. Valid values: zh for Chinese (default) and en for English.</td>
        /// </tr>
        /// <tr>
        /// <td>Industry</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The industry name. Default value: &quot;General&quot;. For example, &quot;Apparel&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>CustomPrompt</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Supplementary requirements used only for the storyboard. It must be 1 to 20,000 characters in length. Place full-process requirements in Input.Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Structure</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Lists content segments in order. At least 1 item is required, and no duplicates are allowed. For example, [&quot;Show finished product&quot;,&quot;Operation process&quot;,&quot;Effect comparison&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>fixed sets a fixed target. Do not fill in Min or Max. flexible allows adjustment within a range. Fill in DurationTarget at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Min</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The minimum duration in seconds. When setting a range, ensure 1.5 ≤ Min ≤ DurationTarget ≤ Max ≤ 600.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Max</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The maximum duration in seconds. For example, if the target is 30 seconds, allow 28 to 32 seconds.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Speed</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The estimated voiceover speed for the storyboard. Valid values: Slow, Normal (default), and Fast.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.SpeechRate</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The estimated speech rate multiplier. Valid values: 0.5 to 2. It takes precedence over Speed. To adjust the actual synthesis speed, use Supplement.Voiceover.Speed.</td>
        /// </tr>
        /// <tr>
        /// <td>PlanningStrategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: auto (default), material_first, creative_first, and hybrid.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeFreedom</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The degree of creative freedom. Valid values: conservative, balanced (default), and exploratory.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowSupplement</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow the storyboard to request additional footage. Default value: false. Voiceovers can still be generated when this is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowedSources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Must include provided for your own media. You can add search for retrieval and generate for generation. By default, only your own media is used. When supplementation is enabled, retrieval is allowed by default. You must also configure the corresponding Supplement strategy.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.MediaId</td>
        /// <td>String</td>
        /// <td>Required when Background is set</td>
        /// <td>The media ID of the full-video background image. It cannot be used together with Assemble.BackgroundTemplate.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The scope of the background application. Only FullTimeline is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.FitMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: Contain to display fully (default) and Cover to fill and crop.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Set to Promo to use the promotional preset. If omitted, no preset is specified. EditorialPreset is set separately for each stage.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Deduplication rules for batch generation</b> are placed in Config.Shots.DiversityPolicy. It measures the overlap within the same job based on the time intervals of the source media.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable deduplication. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The effective scope. Only job is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxPairwiseOverlapRatio</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The maximum allowed overlap ratio between any two plans. Valid values: 0 to 1. Default value: 0.2.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxSourceIntervalUses</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of times the same source interval can be used. Valid values: 1 to 10. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>ExemptRequiredSegments</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to exempt required segments. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>OnInsufficient</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When media is insufficient, partial_failure allows some plans to fail (default), and best_effort tries to minimize overlap.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Candidate shot evaluation</b> is placed in Config.Shots.EditorialPolicy. All quantities and durations are integers.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to evaluate the editing suitability of candidate clips. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of candidates to evaluate. Valid values: 1 to 32. Default value: 12.</td>
        /// </tr>
        /// <tr>
        /// <td>InitialCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates to evaluate in the first round. Valid values: 1 to 16. Default value: 6. It cannot exceed MaxCandidates.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxReviewSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum total duration of media to evaluate. Valid values: 1 to 600 seconds. Default value: 180.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxClipSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum evaluation duration for a single candidate. Valid values: 1 to 60 seconds. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>SamplingFps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of frames extracted per second during evaluation. Valid values: 2 to 10. Default value: 4.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Supplement: Media supplementation and synthesized voiceover</h3>
        /// <para>By default, the system retrieves footage from the input media, reuses existing image overlays and music, and does not automatically generate new videos or images. To use a specified voice for the voiceover, simply fill in Config.Voiceover.VoiceId.</para>
        /// <h4>Voiceover: Actual voiceover</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Auto synthesizes on demand (default). ReuseOnly only reuses existing voiceovers. When reusing, pass only Mode and omit Config.Voiceover.VoiceId. You can omit the entire Supplement.Voiceover when voiceover is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>Preset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Adaptive automatically selects a voiceover scheme. It is only used for Auto. You cannot specify VoiceId, Model, Speed, Volume, or SampleRate at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>Required when manually adjusting synthesis parameters</td>
        /// <td>Select Wonder-TTS-2.0 or Wonder-TTS-3.0. It is only used for Auto. If a voice is specified, it must match the model.</td>
        /// </tr>
        /// <tr>
        /// <td>Speed</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis speed multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified. A value greater than 1 speeds up the voiceover.</td>
        /// </tr>
        /// <tr>
        /// <td>Volume</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis volume multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>SampleRate</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The sampling rate in Hz. Valid values: 8000, 16000, 22050, 24000, 32000, 44100, or 48000. Default value: 24000 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config estimates the voiceover duration at a 1.1× speech rate and synthesizes the voiceover. The first parameter is used for shot selection, and the second parameter affects the synthesized audio. The final video will also be adapted to the duration according to DurationFit.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;SpeechRate&quot;: 1.1
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;Mode&quot;: &quot;Auto&quot;,
        ///       &quot;Model&quot;: &quot;Wonder-TTS-3.0&quot;,
        ///       &quot;Speed&quot;: 1.1
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h4>Visual, ImageOverlay, and Music: Media supplementation strategies</h4>
        /// <para>Visual controls the main footage. The default is SearchOnly, with 3 candidates. ImageOverlay controls image overlays, and Music controls the background music in the storyboard. The default for both is ReuseOnly, with 1 candidate. The fields in the following table are written into the corresponding objects, such as Config.Supplement.Visual.Strategy.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Strategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>ReuseOnly reuses only, SearchOnly searches only, SearchThenGenerate searches first and then generates, and GenerateOnly generates only. Music only supports the first two.</td>
        /// </tr>
        /// <tr>
        /// <td>CandidateCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates. Valid values: 1 to 10.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.Sources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for search-only strategies. InputMedia uses input media (default), and SearchLibrary uses the media library. Both can be specified at the same time, but no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.SearchLibraryIds</td>
        /// <td>String[]</td>
        /// <td>Required when SearchLibrary is selected</td>
        /// <td>1 to 20 media library IDs that you have permission to search. No duplicates are allowed. Omit if no media library is selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.AllowedMediaTypes</td>
        /// <td>String[]</td>
        /// <td>Required for generation strategies</td>
        /// <td>Specifies the types that can be generated. For Visual, you can fill in [&quot;video&quot;,&quot;image&quot;] or one of them. For ImageOverlay, you can only fill in [&quot;image&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.ReferenceMediaIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for generation-only strategies. Up to 20 unique generation reference media IDs. Do not use the IDs from Input.ReferenceMedia.</td>
        /// </tr>
        /// </tbody></table>
        /// <h4>GenerationBudget: Generation quota</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>MaxVideoSeconds</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The total number of seconds of video that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxImages</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The total number of images that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxAttemptsPerSlot</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of attempts per media slot. Valid values: 1 to 3. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>When using a generation strategy, set a positive quota for at least one allowed media type. When no generation strategy is used, the video and image quotas must be 0 or omitted. Generation quotas do not apply to repair rounds.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config allows searching the input media when your own media is insufficient, and generates up to two images if footage is still lacking. If only original footage is allowed, omit this configuration.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;MaterialPolicy&quot;: {
        ///       &quot;AllowSupplement&quot;: true,
        ///       &quot;AllowedSources&quot;: [
        ///         &quot;provided&quot;,
        ///         &quot;search&quot;,
        ///         &quot;generate&quot;
        ///       ]
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Visual&quot;: {
        ///       &quot;Strategy&quot;: &quot;SearchThenGenerate&quot;,
        ///       &quot;Search&quot;: {
        ///         &quot;Sources&quot;: [
        ///           &quot;InputMedia&quot;
        ///         ]
        ///       },
        ///       &quot;Generation&quot;: {
        ///         &quot;AllowedMediaTypes&quot;: [
        ///           &quot;image&quot;
        ///         ]
        ///       }
        ///     },
        ///     &quot;GenerationBudget&quot;: {
        ///       &quot;MaxImages&quot;: 2
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Config.Assemble: Editing and output</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>SelectionMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>QualityFirst prioritizes candidates with better quality (default). PreferDiversity prioritizes diversity.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationFit</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>GlobalSpeed assembles first and then adjusts the overall time (default). Speed allows clip speed changes to fit the duration. Constraints edits according to existing duration constraints. When using a fixed duration and preserving the original script, use the default value first.</td>
        /// </tr>
        /// <tr>
        /// <td>RenderEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Default value: true, which renders the final video. Set to false to generate only the timeline. This field is placed in Assemble, while the subtitle switch is placed under Config.</td>
        /// </tr>
        /// <tr>
        /// <td>QualityFailurePolicy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When quality does not meet the standards, DeliverPreview returns a preview if deliverable (default), and Fail marks the job as failed. Errors such as the inability to assemble a timeline may still cause failure.</td>
        /// </tr>
        /// <tr>
        /// <td>PacingPolicy.Style</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The editing pacing. Natural (default) or Fast, which allows denser shot transitions.</td>
        /// </tr>
        /// <tr>
        /// <td>KenBurnsEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to apply slow zoom or pan effects to static images.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundTemplate</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>wanjingyike-v1 is a built-in background. It only supports horizontal and vertical formats. It cannot be used together with the full-video background in the storyboard.</td>
        /// </tr>
        /// <tr>
        /// <td>SourceFraming</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Specifies the framing range for original video intervals. Up to 100 items. Each item must fill in all fields listed below.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeEditing</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Configures visual packaging such as titles and transitions, as well as sound effects.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundMusic</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Specifies or generates background music for the entire video. Do not set this repeatedly if the storyboard has already arranged background music.</td>
        /// </tr>
        /// <tr>
        /// <td>SoundEffects</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Generates foley sounds for on-screen actions.</td>
        /// </tr>
        /// <tr>
        /// <td>EditingKnowledge</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Retrieves editing methods based on specified conditions.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Framing example</b>: In SourceFraming, each item uses MediaId to specify the original video. Start and End are the start and end seconds of the source video, satisfying 0 ≤ Start &lt; End. Intervals for the same media cannot overlap. X and Y are the coordinates of the upper-left corner, ranging from 0 to 1. Width and Height are the width and height ratios, ranging from 0.01 to 1. The rectangle must not exceed the frame. The following object crops the middle 80% width from the 2nd to the 6th second.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{&quot;MediaId&quot;:&quot;4a5f****e297&quot;,&quot;Start&quot;:2,&quot;End&quot;:6,&quot;X&quot;:0.1,&quot;Y&quot;:0,&quot;Width&quot;:0.8,&quot;Height&quot;:1}
        /// </c></pre>
        /// <h4>CreativeEditing: Creative packaging</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Set to true to enable autonomous packaging. If this object is passed but Enabled is omitted in non-reference editing, the default is false. Reference editing enables this by default.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Packaging requirements. Up to 2,000 characters. For example, &quot;Display a concise title only at the beginning&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowedEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Allowed effect categories. No duplicates. Select from the list below when only some effects are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>RequiredEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Required categories. Default is empty. Packaging must be enabled, and the selected items must be within the allowed range.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowVisualTransitions</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow visual transitions. Default is false for normal packaging. It must be enabled when Transition or GraphicTransition is required.</td>
        /// </tr>
        /// <tr>
        /// <td>RequireApplied</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to require the actual application of effects. Default value: false. When enabled, packaging must be enabled and at least one category of effects must be allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreferredEffectIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Preferred effect IDs. Up to 20 unique valid catalog IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Supported effect categories include Title, Motion, Music, SoundEffect, Transition, Sticker, TextMotion, Inset, GraphicTransition, Accent, Layout, LayerComposition, VFX, Filter, and Bubble.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>BackgroundMusic and SoundEffects: Background music and foley</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>Required when this object is specified</td>
        /// <td>Background music supports Reuse or Generate. Foley only supports Generate.</td>
        /// </tr>
        /// <tr>
        /// <td>MediaId</td>
        /// <td>String</td>
        /// <td>Required when reusing music</td>
        /// <td>The media ID of the music you have permission to use. When reusing, omit Model, Brief, and MaxGenerationJobs.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Used only for generation. Supports Wonder-Audio-1.5. If omitted, this model is used.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxGenerationJobs</td>
        /// <td>Integer</td>
        /// <td>Required for generation</td>
        /// <td>The maximum number of jobs for each audio type. The minimum is Shots.ScriptCount, and the maximum is 10. RenderEnabled must be enabled during generation, and MediaId cannot be passed.</td>
        /// </tr>
        /// <tr>
        /// <td>Required</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether this type of audio must be delivered. Default value: true for background music and false for foley.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Can be filled only when generating background music. Up to 1,000 characters. Describes the style of the background music.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowLoop</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to allow looping. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>DuckUnderSpeech</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to automatically lower the music volume during voiceovers. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>When autonomous packaging is enabled at the same time, the allowed effects must include the corresponding Music or SoundEffect. Use Required to control whether it is mandatory, and do not repeat the requirement in RequiredEffects.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>EditingKnowledge: Editing method retrieval</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable this feature. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Query</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The search query. Up to 2,000 characters.</td>
        /// </tr>
        /// <tr>
        /// <td>MethodIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Limits the editing methods. Up to 20 unique method IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Limit</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of returned items. Valid values: 1 to 10. Default value: 5.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Shared options for media supplementation and editing</h3>
        /// <para>The following fields are filled into Config.Supplement or Config.Assemble respectively, and only take effect in the respective stage.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ValidationMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Deferred defers some checks (default). Strict performs strict validation.</td>
        /// </tr>
        /// <tr>
        /// <td>ReviewMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Draft performs draft-level evaluation (default). Full performs full evaluation. It does not exempt media authorization and necessary format validation.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Promo for the promotional preset. The storyboard also supports specifying it separately under Config.Shots.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Reference editing</h3>
        /// <para>When you need to borrow the style of another video, specify the reference video in Input.ReferenceMedia. Do not use the reference video as production media, background, background music, or generation reference image. Keep creative packaging enabled, and do not enable AllowRewriteNarration.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ReferenceMedia.MediaId</td>
        /// <td>String</td>
        /// <td>Required when a reference video is provided</td>
        /// <td>The ID of an independent reference video. It must be 1 to 128 characters in length and contain only letters, numbers, underscores, or hyphens. URLs are not supported.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.StartTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling start time in seconds. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.EndTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling end time in seconds. Must be greater than StartTime.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.Crop</td>
        /// <td>Number[]</td>
        /// <td>No</td>
        /// <td>Fill in the relative frame ratios as [x,y,width,height]. Each value ranges from 0 to 1. Width and height must be greater than 0, and the area must not exceed the boundaries.</td>
        /// </tr>
        /// <tr>
        /// <td>Config.ReferenceEditing is only available when a reference video is provided. When this object is omitted, the system adaptively references all dimensions.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Only Adaptive is supported for adaptive referencing.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Preserves the original voiceover script. Only true is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Dimensions</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Controls each dimension with a Boolean value. When the entire object is omitted, all dimensions are enabled. After filling it in, only dimensions explicitly set to true are enabled. At least 1 item must be selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Priority</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>The dimensions to prioritize. You can only fill in enabled names, and no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Optional dimensions include Typography, VisualEffects, Transitions, Layout, ColorStyle, ShotRhythm, and CameraMotion.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, to borrow only the pacing and transitions, add {&quot;ReferenceMedia&quot;:{&quot;MediaId&quot;:&quot;reference_video_ID&quot;}} to Input, and add the following fields to Config.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;ReferenceEditing&quot;: {
        ///     &quot;Dimensions&quot;: {
        ///       &quot;ShotRhythm&quot;: true,
        ///       &quot;Transitions&quot;: true
        ///     },
        ///     &quot;Priority&quot;: [
        ///       &quot;ShotRhythm&quot;
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMontageJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitMontageJobResponse
        /// </returns>
        public SubmitMontageJobResponse SubmitMontageJob(SubmitMontageJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitMontageJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an intelligent video montage job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submit a single request to generate storyboards, supplement media, and complete editing. The job runs asynchronously and generates a vertical video with voiceover and no automatic subtitles by default.
        /// <b>The IDs in the examples are masked.</b> When making a call, replace values containing **** with actual IDs that you have permission to use. When using the default voice, omit VoiceId.
        /// <b>Quick configuration guide</b></para>
        /// <list type="bullet">
        /// <item><description>To provide only media and requirements, fill in Input.Media and Input.Prompt, and set Config to {}.</description></item>
        /// <item><description>To fix the voiceover script and duration, fill in Input.CreativeScript and Config.DurationTarget. For deduplication across multiple plans, refer to Config.Shots.</description></item>
        /// <item><description>To select a voice or adjust the synthesis speed, refer to Config.Voiceover and Config.Supplement.Voiceover respectively.</description></item>
        /// <item><description>To retrieve only the timeline, adjust the pacing, or add background music, refer to Config.Assemble. To borrow the style of a reference video, refer to the reference editing section at the end.</description></item>
        /// </list>
        /// <h3>First invocation</h3>
        /// <ol>
        /// <item><description>Prepare 1 to 50 videos or images that you have permission to use. Replace the media IDs and URLs in the examples with your own values.</description></item>
        /// <item><description>Paste the corresponding JSON into the <b>Input</b> and <b>Config</b> input boxes in the OpenAPI Explorer. You can leave ProjectId empty for the first creation. When using an SDK, convert each object into a sequence once and pass them to the string parameters with the same names.</description></item>
        /// <item><description>After a successful commit, save the returned JobId and ProjectId. Use the JobId to invoke <a href="https://api.aliyun.com/api/Yike/2026-07-07/GetMontageJob">GetMontageJob</a>. Query the status every 5 to 10 seconds. Queued and Running indicate that the job is still being processed. When the status is Succeeded, parse the JSON array string in MontageJob.ResultUrls to obtain the final video. When the status is Failed, stop polling. For troubleshooting, keep the RequestId, JobId, and MontageJob.Stage.
        /// <b>Simplest request</b>
        /// Fill in the media and editing requirements in Input.</description></item>
        /// </ol>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit a hoodie showcase video, highlight fabric details, and add a Chinese voiceover.&quot;
        /// }
        /// </c></pre>
        /// <para>Config is required. To use the default configurations, set it to {}.</para>
        /// <h3>Example 1: Generate a 10-second vertical video with voiceover based on the original script</h3>
        /// <para><b>Input</b>: The following example uses a mix of media IDs and video URLs. Place the original voiceover script in CreativeScript and the shot requirements in Prompt.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Media&quot;: [
        ///     {
        ///       &quot;MediaId&quot;: &quot;4a5f****e297&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Full-body shot of the hoodie&quot;
        ///     },
        ///     {
        ///       &quot;MediaUrl&quot;: &quot;https://example-bucket.oss-cn-shanghai.aliyuncs.com/sleeve.mp4&quot;,
        ///       &quot;Type&quot;: &quot;video&quot;,
        ///       &quot;Description&quot;: &quot;Close-up of cuffs and fabric&quot;
        ///     }
        ///   ],
        ///   &quot;Prompt&quot;: &quot;Edit according to the original voiceover script. First show the full-body effect, then cut to close-ups of the fabric and cuffs. Use only the provided footage.&quot;,
        ///   &quot;CreativeScript&quot;: &quot;This hoodie has a loose fit, allowing you to raise your arms freely. The fabric is soft and skin-friendly, and the cuffs are gently gathered, making it simple and comfortable for daily wear.&quot;
        /// }
        /// </c></pre>
        /// <para><b>Config</b>: Outputs a 1080 × 1920 video at 30 frames per second. Disabling automatic subtitles preserves the existing text in the original media.</para>
        /// <pre><code class="language-json">{
        ///   &quot;DurationTarget&quot;: 10,
        ///   &quot;AspectRatio&quot;: &quot;9:16&quot;,
        ///   &quot;Voiceover&quot;: {
        ///     &quot;VoiceId&quot;: &quot;long****yue&quot;
        ///   },
        ///   &quot;SubtitleEnabled&quot;: false,
        ///   &quot;OutputMediaConfig&quot;: {
        ///     &quot;Width&quot;: 1080,
        ///     &quot;Height&quot;: 1920,
        ///     &quot;Fps&quot;: 30
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Example 2: Preserve the original audio and retrieve only the editing timeline</h3>
        /// <para>Provide videos with audio in Input.Media, set Input.Prompt to &quot;Preserve the original on-site audio and edit the complete operation process&quot;, and omit CreativeScript. Fill the following object into Config. After the job succeeds, parse MontageJob.Timelines. You do not need to wait for the final video URL.</para>
        /// <pre><code class="language-json">{
        ///   &quot;Voiceover&quot;: {
        ///     &quot;Enabled&quot;: false
        ///   },
        ///   &quot;PreserveOriginalAudio&quot;: true,
        ///   &quot;Assemble&quot;: {
        ///     &quot;RenderEnabled&quot;: false
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Request parameter quick reference</h3>
        /// <para>The following tables list subfields by object. A dot indicates a nested level. For example, Voiceover.Enabled is written as {&quot;Voiceover&quot;:{&quot;Enabled&quot;:false}}. Field names and enum values are case-sensitive. Omit optional fields that are not used, and do not pass null. Write Boolean values as true or false, and do not enclose numbers in quotes.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and method</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Input</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for media and creation requirements. It must include Media and Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Config</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>The JSON string for editing configuration. Set it to {} for the default configurations. Do not leave it empty.</td>
        /// </tr>
        /// <tr>
        /// <td>ProjectId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an existing editing project. It must be 1 to 64 characters in length. If omitted, automatic creation is performed. Use JobId to query the node.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Input: Media and creation requirements</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Media</td>
        /// <td>Object[]</td>
        /// <td>Yes</td>
        /// <td>1 to 50 videos or images. You can use a mix of both. Do not pass the same media repeatedly.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaId</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaUrl</td>
        /// <td>The registered media ID that you have permission to use. It must be 1 to 128 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].MediaUrl</td>
        /// <td>String</td>
        /// <td>Mutually exclusive with MediaId</td>
        /// <td>A readable HTTP or HTTPS direct link to the media. It can be up to 4,096 characters in length. MediaURL is also supported, but the two spellings cannot be used at the same time. HTTPS is recommended. The service imports the media before editing.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Type</td>
        /// <td>String</td>
        /// <td>Required when MediaUrl is passed</td>
        /// <td>Set to video for videos and image for images. It can be omitted when MediaId is used.</td>
        /// </tr>
        /// <tr>
        /// <td>Media[].Description</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Describes the footage. It can be up to 2,000 characters in length. For example, &quot;Model raises arm, close-up of cuffs&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Prompt</td>
        /// <td>String</td>
        /// <td>Yes</td>
        /// <td>1 to 20,000 characters. Specifies the purpose, shot sequence, and pacing. The storyboard, media supplementation, and editing stages all receive this requirement.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeScript</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Specifies the original voiceover script. It must be 1 to 20,000 characters in length. If omitted, the voiceover can be planned based on the Prompt. When a script is provided, Prompt is still required, and ScriptCount can only be 1.</td>
        /// </tr>
        /// <tr>
        /// <td>StructureDescription</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>1 to 20,000 characters. For example, &quot;First demonstrate the pain point, then show the operation, and finally summarize the effect&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>Products</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Product information. Up to 1 item. For example, [{&quot;Title&quot;:&quot;Hooded sweatshirt&quot;,&quot;SellingPoints&quot;:[&quot;Soft&quot;,&quot;Loose fit&quot;]}].</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].Title</td>
        /// <td>String</td>
        /// <td>Required when product is provided</td>
        /// <td>The product name. It must be 1 to 100 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>Products[].SellingPoints</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>A list of selling points. Up to 20 items, each 1 to 200 characters in length.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>The reference video and sampling range. For details, see the &quot;Reference editing&quot; section below.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When using media URLs</b>, make sure that the URL import capability is enabled in the current region. Use direct links that include the domain name and file path, without ports, fragment identifiers, or encoded path separators. Private media must have read permissions, and temporary URLs must remain valid during the import period. Use registered MediaIds whenever possible.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config: Duration, audio, and output specifications</h3>
        /// <para>Default values are used when the fields in the following table are not specified. Advanced configurations for storyboards, media supplementation, and editing are placed in the Shots, Supplement, and Assemble objects respectively.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>DurationTarget</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The target duration in seconds. Valid values: 1.5 to 600. Decimals are supported. When set, the system plans for a fixed duration by default. If omitted, the duration is planned based on the Prompt and media.</td>
        /// </tr>
        /// <tr>
        /// <td>AspectRatio</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The aspect ratio of the final video. Valid values: 9:16 for vertical (default), 16:9 for horizontal, and 1:1 for square.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to arrange a voiceover. Default value: true. Set to false if no voiceover is needed, and omit VoiceId at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.VoiceId</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The ID of an available voice. It must be 1 to 160 characters in length. During automatic voiceover, if no voice, model, or intelligent voice selection is specified, the system uses the default voice.</td>
        /// </tr>
        /// <tr>
        /// <td>SubtitleEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to add voiceover subtitles. Default value: false. Set to true if subtitles are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveOriginalAudio</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to preserve the original audio of the media. Default value: false. When using only the original audio, disable Voiceover.Enabled at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Width</td>
        /// <td>Integer</td>
        /// <td>Required when Height is specified</td>
        /// <td>The output width in pixels. It must be an even number from 2 to 4,096.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Height</td>
        /// <td>Integer</td>
        /// <td>Required when Width is specified</td>
        /// <td>The output height in pixels. It must be an even number from 2 to 4,096. The aspect ratio must match AspectRatio.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputMediaConfig.Fps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The frames per second. Valid values: 1 to 60. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>When width and height are not specified, the resolution is 720 × 1280 for vertical, 1280 × 720 for horizontal, and 720 × 720 for square.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.AutoRepair: Automatic repair</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to attempt to repair recoverable issues. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxRounds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of repair rounds. Valid values: 0 to 5. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowReplaceVisual</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow reselecting footage. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRewriteNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow rewriting the voiceover. Default value: false. Keep it disabled when the original script must be preserved.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowRegenerateVoiceover</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow regenerating the voiceover. Default value: false. When explicitly specifying a synthesis model and enabling regeneration, you must specify a matching VoiceId.</td>
        /// </tr>
        /// <tr>
        /// <td><b>When specifying both duration and original script</b>, keep the default repair strategy and provide more available shots than the target duration requires. The job may still fail if the voiceover is too long, the footage is insufficient, or the speed adjustment exceeds the allowed range.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Shots: Storyboard planning</h3>
        /// <para>You can omit the entire Shots object when you only need to specify the duration, aspect ratio, and voice. The availability of the following advanced configurations depends on the current region and enabled capabilities.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ScriptCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of storyboard plans to generate. Valid values: 1 to 10. Default value: 1. It can only be 1 when CreativeScript is provided.</td>
        /// </tr>
        /// <tr>
        /// <td>OutputLanguage</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The output language. Valid values: zh for Chinese (default) and en for English.</td>
        /// </tr>
        /// <tr>
        /// <td>Industry</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The industry name. Default value: &quot;General&quot;. For example, &quot;Apparel&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>CustomPrompt</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Supplementary requirements used only for the storyboard. It must be 1 to 20,000 characters in length. Place full-process requirements in Input.Prompt.</td>
        /// </tr>
        /// <tr>
        /// <td>Structure</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Lists content segments in order. At least 1 item is required, and no duplicates are allowed. For example, [&quot;Show finished product&quot;,&quot;Operation process&quot;,&quot;Effect comparison&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>fixed sets a fixed target. Do not fill in Min or Max. flexible allows adjustment within a range. Fill in DurationTarget at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Min</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The minimum duration in seconds. When setting a range, ensure 1.5 ≤ Min ≤ DurationTarget ≤ Max ≤ 600.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationPolicy.Max</td>
        /// <td>Number</td>
        /// <td>Required when flexible is used</td>
        /// <td>The maximum duration in seconds. For example, if the target is 30 seconds, allow 28 to 32 seconds.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.Speed</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The estimated voiceover speed for the storyboard. Valid values: Slow, Normal (default), and Fast.</td>
        /// </tr>
        /// <tr>
        /// <td>Voiceover.SpeechRate</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The estimated speech rate multiplier. Valid values: 0.5 to 2. It takes precedence over Speed. To adjust the actual synthesis speed, use Supplement.Voiceover.Speed.</td>
        /// </tr>
        /// <tr>
        /// <td>PlanningStrategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: auto (default), material_first, creative_first, and hybrid.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeFreedom</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The degree of creative freedom. Valid values: conservative, balanced (default), and exploratory.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowSupplement</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow the storyboard to request additional footage. Default value: false. Voiceovers can still be generated when this is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>MaterialPolicy.AllowedSources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Must include provided for your own media. You can add search for retrieval and generate for generation. By default, only your own media is used. When supplementation is enabled, retrieval is allowed by default. You must also configure the corresponding Supplement strategy.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.MediaId</td>
        /// <td>String</td>
        /// <td>Required when Background is set</td>
        /// <td>The media ID of the full-video background image. It cannot be used together with Assemble.BackgroundTemplate.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The scope of the background application. Only FullTimeline is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Background.FitMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Valid values: Contain to display fully (default) and Cover to fill and crop.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Set to Promo to use the promotional preset. If omitted, no preset is specified. EditorialPreset is set separately for each stage.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Deduplication rules for batch generation</b> are placed in Config.Shots.DiversityPolicy. It measures the overlap within the same job based on the time intervals of the source media.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable deduplication. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Scope</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The effective scope. Only job is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxPairwiseOverlapRatio</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The maximum allowed overlap ratio between any two plans. Valid values: 0 to 1. Default value: 0.2.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxSourceIntervalUses</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of times the same source interval can be used. Valid values: 1 to 10. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>ExemptRequiredSegments</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to exempt required segments. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>OnInsufficient</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When media is insufficient, partial_failure allows some plans to fail (default), and best_effort tries to minimize overlap.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Candidate shot evaluation</b> is placed in Config.Shots.EditorialPolicy. All quantities and durations are integers.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to evaluate the editing suitability of candidate clips. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of candidates to evaluate. Valid values: 1 to 32. Default value: 12.</td>
        /// </tr>
        /// <tr>
        /// <td>InitialCandidates</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates to evaluate in the first round. Valid values: 1 to 16. Default value: 6. It cannot exceed MaxCandidates.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxReviewSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum total duration of media to evaluate. Valid values: 1 to 600 seconds. Default value: 180.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxClipSeconds</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum evaluation duration for a single candidate. Valid values: 1 to 60 seconds. Default value: 30.</td>
        /// </tr>
        /// <tr>
        /// <td>SamplingFps</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of frames extracted per second during evaluation. Valid values: 2 to 10. Default value: 4.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Config.Supplement: Media supplementation and synthesized voiceover</h3>
        /// <para>By default, the system retrieves footage from the input media, reuses existing image overlays and music, and does not automatically generate new videos or images. To use a specified voice for the voiceover, simply fill in Config.Voiceover.VoiceId.</para>
        /// <h4>Voiceover: Actual voiceover</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Auto synthesizes on demand (default). ReuseOnly only reuses existing voiceovers. When reusing, pass only Mode and omit Config.Voiceover.VoiceId. You can omit the entire Supplement.Voiceover when voiceover is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td>Preset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Adaptive automatically selects a voiceover scheme. It is only used for Auto. You cannot specify VoiceId, Model, Speed, Volume, or SampleRate at the same time.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>Required when manually adjusting synthesis parameters</td>
        /// <td>Select Wonder-TTS-2.0 or Wonder-TTS-3.0. It is only used for Auto. If a voice is specified, it must match the model.</td>
        /// </tr>
        /// <tr>
        /// <td>Speed</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis speed multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified. A value greater than 1 speeds up the voiceover.</td>
        /// </tr>
        /// <tr>
        /// <td>Volume</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The synthesis volume multiplier. Valid values: 0.5 to 2. Default value: 1 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>SampleRate</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The sampling rate in Hz. Valid values: 8000, 16000, 22050, 24000, 32000, 44100, or 48000. Default value: 24000 when a model is specified.</td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config estimates the voiceover duration at a 1.1× speech rate and synthesizes the voiceover. The first parameter is used for shot selection, and the second parameter affects the synthesized audio. The final video will also be adapted to the duration according to DurationFit.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;SpeechRate&quot;: 1.1
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Voiceover&quot;: {
        ///       &quot;Mode&quot;: &quot;Auto&quot;,
        ///       &quot;Model&quot;: &quot;Wonder-TTS-3.0&quot;,
        ///       &quot;Speed&quot;: 1.1
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h4>Visual, ImageOverlay, and Music: Media supplementation strategies</h4>
        /// <para>Visual controls the main footage. The default is SearchOnly, with 3 candidates. ImageOverlay controls image overlays, and Music controls the background music in the storyboard. The default for both is ReuseOnly, with 1 candidate. The fields in the following table are written into the corresponding objects, such as Config.Supplement.Visual.Strategy.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Strategy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>ReuseOnly reuses only, SearchOnly searches only, SearchThenGenerate searches first and then generates, and GenerateOnly generates only. Music only supports the first two.</td>
        /// </tr>
        /// <tr>
        /// <td>CandidateCount</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of candidates. Valid values: 1 to 10.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.Sources</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for search-only strategies. InputMedia uses input media (default), and SearchLibrary uses the media library. Both can be specified at the same time, but no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Search.SearchLibraryIds</td>
        /// <td>String[]</td>
        /// <td>Required when SearchLibrary is selected</td>
        /// <td>1 to 20 media library IDs that you have permission to search. No duplicates are allowed. Omit if no media library is selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.AllowedMediaTypes</td>
        /// <td>String[]</td>
        /// <td>Required for generation strategies</td>
        /// <td>Specifies the types that can be generated. For Visual, you can fill in [&quot;video&quot;,&quot;image&quot;] or one of them. For ImageOverlay, you can only fill in [&quot;image&quot;].</td>
        /// </tr>
        /// <tr>
        /// <td>Generation.ReferenceMediaIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Can be filled for generation-only strategies. Up to 20 unique generation reference media IDs. Do not use the IDs from Input.ReferenceMedia.</td>
        /// </tr>
        /// </tbody></table>
        /// <h4>GenerationBudget: Generation quota</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>MaxVideoSeconds</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The total number of seconds of video that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxImages</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The total number of images that can be generated. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxAttemptsPerSlot</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The maximum number of attempts per media slot. Valid values: 1 to 3. Default value: 2.</td>
        /// </tr>
        /// <tr>
        /// <td>When using a generation strategy, set a positive quota for at least one allowed media type. When no generation strategy is used, the video and image quotas must be 0 or omitted. Generation quotas do not apply to repair rounds.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, the following Config allows searching the input media when your own media is insufficient, and generates up to two images if footage is still lacking. If only original footage is allowed, omit this configuration.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;Shots&quot;: {
        ///     &quot;MaterialPolicy&quot;: {
        ///       &quot;AllowSupplement&quot;: true,
        ///       &quot;AllowedSources&quot;: [
        ///         &quot;provided&quot;,
        ///         &quot;search&quot;,
        ///         &quot;generate&quot;
        ///       ]
        ///     }
        ///   },
        ///   &quot;Supplement&quot;: {
        ///     &quot;Visual&quot;: {
        ///       &quot;Strategy&quot;: &quot;SearchThenGenerate&quot;,
        ///       &quot;Search&quot;: {
        ///         &quot;Sources&quot;: [
        ///           &quot;InputMedia&quot;
        ///         ]
        ///       },
        ///       &quot;Generation&quot;: {
        ///         &quot;AllowedMediaTypes&quot;: [
        ///           &quot;image&quot;
        ///         ]
        ///       }
        ///     },
        ///     &quot;GenerationBudget&quot;: {
        ///       &quot;MaxImages&quot;: 2
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>Config.Assemble: Editing and output</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>SelectionMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>QualityFirst prioritizes candidates with better quality (default). PreferDiversity prioritizes diversity.</td>
        /// </tr>
        /// <tr>
        /// <td>DurationFit</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>GlobalSpeed assembles first and then adjusts the overall time (default). Speed allows clip speed changes to fit the duration. Constraints edits according to existing duration constraints. When using a fixed duration and preserving the original script, use the default value first.</td>
        /// </tr>
        /// <tr>
        /// <td>RenderEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Default value: true, which renders the final video. Set to false to generate only the timeline. This field is placed in Assemble, while the subtitle switch is placed under Config.</td>
        /// </tr>
        /// <tr>
        /// <td>QualityFailurePolicy</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>When quality does not meet the standards, DeliverPreview returns a preview if deliverable (default), and Fail marks the job as failed. Errors such as the inability to assemble a timeline may still cause failure.</td>
        /// </tr>
        /// <tr>
        /// <td>PacingPolicy.Style</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The editing pacing. Natural (default) or Fast, which allows denser shot transitions.</td>
        /// </tr>
        /// <tr>
        /// <td>KenBurnsEnabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to apply slow zoom or pan effects to static images.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundTemplate</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>wanjingyike-v1 is a built-in background. It only supports horizontal and vertical formats. It cannot be used together with the full-video background in the storyboard.</td>
        /// </tr>
        /// <tr>
        /// <td>SourceFraming</td>
        /// <td>Object[]</td>
        /// <td>No</td>
        /// <td>Specifies the framing range for original video intervals. Up to 100 items. Each item must fill in all fields listed below.</td>
        /// </tr>
        /// <tr>
        /// <td>CreativeEditing</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Configures visual packaging such as titles and transitions, as well as sound effects.</td>
        /// </tr>
        /// <tr>
        /// <td>BackgroundMusic</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Specifies or generates background music for the entire video. Do not set this repeatedly if the storyboard has already arranged background music.</td>
        /// </tr>
        /// <tr>
        /// <td>SoundEffects</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Generates foley sounds for on-screen actions.</td>
        /// </tr>
        /// <tr>
        /// <td>EditingKnowledge</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Retrieves editing methods based on specified conditions.</td>
        /// </tr>
        /// <tr>
        /// <td><b>Framing example</b>: In SourceFraming, each item uses MediaId to specify the original video. Start and End are the start and end seconds of the source video, satisfying 0 ≤ Start &lt; End. Intervals for the same media cannot overlap. X and Y are the coordinates of the upper-left corner, ranging from 0 to 1. Width and Height are the width and height ratios, ranging from 0.01 to 1. The rectangle must not exceed the frame. The following object crops the middle 80% width from the 2nd to the 6th second.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{&quot;MediaId&quot;:&quot;4a5f****e297&quot;,&quot;Start&quot;:2,&quot;End&quot;:6,&quot;X&quot;:0.1,&quot;Y&quot;:0,&quot;Width&quot;:0.8,&quot;Height&quot;:1}
        /// </c></pre>
        /// <h4>CreativeEditing: Creative packaging</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Set to true to enable autonomous packaging. If this object is passed but Enabled is omitted in non-reference editing, the default is false. Reference editing enables this by default.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Packaging requirements. Up to 2,000 characters. For example, &quot;Display a concise title only at the beginning&quot;.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowedEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Allowed effect categories. No duplicates. Select from the list below when only some effects are needed.</td>
        /// </tr>
        /// <tr>
        /// <td>RequiredEffects</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Required categories. Default is empty. Packaging must be enabled, and the selected items must be within the allowed range.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowVisualTransitions</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to allow visual transitions. Default is false for normal packaging. It must be enabled when Transition or GraphicTransition is required.</td>
        /// </tr>
        /// <tr>
        /// <td>RequireApplied</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to require the actual application of effects. Default value: false. When enabled, packaging must be enabled and at least one category of effects must be allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>PreferredEffectIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Preferred effect IDs. Up to 20 unique valid catalog IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Supported effect categories include Title, Motion, Music, SoundEffect, Transition, Sticker, TextMotion, Inset, GraphicTransition, Accent, Layout, LayerComposition, VFX, Filter, and Bubble.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>BackgroundMusic and SoundEffects: Background music and foley</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>Required when this object is specified</td>
        /// <td>Background music supports Reuse or Generate. Foley only supports Generate.</td>
        /// </tr>
        /// <tr>
        /// <td>MediaId</td>
        /// <td>String</td>
        /// <td>Required when reusing music</td>
        /// <td>The media ID of the music you have permission to use. When reusing, omit Model, Brief, and MaxGenerationJobs.</td>
        /// </tr>
        /// <tr>
        /// <td>Model</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Used only for generation. Supports Wonder-Audio-1.5. If omitted, this model is used.</td>
        /// </tr>
        /// <tr>
        /// <td>MaxGenerationJobs</td>
        /// <td>Integer</td>
        /// <td>Required for generation</td>
        /// <td>The maximum number of jobs for each audio type. The minimum is Shots.ScriptCount, and the maximum is 10. RenderEnabled must be enabled during generation, and MediaId cannot be passed.</td>
        /// </tr>
        /// <tr>
        /// <td>Required</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether this type of audio must be delivered. Default value: true for background music and false for foley.</td>
        /// </tr>
        /// <tr>
        /// <td>Brief</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Can be filled only when generating background music. Up to 1,000 characters. Describes the style of the background music.</td>
        /// </tr>
        /// <tr>
        /// <td>AllowLoop</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to allow looping. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>DuckUnderSpeech</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Can be filled only for background music. Specifies whether to automatically lower the music volume during voiceovers. Default value: true.</td>
        /// </tr>
        /// <tr>
        /// <td>When autonomous packaging is enabled at the same time, the allowed effects must include the corresponding Music or SoundEffect. Use Required to control whether it is mandatory, and do not repeat the requirement in RequiredEffects.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <h4>EditingKnowledge: Editing method retrieval</h4>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Enabled</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Specifies whether to enable this feature. Default value: false.</td>
        /// </tr>
        /// <tr>
        /// <td>Query</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>The search query. Up to 2,000 characters.</td>
        /// </tr>
        /// <tr>
        /// <td>MethodIds</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>Limits the editing methods. Up to 20 unique method IDs.</td>
        /// </tr>
        /// <tr>
        /// <td>Limit</td>
        /// <td>Integer</td>
        /// <td>No</td>
        /// <td>The number of returned items. Valid values: 1 to 10. Default value: 5.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Shared options for media supplementation and editing</h3>
        /// <para>The following fields are filled into Config.Supplement or Config.Assemble respectively, and only take effect in the respective stage.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ValidationMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Deferred defers some checks (default). Strict performs strict validation.</td>
        /// </tr>
        /// <tr>
        /// <td>ReviewMode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Draft performs draft-level evaluation (default). Full performs full evaluation. It does not exempt media authorization and necessary format validation.</td>
        /// </tr>
        /// <tr>
        /// <td>EditorialPreset</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Promo for the promotional preset. The storyboard also supports specifying it separately under Config.Shots.</td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Reference editing</h3>
        /// <para>When you need to borrow the style of another video, specify the reference video in Input.ReferenceMedia. Do not use the reference video as production media, background, background music, or generation reference image. Keep creative packaging enabled, and do not enable AllowRewriteNarration.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Purpose and usage</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>ReferenceMedia.MediaId</td>
        /// <td>String</td>
        /// <td>Required when a reference video is provided</td>
        /// <td>The ID of an independent reference video. It must be 1 to 128 characters in length and contain only letters, numbers, underscores, or hyphens. URLs are not supported.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.StartTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling start time in seconds. Must be non-negative. Default value: 0.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.EndTime</td>
        /// <td>Number</td>
        /// <td>No</td>
        /// <td>The sampling end time in seconds. Must be greater than StartTime.</td>
        /// </tr>
        /// <tr>
        /// <td>ReferenceMedia.Crop</td>
        /// <td>Number[]</td>
        /// <td>No</td>
        /// <td>Fill in the relative frame ratios as [x,y,width,height]. Each value ranges from 0 to 1. Width and height must be greater than 0, and the area must not exceed the boundaries.</td>
        /// </tr>
        /// <tr>
        /// <td>Config.ReferenceEditing is only available when a reference video is provided. When this object is omitted, the system adaptively references all dimensions.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>Field</td>
        /// <td>Type</td>
        /// <td>Required</td>
        /// <td>Purpose and usage</td>
        /// </tr>
        /// <tr>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// <td>---</td>
        /// </tr>
        /// <tr>
        /// <td>Mode</td>
        /// <td>String</td>
        /// <td>No</td>
        /// <td>Only Adaptive is supported for adaptive referencing.</td>
        /// </tr>
        /// <tr>
        /// <td>PreserveNarration</td>
        /// <td>Boolean</td>
        /// <td>No</td>
        /// <td>Preserves the original voiceover script. Only true is supported.</td>
        /// </tr>
        /// <tr>
        /// <td>Dimensions</td>
        /// <td>Object</td>
        /// <td>No</td>
        /// <td>Controls each dimension with a Boolean value. When the entire object is omitted, all dimensions are enabled. After filling it in, only dimensions explicitly set to true are enabled. At least 1 item must be selected.</td>
        /// </tr>
        /// <tr>
        /// <td>Priority</td>
        /// <td>String[]</td>
        /// <td>No</td>
        /// <td>The dimensions to prioritize. You can only fill in enabled names, and no duplicates are allowed.</td>
        /// </tr>
        /// <tr>
        /// <td>Optional dimensions include Typography, VisualEffects, Transitions, Layout, ColorStyle, ShotRhythm, and CameraMotion.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td>For example, to borrow only the pacing and transitions, add {&quot;ReferenceMedia&quot;:{&quot;MediaId&quot;:&quot;reference_video_ID&quot;}} to Input, and add the following fields to Config.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;ReferenceEditing&quot;: {
        ///     &quot;Dimensions&quot;: {
        ///       &quot;ShotRhythm&quot;: true,
        ///       &quot;Transitions&quot;: true
        ///     },
        ///     &quot;Priority&quot;: [
        ///       &quot;ShotRhythm&quot;
        ///     ]
        ///   }
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitMontageJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitMontageJobResponse
        /// </returns>
        public async Task<SubmitMontageJobResponse> SubmitMontageJobAsync(SubmitMontageJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitMontageJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a final video composition task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardComposeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardComposeResponse
        /// </returns>
        public SubmitStoryboardComposeResponse SubmitStoryboardComposeWithOptions(SubmitStoryboardComposeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ComposeParams))
            {
                query["ComposeParams"] = request.ComposeParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardCompose",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardComposeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a final video composition task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardComposeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardComposeResponse
        /// </returns>
        public async Task<SubmitStoryboardComposeResponse> SubmitStoryboardComposeWithOptionsAsync(SubmitStoryboardComposeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ComposeParams))
            {
                query["ComposeParams"] = request.ComposeParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardCompose",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardComposeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a final video composition task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardComposeRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardComposeResponse
        /// </returns>
        public SubmitStoryboardComposeResponse SubmitStoryboardCompose(SubmitStoryboardComposeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitStoryboardComposeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a final video composition task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardComposeRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardComposeResponse
        /// </returns>
        public async Task<SubmitStoryboardComposeResponse> SubmitStoryboardComposeAsync(SubmitStoryboardComposeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitStoryboardComposeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits materials for batch generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardMaterialGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardMaterialGenerateResponse
        /// </returns>
        public SubmitStoryboardMaterialGenerateResponse SubmitStoryboardMaterialGenerateWithOptions(SubmitStoryboardMaterialGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GenerateType))
            {
                query["GenerateType"] = request.GenerateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaterialIds))
            {
                query["MaterialIds"] = request.MaterialIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardMaterialGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardMaterialGenerateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits materials for batch generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardMaterialGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardMaterialGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardMaterialGenerateResponse> SubmitStoryboardMaterialGenerateWithOptionsAsync(SubmitStoryboardMaterialGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GenerateType))
            {
                query["GenerateType"] = request.GenerateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaterialIds))
            {
                query["MaterialIds"] = request.MaterialIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardMaterialGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardMaterialGenerateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits materials for batch generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardMaterialGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardMaterialGenerateResponse
        /// </returns>
        public SubmitStoryboardMaterialGenerateResponse SubmitStoryboardMaterialGenerate(SubmitStoryboardMaterialGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitStoryboardMaterialGenerateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits materials for batch generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardMaterialGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardMaterialGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardMaterialGenerateResponse> SubmitStoryboardMaterialGenerateAsync(SubmitStoryboardMaterialGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitStoryboardMaterialGenerateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a storyboard shot script generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardScriptGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardScriptGenerateResponse
        /// </returns>
        public SubmitStoryboardScriptGenerateResponse SubmitStoryboardScriptGenerateWithOptions(SubmitStoryboardScriptGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AvatarPortrait))
            {
                query["AvatarPortrait"] = request.AvatarPortrait;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationTargetSeconds))
            {
                query["DurationTargetSeconds"] = request.DurationTargetSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAvatar))
            {
                query["EnableAvatar"] = request.EnableAvatar;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OverwriteShots))
            {
                query["OverwriteShots"] = request.OverwriteShots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptParams))
            {
                query["ScriptParams"] = request.ScriptParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptType))
            {
                query["ScriptType"] = request.ScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TextContent))
            {
                query["TextContent"] = request.TextContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TextType))
            {
                query["TextType"] = request.TextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMaterials))
            {
                query["UserMaterials"] = request.UserMaterials;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardScriptGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardScriptGenerateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a storyboard shot script generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardScriptGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardScriptGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardScriptGenerateResponse> SubmitStoryboardScriptGenerateWithOptionsAsync(SubmitStoryboardScriptGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AvatarPortrait))
            {
                query["AvatarPortrait"] = request.AvatarPortrait;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationTargetSeconds))
            {
                query["DurationTargetSeconds"] = request.DurationTargetSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAvatar))
            {
                query["EnableAvatar"] = request.EnableAvatar;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OverwriteShots))
            {
                query["OverwriteShots"] = request.OverwriteShots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptParams))
            {
                query["ScriptParams"] = request.ScriptParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScriptType))
            {
                query["ScriptType"] = request.ScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TextContent))
            {
                query["TextContent"] = request.TextContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TextType))
            {
                query["TextType"] = request.TextType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMaterials))
            {
                query["UserMaterials"] = request.UserMaterials;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardScriptGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardScriptGenerateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a storyboard shot script generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardScriptGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardScriptGenerateResponse
        /// </returns>
        public SubmitStoryboardScriptGenerateResponse SubmitStoryboardScriptGenerate(SubmitStoryboardScriptGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitStoryboardScriptGenerateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a storyboard shot script generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardScriptGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardScriptGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardScriptGenerateResponse> SubmitStoryboardScriptGenerateAsync(SubmitStoryboardScriptGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitStoryboardScriptGenerateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch shot generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardShotGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardShotGenerateResponse
        /// </returns>
        public SubmitStoryboardShotGenerateResponse SubmitStoryboardShotGenerateWithOptions(SubmitStoryboardShotGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mode))
            {
                query["Mode"] = request.Mode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                query["Params"] = request.Params;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotIds))
            {
                query["ShotIds"] = request.ShotIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardShotGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardShotGenerateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch shot generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardShotGenerateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardShotGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardShotGenerateResponse> SubmitStoryboardShotGenerateWithOptionsAsync(SubmitStoryboardShotGenerateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mode))
            {
                query["Mode"] = request.Mode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                query["Params"] = request.Params;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotIds))
            {
                query["ShotIds"] = request.ShotIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitStoryboardShotGenerate",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitStoryboardShotGenerateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch shot generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardShotGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardShotGenerateResponse
        /// </returns>
        public SubmitStoryboardShotGenerateResponse SubmitStoryboardShotGenerate(SubmitStoryboardShotGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitStoryboardShotGenerateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch shot generation.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitStoryboardShotGenerateRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitStoryboardShotGenerateResponse
        /// </returns>
        public async Task<SubmitStoryboardShotGenerateResponse> SubmitStoryboardShotGenerateAsync(SubmitStoryboardShotGenerateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitStoryboardShotGenerateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video character replacement job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs an asynchronous commit for a video character replacement node. First, call PrecheckVideoCharacterReplaceJob with the same AppId and AppParams to check the input materials.
        /// A returned JobId only indicates that the node has been submitted, not that it has been completed. Use GetVideoCharacterReplaceJob or BatchGetVideoCharacterReplaceJobs to query the status and output results. ProjectId is used to specify a project, and FolderId is used to specify a file folder.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCharacterReplaceJobResponse
        /// </returns>
        public SubmitVideoCharacterReplaceJobResponse SubmitVideoCharacterReplaceJobWithOptions(SubmitVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                body["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppParams))
            {
                body["AppParams"] = request.AppParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FolderId))
            {
                body["FolderId"] = request.FolderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                body["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoCharacterReplaceJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video character replacement job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs an asynchronous commit for a video character replacement node. First, call PrecheckVideoCharacterReplaceJob with the same AppId and AppParams to check the input materials.
        /// A returned JobId only indicates that the node has been submitted, not that it has been completed. Use GetVideoCharacterReplaceJob or BatchGetVideoCharacterReplaceJobs to query the status and output results. ProjectId is used to specify a project, and FolderId is used to specify a file folder.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoCharacterReplaceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<SubmitVideoCharacterReplaceJobResponse> SubmitVideoCharacterReplaceJobWithOptionsAsync(SubmitVideoCharacterReplaceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                body["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppParams))
            {
                body["AppParams"] = request.AppParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FolderId))
            {
                body["FolderId"] = request.FolderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                body["ProjectId"] = request.ProjectId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoCharacterReplaceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoCharacterReplaceJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video character replacement job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs an asynchronous commit for a video character replacement node. First, call PrecheckVideoCharacterReplaceJob with the same AppId and AppParams to check the input materials.
        /// A returned JobId only indicates that the node has been submitted, not that it has been completed. Use GetVideoCharacterReplaceJob or BatchGetVideoCharacterReplaceJobs to query the status and output results. ProjectId is used to specify a project, and FolderId is used to specify a file folder.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCharacterReplaceJobResponse
        /// </returns>
        public SubmitVideoCharacterReplaceJobResponse SubmitVideoCharacterReplaceJob(SubmitVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoCharacterReplaceJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video character replacement job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Performs an asynchronous commit for a video character replacement node. First, call PrecheckVideoCharacterReplaceJob with the same AppId and AppParams to check the input materials.
        /// A returned JobId only indicates that the node has been submitted, not that it has been completed. Use GetVideoCharacterReplaceJob or BatchGetVideoCharacterReplaceJobs to query the status and output results. ProjectId is used to specify a project, and FolderId is used to specify a file folder.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoCharacterReplaceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCharacterReplaceJobResponse
        /// </returns>
        public async Task<SubmitVideoCharacterReplaceJobResponse> SubmitVideoCharacterReplaceJobAsync(SubmitVideoCharacterReplaceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoCharacterReplaceJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoCreativeGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCreativeGenerationJobResponse
        /// </returns>
        public SubmitVideoCreativeGenerationJobResponse SubmitVideoCreativeGenerationJobWithOptions(SubmitVideoCreativeGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AvatarData))
            {
                query["AvatarData"] = request.AvatarData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputLanguages))
            {
                query["OutputLanguages"] = request.OutputLanguages;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneType))
            {
                query["SceneType"] = request.SceneType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMaterials))
            {
                query["UserMaterials"] = request.UserMaterials;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithSubtitles))
            {
                query["WithSubtitles"] = request.WithSubtitles;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoCreativeGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoCreativeGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoCreativeGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCreativeGenerationJobResponse
        /// </returns>
        public async Task<SubmitVideoCreativeGenerationJobResponse> SubmitVideoCreativeGenerationJobWithOptionsAsync(SubmitVideoCreativeGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AspectRatio))
            {
                query["AspectRatio"] = request.AspectRatio;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AvatarData))
            {
                query["AvatarData"] = request.AvatarData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OutputLanguages))
            {
                query["OutputLanguages"] = request.OutputLanguages;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneType))
            {
                query["SceneType"] = request.SceneType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMaterials))
            {
                query["UserMaterials"] = request.UserMaterials;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithSubtitles))
            {
                query["WithSubtitles"] = request.WithSubtitles;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoCreativeGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoCreativeGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoCreativeGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCreativeGenerationJobResponse
        /// </returns>
        public SubmitVideoCreativeGenerationJobResponse SubmitVideoCreativeGenerationJob(SubmitVideoCreativeGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoCreativeGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video creative generation job.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoCreativeGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoCreativeGenerationJobResponse
        /// </returns>
        public async Task<SubmitVideoCreativeGenerationJobResponse> SubmitVideoCreativeGenerationJobAsync(SubmitVideoCreativeGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoCreativeGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video text erasure task that supports full-area erasure, time ranges, and specified regions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video text erasure task. The input can be an accessible video URL or a Yike video media asset ID. You can configure the erasure time range and text region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoDetextJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoDetextJobResponse
        /// </returns>
        public SubmitVideoDetextJobResponse SubmitVideoDetextJobWithOptions(SubmitVideoDetextJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                body["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                body["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                body["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoDetextJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoDetextJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video text erasure task that supports full-area erasure, time ranges, and specified regions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video text erasure task. The input can be an accessible video URL or a Yike video media asset ID. You can configure the erasure time range and text region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoDetextJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoDetextJobResponse
        /// </returns>
        public async Task<SubmitVideoDetextJobResponse> SubmitVideoDetextJobWithOptionsAsync(SubmitVideoDetextJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                body["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                body["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                body["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoDetextJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoDetextJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video text erasure task that supports full-area erasure, time ranges, and specified regions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video text erasure task. The input can be an accessible video URL or a Yike video media asset ID. You can configure the erasure time range and text region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoDetextJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoDetextJobResponse
        /// </returns>
        public SubmitVideoDetextJobResponse SubmitVideoDetextJob(SubmitVideoDetextJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoDetextJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video text erasure task that supports full-area erasure, time ranges, and specified regions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video text erasure task. The input can be an accessible video URL or a Yike video media asset ID. You can configure the erasure time range and text region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoDetextJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoDetextJobResponse
        /// </returns>
        public async Task<SubmitVideoDetextJobResponse> SubmitVideoDetextJobAsync(SubmitVideoDetextJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoDetextJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoEnhanceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoEnhanceJobResponse
        /// </returns>
        public SubmitVideoEnhanceJobResponse SubmitVideoEnhanceJobWithOptions(SubmitVideoEnhanceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Height))
            {
                query["Height"] = request.Height;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                query["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetShortEdge))
            {
                query["TargetShortEdge"] = request.TargetShortEdge;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Width))
            {
                query["Width"] = request.Width;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoEnhanceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoEnhanceJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoEnhanceJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoEnhanceJobResponse
        /// </returns>
        public async Task<SubmitVideoEnhanceJobResponse> SubmitVideoEnhanceJobWithOptionsAsync(SubmitVideoEnhanceJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Height))
            {
                query["Height"] = request.Height;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParams))
            {
                query["JobParams"] = request.JobParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                query["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetShortEdge))
            {
                query["TargetShortEdge"] = request.TargetShortEdge;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                query["UserData"] = request.UserData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Width))
            {
                query["Width"] = request.Width;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoEnhanceJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoEnhanceJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoEnhanceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoEnhanceJobResponse
        /// </returns>
        public SubmitVideoEnhanceJobResponse SubmitVideoEnhanceJob(SubmitVideoEnhanceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoEnhanceJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video enhancement task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoEnhanceJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoEnhanceJobResponse
        /// </returns>
        public async Task<SubmitVideoEnhanceJobResponse> SubmitVideoEnhanceJobAsync(SubmitVideoEnhanceJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoEnhanceJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoGenerationJobResponse
        /// </returns>
        public SubmitVideoGenerationJobResponse SubmitVideoGenerationJobWithOptions(SubmitVideoGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                query["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaProcessing))
            {
                query["MediaProcessing"] = request.MediaProcessing;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                query["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scene))
            {
                query["Scene"] = request.Scene;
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
                Action = "SubmitVideoGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoGenerationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoGenerationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoGenerationJobResponse
        /// </returns>
        public async Task<SubmitVideoGenerationJobResponse> SubmitVideoGenerationJobWithOptionsAsync(SubmitVideoGenerationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                query["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                query["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaProcessing))
            {
                query["MediaProcessing"] = request.MediaProcessing;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["Model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.N))
            {
                query["N"] = request.N;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                query["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Resolution))
            {
                query["Resolution"] = request.Resolution;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scene))
            {
                query["Scene"] = request.Scene;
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
                Action = "SubmitVideoGenerationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoGenerationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoGenerationJobResponse
        /// </returns>
        public SubmitVideoGenerationJobResponse SubmitVideoGenerationJob(SubmitVideoGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoGenerationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits a video generation task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitVideoGenerationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoGenerationJobResponse
        /// </returns>
        public async Task<SubmitVideoGenerationJobResponse> SubmitVideoGenerationJobAsync(SubmitVideoGenerationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoGenerationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoRemakeRenderJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoRemakeRenderJobResponse
        /// </returns>
        public SubmitVideoRemakeRenderJobResponse SubmitVideoRemakeRenderJobWithOptions(SubmitVideoRemakeRenderJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemakeParams))
            {
                query["RemakeParams"] = request.RemakeParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemakeType))
            {
                query["RemakeType"] = request.RemakeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RenderParams))
            {
                query["RenderParams"] = request.RenderParams;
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
                Action = "SubmitVideoRemakeRenderJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoRemakeRenderJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoRemakeRenderJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoRemakeRenderJobResponse
        /// </returns>
        public async Task<SubmitVideoRemakeRenderJobResponse> SubmitVideoRemakeRenderJobWithOptionsAsync(SubmitVideoRemakeRenderJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                query["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemakeParams))
            {
                query["RemakeParams"] = request.RemakeParams;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemakeType))
            {
                query["RemakeType"] = request.RemakeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RenderParams))
            {
                query["RenderParams"] = request.RenderParams;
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
                Action = "SubmitVideoRemakeRenderJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoRemakeRenderJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoRemakeRenderJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoRemakeRenderJobResponse
        /// </returns>
        public SubmitVideoRemakeRenderJobResponse SubmitVideoRemakeRenderJob(SubmitVideoRemakeRenderJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoRemakeRenderJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits the original video, product information, optional avatar materials, and rendering parameters in a single request to asynchronously perform content understanding, creative script generation, and video rendering, and uses the returned JobId to call GetVideoRemakeRenderJob to query the progress and the final video.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoRemakeRenderJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoRemakeRenderJobResponse
        /// </returns>
        public async Task<SubmitVideoRemakeRenderJobResponse> SubmitVideoRemakeRenderJobAsync(SubmitVideoRemakeRenderJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoRemakeRenderJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video translation task that supports subtitle translation, voice translation, primary subtitle erasure, and on-screen text translation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video translation task. The input supports a media URL or a Yike media asset ID. The task parameters are used to select the source language, target language, and the translation capabilities to enable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoTranslationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoTranslationJobResponse
        /// </returns>
        public SubmitVideoTranslationJobResponse SubmitVideoTranslationJobWithOptions(SubmitVideoTranslationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                body["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                body["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                body["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                body["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoTranslationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoTranslationJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video translation task that supports subtitle translation, voice translation, primary subtitle erasure, and on-screen text translation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video translation task. The input supports a media URL or a Yike media asset ID. The task parameters are used to select the source language, target language, and the translation capabilities to enable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoTranslationJobRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoTranslationJobResponse
        /// </returns>
        public async Task<SubmitVideoTranslationJobResponse> SubmitVideoTranslationJobWithOptionsAsync(SubmitVideoTranslationJobRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                body["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Input))
            {
                body["Input"] = request.Input;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobParameters))
            {
                body["JobParameters"] = request.JobParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobType))
            {
                body["JobType"] = request.JobType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Output))
            {
                body["Output"] = request.Output;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                body["Title"] = request.Title;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserData))
            {
                body["UserData"] = request.UserData;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitVideoTranslationJob",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitVideoTranslationJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video translation task that supports subtitle translation, voice translation, primary subtitle erasure, and on-screen text translation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video translation task. The input supports a media URL or a Yike media asset ID. The task parameters are used to select the source language, target language, and the translation capabilities to enable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoTranslationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoTranslationJobResponse
        /// </returns>
        public SubmitVideoTranslationJobResponse SubmitVideoTranslationJob(SubmitVideoTranslationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SubmitVideoTranslationJobWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous video translation task that supports subtitle translation, voice translation, primary subtitle erasure, and on-screen text translation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous video translation task. The input supports a media URL or a Yike media asset ID. The task parameters are used to select the source language, target language, and the translation capabilities to enable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SubmitVideoTranslationJobRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitVideoTranslationJobResponse
        /// </returns>
        public async Task<SubmitVideoTranslationJobResponse> SubmitVideoTranslationJobAsync(SubmitVideoTranslationJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SubmitVideoTranslationJobWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you create a media asset category, you can call this operation to update the name of the category by specifying its ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAssetCategoryResponse
        /// </returns>
        public UpdateAssetCategoryResponse UpdateAssetCategoryWithOptions(UpdateAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryName))
            {
                query["CategoryName"] = request.CategoryName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAssetCategoryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you create a media asset category, you can call this operation to update the name of the category by specifying its ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAssetCategoryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAssetCategoryResponse
        /// </returns>
        public async Task<UpdateAssetCategoryResponse> UpdateAssetCategoryWithOptionsAsync(UpdateAssetCategoryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryName))
            {
                query["CategoryName"] = request.CategoryName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAssetCategory",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAssetCategoryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you create a media asset category, you can call this operation to update the name of the category by specifying its ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAssetCategoryResponse
        /// </returns>
        public UpdateAssetCategoryResponse UpdateAssetCategory(UpdateAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateAssetCategoryWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a media asset category.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After you create a media asset category, you can call this operation to update the name of the category by specifying its ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateAssetCategoryRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAssetCategoryResponse
        /// </returns>
        public async Task<UpdateAssetCategoryResponse> UpdateAssetCategoryAsync(UpdateAssetCategoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateAssetCategoryWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateInfiniteCanvasResponse
        /// </returns>
        public UpdateInfiniteCanvasResponse UpdateInfiniteCanvasWithOptions(UpdateInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverUrl))
            {
                query["CoverUrl"] = request.CoverUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateInfiniteCanvasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateInfiniteCanvasRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateInfiniteCanvasResponse
        /// </returns>
        public async Task<UpdateInfiniteCanvasResponse> UpdateInfiniteCanvasWithOptionsAsync(UpdateInfiniteCanvasRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CanvasId))
            {
                query["CanvasId"] = request.CanvasId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverUrl))
            {
                query["CoverUrl"] = request.CoverUrl;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateInfiniteCanvas",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateInfiniteCanvasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateInfiniteCanvasResponse
        /// </returns>
        public UpdateInfiniteCanvasResponse UpdateInfiniteCanvas(UpdateInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateInfiniteCanvasWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of an infinite canvas.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateInfiniteCanvasRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateInfiniteCanvasResponse
        /// </returns>
        public async Task<UpdateInfiniteCanvasResponse> UpdateInfiniteCanvasAsync(UpdateInfiniteCanvasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateInfiniteCanvasWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates media asset information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMediaResponse
        /// </returns>
        public UpdateMediaResponse UpdateMediaWithOptions(UpdateMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppendTags))
            {
                query["AppendTags"] = request.AppendTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverURL))
            {
                query["CoverURL"] = request.CoverURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DynamicMetaData))
            {
                query["DynamicMetaData"] = request.DynamicMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaTags))
            {
                query["MediaTags"] = request.MediaTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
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
                Action = "UpdateMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMediaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates media asset information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMediaRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMediaResponse
        /// </returns>
        public async Task<UpdateMediaResponse> UpdateMediaWithOptionsAsync(UpdateMediaRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppendTags))
            {
                query["AppendTags"] = request.AppendTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BizConfig))
            {
                query["BizConfig"] = request.BizConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CategoryId))
            {
                query["CategoryId"] = request.CategoryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CoverURL))
            {
                query["CoverURL"] = request.CoverURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DynamicMetaData))
            {
                query["DynamicMetaData"] = request.DynamicMetaData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InputURL))
            {
                query["InputURL"] = request.InputURL;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaId))
            {
                query["MediaId"] = request.MediaId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MediaTags))
            {
                query["MediaTags"] = request.MediaTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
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
                Action = "UpdateMedia",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMediaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates media asset information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMediaResponse
        /// </returns>
        public UpdateMediaResponse UpdateMedia(UpdateMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateMediaWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates media asset information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <para>This API queries media asset content understanding jobs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMediaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMediaResponse
        /// </returns>
        public async Task<UpdateMediaResponse> UpdateMediaAsync(UpdateMediaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateMediaWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the name of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the name of a project based on the ProjectId and uses Title to specify the new name. This operation only supports modifying the name and does not support modifying the description or cover image. The caller must have edit permissions for the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectResponse
        /// </returns>
        public UpdateProjectResponse UpdateProjectWithOptions(UpdateProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the name of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the name of a project based on the ProjectId and uses Title to specify the new name. This operation only supports modifying the name and does not support modifying the description or cover image. The caller must have edit permissions for the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateProjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectResponse
        /// </returns>
        public async Task<UpdateProjectResponse> UpdateProjectWithOptionsAsync(UpdateProjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Title))
            {
                query["Title"] = request.Title;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProject",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the name of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the name of a project based on the ProjectId and uses Title to specify the new name. This operation only supports modifying the name and does not support modifying the description or cover image. The caller must have edit permissions for the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectResponse
        /// </returns>
        public UpdateProjectResponse UpdateProject(UpdateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateProjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the name of a project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the name of a project based on the ProjectId and uses Title to specify the new name. This operation only supports modifying the name and does not support modifying the description or cover image. The caller must have edit permissions for the project.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectResponse
        /// </returns>
        public async Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateProjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the material.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardMaterialRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardMaterialResponse
        /// </returns>
        public UpdateStoryboardMaterialResponse UpdateStoryboardMaterialWithOptions(UpdateStoryboardMaterialRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Materials))
            {
                query["Materials"] = request.Materials;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateStoryboardMaterial",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateStoryboardMaterialResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the material.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardMaterialRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardMaterialResponse
        /// </returns>
        public async Task<UpdateStoryboardMaterialResponse> UpdateStoryboardMaterialWithOptionsAsync(UpdateStoryboardMaterialRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Materials))
            {
                query["Materials"] = request.Materials;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateStoryboardMaterial",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateStoryboardMaterialResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the material.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardMaterialRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardMaterialResponse
        /// </returns>
        public UpdateStoryboardMaterialResponse UpdateStoryboardMaterial(UpdateStoryboardMaterialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateStoryboardMaterialWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the material.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardMaterialRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardMaterialResponse
        /// </returns>
        public async Task<UpdateStoryboardMaterialResponse> UpdateStoryboardMaterialAsync(UpdateStoryboardMaterialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateStoryboardMaterialWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a shot.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardShotRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardShotResponse
        /// </returns>
        public UpdateStoryboardShotResponse UpdateStoryboardShotWithOptions(UpdateStoryboardShotRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationSeconds))
            {
                query["DurationSeconds"] = request.DurationSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotDesc))
            {
                query["ShotDesc"] = request.ShotDesc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotId))
            {
                query["ShotId"] = request.ShotId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateStoryboardShot",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateStoryboardShotResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a shot.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardShotRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardShotResponse
        /// </returns>
        public async Task<UpdateStoryboardShotResponse> UpdateStoryboardShotWithOptionsAsync(UpdateStoryboardShotRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationSeconds))
            {
                query["DurationSeconds"] = request.DurationSeconds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotDesc))
            {
                query["ShotDesc"] = request.ShotDesc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShotId))
            {
                query["ShotId"] = request.ShotId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StoryboardId))
            {
                query["StoryboardId"] = request.StoryboardId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateStoryboardShot",
                Version = "2026-07-07",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateStoryboardShotResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a shot.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardShotRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardShotResponse
        /// </returns>
        public UpdateStoryboardShotResponse UpdateStoryboardShot(UpdateStoryboardShotRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateStoryboardShotWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a shot.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateStoryboardShotRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateStoryboardShotResponse
        /// </returns>
        public async Task<UpdateStoryboardShotResponse> UpdateStoryboardShotAsync(UpdateStoryboardShotRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateStoryboardShotWithOptionsAsync(request, runtime);
        }

    }
}
