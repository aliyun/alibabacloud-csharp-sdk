// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.OssSddp20240222.Models;

namespace AlibabaCloud.SDK.OssSddp20240222
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "OssSddp";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("osssddp", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Queries the version information of Sensitive Data Discovery and Protection (SDDP).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSddpVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSddpVersionResponse
        /// </returns>
        public GetSddpVersionResponse GetSddpVersionWithOptions(GetSddpVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSddpVersion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSddpVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the version information of Sensitive Data Discovery and Protection (SDDP).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSddpVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSddpVersionResponse
        /// </returns>
        public async Task<GetSddpVersionResponse> GetSddpVersionWithOptionsAsync(GetSddpVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSddpVersion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSddpVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the version information of Sensitive Data Discovery and Protection (SDDP).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSddpVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSddpVersionResponse
        /// </returns>
        public GetSddpVersionResponse GetSddpVersion(GetSddpVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSddpVersionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the version information of Sensitive Data Discovery and Protection (SDDP).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSddpVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSddpVersionResponse
        /// </returns>
        public async Task<GetSddpVersionResponse> GetSddpVersionAsync(GetSddpVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSddpVersionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates multiple OSS console recognition tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpBatchCreateTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpBatchCreateTasksResponse
        /// </returns>
        public SddpBatchCreateTasksResponse SddpBatchCreateTasksWithOptions(SddpBatchCreateTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketList))
            {
                query["BucketList"] = request.BucketList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpBatchCreateTasks",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpBatchCreateTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates multiple OSS console recognition tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpBatchCreateTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpBatchCreateTasksResponse
        /// </returns>
        public async Task<SddpBatchCreateTasksResponse> SddpBatchCreateTasksWithOptionsAsync(SddpBatchCreateTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketList))
            {
                query["BucketList"] = request.BucketList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpBatchCreateTasks",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpBatchCreateTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates multiple OSS console recognition tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpBatchCreateTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpBatchCreateTasksResponse
        /// </returns>
        public SddpBatchCreateTasksResponse SddpBatchCreateTasks(SddpBatchCreateTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpBatchCreateTasksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates multiple OSS console recognition tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpBatchCreateTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpBatchCreateTasksResponse
        /// </returns>
        public async Task<SddpBatchCreateTasksResponse> SddpBatchCreateTasksAsync(SddpBatchCreateTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpBatchCreateTasksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a service-linked role for Sensitive Data Discovery and Protection has been created for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If the role does not exist, Exists returns false. Call SddpCreateServiceLinkedRole to create the role.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCheckServiceLinkedRoleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCheckServiceLinkedRoleResponse
        /// </returns>
        public SddpCheckServiceLinkedRoleResponse SddpCheckServiceLinkedRoleWithOptions(SddpCheckServiceLinkedRoleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCheckServiceLinkedRole",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCheckServiceLinkedRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a service-linked role for Sensitive Data Discovery and Protection has been created for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If the role does not exist, Exists returns false. Call SddpCreateServiceLinkedRole to create the role.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCheckServiceLinkedRoleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCheckServiceLinkedRoleResponse
        /// </returns>
        public async Task<SddpCheckServiceLinkedRoleResponse> SddpCheckServiceLinkedRoleWithOptionsAsync(SddpCheckServiceLinkedRoleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCheckServiceLinkedRole",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCheckServiceLinkedRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a service-linked role for Sensitive Data Discovery and Protection has been created for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If the role does not exist, Exists returns false. Call SddpCreateServiceLinkedRole to create the role.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCheckServiceLinkedRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCheckServiceLinkedRoleResponse
        /// </returns>
        public SddpCheckServiceLinkedRoleResponse SddpCheckServiceLinkedRole(SddpCheckServiceLinkedRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpCheckServiceLinkedRoleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Checks whether a service-linked role for Sensitive Data Discovery and Protection has been created for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>If the role does not exist, Exists returns false. Call SddpCreateServiceLinkedRole to create the role.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCheckServiceLinkedRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCheckServiceLinkedRoleResponse
        /// </returns>
        public async Task<SddpCheckServiceLinkedRoleResponse> SddpCheckServiceLinkedRoleAsync(SddpCheckServiceLinkedRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpCheckServiceLinkedRoleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a service-linked role for Sensitive Data Discovery and Protection for the current account to allow the service to access authorized OSS resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The caller must have the permissions to create the service-linked role. You can call SddpCheckServiceLinkedRole to check whether the role already exists.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateServiceLinkedRoleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateServiceLinkedRoleResponse
        /// </returns>
        public SddpCreateServiceLinkedRoleResponse SddpCreateServiceLinkedRoleWithOptions(SddpCreateServiceLinkedRoleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCreateServiceLinkedRole",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCreateServiceLinkedRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a service-linked role for Sensitive Data Discovery and Protection for the current account to allow the service to access authorized OSS resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The caller must have the permissions to create the service-linked role. You can call SddpCheckServiceLinkedRole to check whether the role already exists.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateServiceLinkedRoleRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateServiceLinkedRoleResponse
        /// </returns>
        public async Task<SddpCreateServiceLinkedRoleResponse> SddpCreateServiceLinkedRoleWithOptionsAsync(SddpCreateServiceLinkedRoleRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCreateServiceLinkedRole",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCreateServiceLinkedRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a service-linked role for Sensitive Data Discovery and Protection for the current account to allow the service to access authorized OSS resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The caller must have the permissions to create the service-linked role. You can call SddpCheckServiceLinkedRole to check whether the role already exists.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateServiceLinkedRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateServiceLinkedRoleResponse
        /// </returns>
        public SddpCreateServiceLinkedRoleResponse SddpCreateServiceLinkedRole(SddpCreateServiceLinkedRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpCreateServiceLinkedRoleWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a service-linked role for Sensitive Data Discovery and Protection for the current account to allow the service to access authorized OSS resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The caller must have the permissions to create the service-linked role. You can call SddpCheckServiceLinkedRole to check whether the role already exists.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateServiceLinkedRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateServiceLinkedRoleResponse
        /// </returns>
        public async Task<SddpCreateServiceLinkedRoleResponse> SddpCreateServiceLinkedRoleAsync(SddpCreateServiceLinkedRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpCreateServiceLinkedRoleWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a periodic sensitive data detection task for a specified OSS bucket and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The scan configuration applies to the bucket specified in the request. If the bucket already has a task of this type, the operation returns the existing task ID. You can call SddpGetTask to query the task or call SddpModifyTask to modify the scan scope and scheduling configuration.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateTaskResponse
        /// </returns>
        public SddpCreateTaskResponse SddpCreateTaskWithOptions(SddpCreateTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCreateTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCreateTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a periodic sensitive data detection task for a specified OSS bucket and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The scan configuration applies to the bucket specified in the request. If the bucket already has a task of this type, the operation returns the existing task ID. You can call SddpGetTask to query the task or call SddpModifyTask to modify the scan scope and scheduling configuration.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateTaskResponse
        /// </returns>
        public async Task<SddpCreateTaskResponse> SddpCreateTaskWithOptionsAsync(SddpCreateTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpCreateTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpCreateTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a periodic sensitive data detection task for a specified OSS bucket and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The scan configuration applies to the bucket specified in the request. If the bucket already has a task of this type, the operation returns the existing task ID. You can call SddpGetTask to query the task or call SddpModifyTask to modify the scan scope and scheduling configuration.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateTaskResponse
        /// </returns>
        public SddpCreateTaskResponse SddpCreateTask(SddpCreateTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpCreateTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a periodic sensitive data detection task for a specified OSS bucket and returns the task ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The scan configuration applies to the bucket specified in the request. If the bucket already has a task of this type, the operation returns the existing task ID. You can call SddpGetTask to query the task or call SddpModifyTask to modify the scan scope and scheduling configuration.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpCreateTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpCreateTaskResponse
        /// </returns>
        public async Task<SddpCreateTaskResponse> SddpCreateTaskAsync(SddpCreateTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpCreateTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the periodic recognition task for a specified OSS bucket and revokes the data security authorization for the bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deleting a task also clears associated subtasks and execution records. If the bucket does not have a corresponding task, the API operation still returns a success response. To temporarily suspend scheduling, use SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDeleteTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpDeleteTaskResponse
        /// </returns>
        public SddpDeleteTaskResponse SddpDeleteTaskWithOptions(SddpDeleteTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpDeleteTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpDeleteTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the periodic recognition task for a specified OSS bucket and revokes the data security authorization for the bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deleting a task also clears associated subtasks and execution records. If the bucket does not have a corresponding task, the API operation still returns a success response. To temporarily suspend scheduling, use SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDeleteTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpDeleteTaskResponse
        /// </returns>
        public async Task<SddpDeleteTaskResponse> SddpDeleteTaskWithOptionsAsync(SddpDeleteTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpDeleteTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpDeleteTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the periodic recognition task for a specified OSS bucket and revokes the data security authorization for the bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deleting a task also clears associated subtasks and execution records. If the bucket does not have a corresponding task, the API operation still returns a success response. To temporarily suspend scheduling, use SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDeleteTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpDeleteTaskResponse
        /// </returns>
        public SddpDeleteTaskResponse SddpDeleteTask(SddpDeleteTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpDeleteTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the periodic recognition task for a specified OSS bucket and revokes the data security authorization for the bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deleting a task also clears associated subtasks and execution records. If the bucket does not have a corresponding task, the API operation still returns a success response. To temporarily suspend scheduling, use SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDeleteTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpDeleteTaskResponse
        /// </returns>
        public async Task<SddpDeleteTaskResponse> SddpDeleteTaskAsync(SddpDeleteTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpDeleteTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates an asynchronous commit for sensitive data recognition on a specified OSS object, or queries the recognition results of a previous commit by result ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When submitting a task, specify BucketRegionId, BucketName, and ObjectKey, and omit ResultId. Save the returned ResultId and call this operation to query the results by using the same account, region, bucket, and object name. You can continue to query the results when State is PROCESSING, read Result when State is SUCCESS, and read ErrorMessage when State is FAILED. Result status records are retained for 24 hours.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDetectOssObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpDetectOssObjectResponse
        /// </returns>
        public SddpDetectOssObjectResponse SddpDetectOssObjectWithOptions(SddpDetectOssObjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectKey))
            {
                query["ObjectKey"] = request.ObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultId))
            {
                query["ResultId"] = request.ResultId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpDetectOssObject",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpDetectOssObjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates an asynchronous commit for sensitive data recognition on a specified OSS object, or queries the recognition results of a previous commit by result ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When submitting a task, specify BucketRegionId, BucketName, and ObjectKey, and omit ResultId. Save the returned ResultId and call this operation to query the results by using the same account, region, bucket, and object name. You can continue to query the results when State is PROCESSING, read Result when State is SUCCESS, and read ErrorMessage when State is FAILED. Result status records are retained for 24 hours.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDetectOssObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpDetectOssObjectResponse
        /// </returns>
        public async Task<SddpDetectOssObjectResponse> SddpDetectOssObjectWithOptionsAsync(SddpDetectOssObjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectKey))
            {
                query["ObjectKey"] = request.ObjectKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResultId))
            {
                query["ResultId"] = request.ResultId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpDetectOssObject",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpDetectOssObjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates an asynchronous commit for sensitive data recognition on a specified OSS object, or queries the recognition results of a previous commit by result ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When submitting a task, specify BucketRegionId, BucketName, and ObjectKey, and omit ResultId. Save the returned ResultId and call this operation to query the results by using the same account, region, bucket, and object name. You can continue to query the results when State is PROCESSING, read Result when State is SUCCESS, and read ErrorMessage when State is FAILED. Result status records are retained for 24 hours.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDetectOssObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpDetectOssObjectResponse
        /// </returns>
        public SddpDetectOssObjectResponse SddpDetectOssObject(SddpDetectOssObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpDetectOssObjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates an asynchronous commit for sensitive data recognition on a specified OSS object, or queries the recognition results of a previous commit by result ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When submitting a task, specify BucketRegionId, BucketName, and ObjectKey, and omit ResultId. Save the returned ResultId and call this operation to query the results by using the same account, region, bucket, and object name. You can continue to query the results when State is PROCESSING, read Result when State is SUCCESS, and read ErrorMessage when State is FAILED. Result status records are retained for 24 hours.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpDetectOssObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpDetectOssObjectResponse
        /// </returns>
        public async Task<SddpDetectOssObjectResponse> SddpDetectOssObjectAsync(SddpDetectOssObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpDetectOssObjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the name and actual region of a specified OSS bucket in the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries bucket metadata from OSS by using a service-linked role. Use the returned RegionId to call subsequent recognition tasks or dashboard operations.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketInfoResponse
        /// </returns>
        public SddpGetBucketInfoResponse SddpGetBucketInfoWithOptions(SddpGetBucketInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetBucketInfo",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetBucketInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the name and actual region of a specified OSS bucket in the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries bucket metadata from OSS by using a service-linked role. Use the returned RegionId to call subsequent recognition tasks or dashboard operations.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketInfoResponse
        /// </returns>
        public async Task<SddpGetBucketInfoResponse> SddpGetBucketInfoWithOptionsAsync(SddpGetBucketInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetBucketInfo",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetBucketInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the name and actual region of a specified OSS bucket in the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries bucket metadata from OSS by using a service-linked role. Use the returned RegionId to call subsequent recognition tasks or dashboard operations.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketInfoResponse
        /// </returns>
        public SddpGetBucketInfoResponse SddpGetBucketInfo(SddpGetBucketInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetBucketInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the name and actual region of a specified OSS bucket in the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries bucket metadata from OSS by using a service-linked role. Use the returned RegionId to call subsequent recognition tasks or dashboard operations.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketInfoResponse
        /// </returns>
        public async Task<SddpGetBucketInfoResponse> SddpGetBucketInfoAsync(SddpGetBucketInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetBucketInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recognition summary of a specified OSS bucket, including the number of objects, sensitive data, rule hits, model tags, and scan usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculated based on the OSS recognition results in the specified region, where each object is subject to its latest recognition result. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes, and the units of aiTextUsed and aiImageUsed are the number of calls. If available is false, the usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketStatisticsResponse
        /// </returns>
        public SddpGetBucketStatisticsResponse SddpGetBucketStatisticsWithOptions(SddpGetBucketStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetBucketStatistics",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetBucketStatisticsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recognition summary of a specified OSS bucket, including the number of objects, sensitive data, rule hits, model tags, and scan usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculated based on the OSS recognition results in the specified region, where each object is subject to its latest recognition result. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes, and the units of aiTextUsed and aiImageUsed are the number of calls. If available is false, the usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketStatisticsResponse
        /// </returns>
        public async Task<SddpGetBucketStatisticsResponse> SddpGetBucketStatisticsWithOptionsAsync(SddpGetBucketStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetBucketStatistics",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetBucketStatisticsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recognition summary of a specified OSS bucket, including the number of objects, sensitive data, rule hits, model tags, and scan usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculated based on the OSS recognition results in the specified region, where each object is subject to its latest recognition result. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes, and the units of aiTextUsed and aiImageUsed are the number of calls. If available is false, the usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketStatisticsResponse
        /// </returns>
        public SddpGetBucketStatisticsResponse SddpGetBucketStatistics(SddpGetBucketStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetBucketStatisticsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recognition summary of a specified OSS bucket, including the number of objects, sensitive data, rule hits, model tags, and scan usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculated based on the OSS recognition results in the specified region, where each object is subject to its latest recognition result. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes, and the units of aiTextUsed and aiImageUsed are the number of calls. If available is false, the usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetBucketStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetBucketStatisticsResponse
        /// </returns>
        public async Task<SddpGetBucketStatisticsResponse> SddpGetBucketStatisticsAsync(SddpGetBucketStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetBucketStatisticsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the OSS recognition overview for a specified region of the current account, including asset counts, rule hits, file categorization, trends, and recognition usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates data based on OSS recognition results in the specified region. Each object is evaluated based on its latest recognition result. The aggregation scope is the specified region. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes. The units of aiTextUsed and aiImageUsed are API calls. If available is false, usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetDataDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetDataDashboardResponse
        /// </returns>
        public SddpGetDataDashboardResponse SddpGetDataDashboardWithOptions(SddpGetDataDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetDataDashboard",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetDataDashboardResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the OSS recognition overview for a specified region of the current account, including asset counts, rule hits, file categorization, trends, and recognition usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates data based on OSS recognition results in the specified region. Each object is evaluated based on its latest recognition result. The aggregation scope is the specified region. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes. The units of aiTextUsed and aiImageUsed are API calls. If available is false, usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetDataDashboardRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetDataDashboardResponse
        /// </returns>
        public async Task<SddpGetDataDashboardResponse> SddpGetDataDashboardWithOptionsAsync(SddpGetDataDashboardRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetDataDashboard",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetDataDashboardResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the OSS recognition overview for a specified region of the current account, including asset counts, rule hits, file categorization, trends, and recognition usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates data based on OSS recognition results in the specified region. Each object is evaluated based on its latest recognition result. The aggregation scope is the specified region. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes. The units of aiTextUsed and aiImageUsed are API calls. If available is false, usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetDataDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetDataDashboardResponse
        /// </returns>
        public SddpGetDataDashboardResponse SddpGetDataDashboard(SddpGetDataDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetDataDashboardWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the OSS recognition overview for a specified region of the current account, including asset counts, rule hits, file categorization, trends, and recognition usage.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates data based on OSS recognition results in the specified region. Each object is evaluated based on its latest recognition result. The aggregation scope is the specified region. Usage is calculated in UTC+8, comparing the cumulative usage of the current month with that of the previous full calendar month. The unit of textDetectSize is bytes. The units of aiTextUsed and aiImageUsed are API calls. If available is false, usage data is temporarily unavailable.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetDataDashboardRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetDataDashboardResponse
        /// </returns>
        public async Task<SddpGetDataDashboardResponse> SddpGetDataDashboardAsync(SddpGetDataDashboardRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetDataDashboardWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of rule hits in the latest recognition result of a specified OSS object.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can obtain the object name by calling SddpListObjects. This operation reads existing results. To submit a new single-file recognition task, call SddpDetectOssObject.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetObjectResponse
        /// </returns>
        public SddpGetObjectResponse SddpGetObjectWithOptions(SddpGetObjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectName))
            {
                query["ObjectName"] = request.ObjectName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetObject",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetObjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of rule hits in the latest recognition result of a specified OSS object.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can obtain the object name by calling SddpListObjects. This operation reads existing results. To submit a new single-file recognition task, call SddpDetectOssObject.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetObjectRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetObjectResponse
        /// </returns>
        public async Task<SddpGetObjectResponse> SddpGetObjectWithOptionsAsync(SddpGetObjectRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectName))
            {
                query["ObjectName"] = request.ObjectName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetObject",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetObjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of rule hits in the latest recognition result of a specified OSS object.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can obtain the object name by calling SddpListObjects. This operation reads existing results. To submit a new single-file recognition task, call SddpDetectOssObject.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetObjectResponse
        /// </returns>
        public SddpGetObjectResponse SddpGetObject(SddpGetObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetObjectWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of rule hits in the latest recognition result of a specified OSS object.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can obtain the object name by calling SddpListObjects. This operation reads existing results. To submit a new single-file recognition task, call SddpDetectOssObject.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetObjectResponse
        /// </returns>
        public async Task<SddpGetObjectResponse> SddpGetObjectAsync(SddpGetObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetObjectWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and last run time of a recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Locates a recognition task by region and bucket. If no corresponding task is created, the task details are empty. If an ID is provided, it must match the task of the specified bucket.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTaskResponse
        /// </returns>
        public SddpGetTaskResponse SddpGetTaskWithOptions(SddpGetTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and last run time of a recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Locates a recognition task by region and bucket. If no corresponding task is created, the task details are empty. If an ID is provided, it must match the task of the specified bucket.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTaskResponse
        /// </returns>
        public async Task<SddpGetTaskResponse> SddpGetTaskWithOptionsAsync(SddpGetTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and last run time of a recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Locates a recognition task by region and bucket. If no corresponding task is created, the task details are empty. If an ID is provided, it must match the task of the specified bucket.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTaskResponse
        /// </returns>
        public SddpGetTaskResponse SddpGetTask(SddpGetTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and last run time of a recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Locates a recognition task by region and bucket. If no corresponding task is created, the task details are empty. If an ID is provided, it must match the task of the specified bucket.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTaskResponse
        /// </returns>
        public async Task<SddpGetTaskResponse> SddpGetTaskAsync(SddpGetTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the categories, recognition models, and model switches of the built-in new national standard recognition template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Returns the categories and recognition models in the fixed OSS template. You can call SddpUpdateTemplateRuleStatus by using a model ID to modify the model switch or the AI recognition switch.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTemplateResponse
        /// </returns>
        public SddpGetTemplateResponse SddpGetTemplateWithOptions(SddpGetTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetTemplate",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetTemplateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the categories, recognition models, and model switches of the built-in new national standard recognition template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Returns the categories and recognition models in the fixed OSS template. You can call SddpUpdateTemplateRuleStatus by using a model ID to modify the model switch or the AI recognition switch.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTemplateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTemplateResponse
        /// </returns>
        public async Task<SddpGetTemplateResponse> SddpGetTemplateWithOptionsAsync(SddpGetTemplateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpGetTemplate",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpGetTemplateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the categories, recognition models, and model switches of the built-in new national standard recognition template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Returns the categories and recognition models in the fixed OSS template. You can call SddpUpdateTemplateRuleStatus by using a model ID to modify the model switch or the AI recognition switch.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTemplateResponse
        /// </returns>
        public SddpGetTemplateResponse SddpGetTemplate(SddpGetTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpGetTemplateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the categories, recognition models, and model switches of the built-in new national standard recognition template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Returns the categories and recognition models in the fixed OSS template. You can call SddpUpdateTemplateRuleStatus by using a model ID to modify the model switch or the AI recognition switch.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpGetTemplateRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpGetTemplateResponse
        /// </returns>
        public async Task<SddpGetTemplateResponse> SddpGetTemplateAsync(SddpGetTemplateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpGetTemplateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of OSS buckets that have been synchronized in a specified region and filters the results by name and Data Security Center authorization status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The authorization status is based on whether an OSS identification task exists for the bucket. Paused tasks still retain authorization. For newly created buckets, you can call SddpSyncAssets to trigger asset synchronization and then query the synchronized records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListBucketStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListBucketStatusResponse
        /// </returns>
        public SddpListBucketStatusResponse SddpListBucketStatusWithOptions(SddpListBucketStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthStatus))
            {
                query["AuthStatus"] = request.AuthStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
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
                Action = "SddpListBucketStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListBucketStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of OSS buckets that have been synchronized in a specified region and filters the results by name and Data Security Center authorization status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The authorization status is based on whether an OSS identification task exists for the bucket. Paused tasks still retain authorization. For newly created buckets, you can call SddpSyncAssets to trigger asset synchronization and then query the synchronized records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListBucketStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListBucketStatusResponse
        /// </returns>
        public async Task<SddpListBucketStatusResponse> SddpListBucketStatusWithOptionsAsync(SddpListBucketStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthStatus))
            {
                query["AuthStatus"] = request.AuthStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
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
                Action = "SddpListBucketStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListBucketStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of OSS buckets that have been synchronized in a specified region and filters the results by name and Data Security Center authorization status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The authorization status is based on whether an OSS identification task exists for the bucket. Paused tasks still retain authorization. For newly created buckets, you can call SddpSyncAssets to trigger asset synchronization and then query the synchronized records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListBucketStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListBucketStatusResponse
        /// </returns>
        public SddpListBucketStatusResponse SddpListBucketStatus(SddpListBucketStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListBucketStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query of OSS buckets that have been synchronized in a specified region and filters the results by name and Data Security Center authorization status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The authorization status is based on whether an OSS identification task exists for the bucket. Paused tasks still retain authorization. For newly created buckets, you can call SddpSyncAssets to trigger asset synchronization and then query the synchronized records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListBucketStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListBucketStatusResponse
        /// </returns>
        public async Task<SddpListBucketStatusResponse> SddpListBucketStatusAsync(SddpListBucketStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListBucketStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve OSS buckets that have recognition results in a specified region, including the number of objects, the highest risk level, and the latest scan time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates based on the OSS recognition results in the specified region. Each object is subject to its latest recognition result. Filters are applied after aggregation by bucket. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListDashboardBucketsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListDashboardBucketsResponse
        /// </returns>
        public SddpListDashboardBucketsResponse SddpListDashboardBucketsWithOptions(SddpListDashboardBucketsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["OrderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RiskLevels))
            {
                query["RiskLevels"] = request.RiskLevels;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SearchKey))
            {
                query["SearchKey"] = request.SearchKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListDashboardBuckets",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListDashboardBucketsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve OSS buckets that have recognition results in a specified region, including the number of objects, the highest risk level, and the latest scan time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates based on the OSS recognition results in the specified region. Each object is subject to its latest recognition result. Filters are applied after aggregation by bucket. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListDashboardBucketsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListDashboardBucketsResponse
        /// </returns>
        public async Task<SddpListDashboardBucketsResponse> SddpListDashboardBucketsWithOptionsAsync(SddpListDashboardBucketsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AsyncQuery))
            {
                query["AsyncQuery"] = request.AsyncQuery;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketName))
            {
                query["BucketName"] = request.BucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["OrderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RiskLevels))
            {
                query["RiskLevels"] = request.RiskLevels;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SearchKey))
            {
                query["SearchKey"] = request.SearchKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListDashboardBuckets",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListDashboardBucketsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve OSS buckets that have recognition results in a specified region, including the number of objects, the highest risk level, and the latest scan time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates based on the OSS recognition results in the specified region. Each object is subject to its latest recognition result. Filters are applied after aggregation by bucket. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListDashboardBucketsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListDashboardBucketsResponse
        /// </returns>
        public SddpListDashboardBucketsResponse SddpListDashboardBuckets(SddpListDashboardBucketsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListDashboardBucketsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve OSS buckets that have recognition results in a specified region, including the number of objects, the highest risk level, and the latest scan time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calculates based on the OSS recognition results in the specified region. Each object is subject to its latest recognition result. Filters are applied after aggregation by bucket. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListDashboardBucketsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListDashboardBucketsResponse
        /// </returns>
        public async Task<SddpListDashboardBucketsResponse> SddpListDashboardBucketsAsync(SddpListDashboardBucketsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListDashboardBucketsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the file category codes and names that can be used to filter OSS object recognition results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the returned Code as the FileCategoryCode for SddpListObjects to filter objects by file category.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListFileCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListFileCategoriesResponse
        /// </returns>
        public SddpListFileCategoriesResponse SddpListFileCategoriesWithOptions(SddpListFileCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListFileCategories",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListFileCategoriesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the file category codes and names that can be used to filter OSS object recognition results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the returned Code as the FileCategoryCode for SddpListObjects to filter objects by file category.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListFileCategoriesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListFileCategoriesResponse
        /// </returns>
        public async Task<SddpListFileCategoriesResponse> SddpListFileCategoriesWithOptionsAsync(SddpListFileCategoriesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListFileCategories",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListFileCategoriesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the file category codes and names that can be used to filter OSS object recognition results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the returned Code as the FileCategoryCode for SddpListObjects to filter objects by file category.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListFileCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListFileCategoriesResponse
        /// </returns>
        public SddpListFileCategoriesResponse SddpListFileCategories(SddpListFileCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListFileCategoriesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the file category codes and names that can be used to filter OSS object recognition results.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Use the returned Code as the FileCategoryCode for SddpListObjects to filter objects by file category.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListFileCategoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListFileCategoriesResponse
        /// </returns>
        public async Task<SddpListFileCategoriesResponse> SddpListFileCategoriesAsync(SddpListFileCategoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListFileCategoriesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the object recognition results of a specified Object Storage Service (OSS) bucket. Supports paging. You can filter the results by object name, risk level, rule, or file categorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The results are calculated based on the OSS recognition results in the specified region. For each object, the latest recognition result prevails. If no sort field is specified, the results are sorted in descending order by scan time. Objects with the same scan time are sorted in ascending order by object name. If Truncated is true, you can add 1 to CurrentPage to query the next page. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying the result by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListObjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListObjectsResponse
        /// </returns>
        public SddpListObjectsResponse SddpListObjectsWithOptions(SddpListObjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileCategoryCode))
            {
                query["FileCategoryCode"] = request.FileCategoryCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["OrderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RiskLevels))
            {
                query["RiskLevels"] = request.RiskLevels;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RuleIds))
            {
                query["RuleIds"] = request.RuleIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListObjects",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListObjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the object recognition results of a specified Object Storage Service (OSS) bucket. Supports paging. You can filter the results by object name, risk level, rule, or file categorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The results are calculated based on the OSS recognition results in the specified region. For each object, the latest recognition result prevails. If no sort field is specified, the results are sorted in descending order by scan time. Objects with the same scan time are sorted in ascending order by object name. If Truncated is true, you can add 1 to CurrentPage to query the next page. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying the result by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListObjectsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListObjectsResponse
        /// </returns>
        public async Task<SddpListObjectsResponse> SddpListObjectsWithOptionsAsync(SddpListObjectsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileCategoryCode))
            {
                query["FileCategoryCode"] = request.FileCategoryCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["OrderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RiskLevels))
            {
                query["RiskLevels"] = request.RiskLevels;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RuleIds))
            {
                query["RuleIds"] = request.RuleIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListObjects",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListObjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the object recognition results of a specified Object Storage Service (OSS) bucket. Supports paging. You can filter the results by object name, risk level, rule, or file categorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The results are calculated based on the OSS recognition results in the specified region. For each object, the latest recognition result prevails. If no sort field is specified, the results are sorted in descending order by scan time. Objects with the same scan time are sorted in ascending order by object name. If Truncated is true, you can add 1 to CurrentPage to query the next page. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying the result by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListObjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListObjectsResponse
        /// </returns>
        public SddpListObjectsResponse SddpListObjects(SddpListObjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListObjectsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the object recognition results of a specified Object Storage Service (OSS) bucket. Supports paging. You can filter the results by object name, risk level, rule, or file categorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The results are calculated based on the OSS recognition results in the specified region. For each object, the latest recognition result prevails. If no sort field is specified, the results are sorted in descending order by scan time. Objects with the same scan time are sorted in ascending order by object name. If Truncated is true, you can add 1 to CurrentPage to query the next page. The pagination offset, which is calculated by subtracting 1 from CurrentPage and then multiplying the result by PageSize, must not exceed 1,000,000.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListObjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListObjectsResponse
        /// </returns>
        public async Task<SddpListObjectsResponse> SddpListObjectsAsync(SddpListObjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListObjectsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions where OSS assets of the current account are synchronized, and the number of buckets in each region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Results are sorted in descending order by bucket count. If the bucket count is the same, results are sorted in ascending order by region ID. Regions without synchronized asset records are not included in the results.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListRegionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListRegionResponse
        /// </returns>
        public SddpListRegionResponse SddpListRegionWithOptions(SddpListRegionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListRegion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListRegionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions where OSS assets of the current account are synchronized, and the number of buckets in each region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Results are sorted in descending order by bucket count. If the bucket count is the same, results are sorted in ascending order by region ID. Regions without synchronized asset records are not included in the results.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListRegionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListRegionResponse
        /// </returns>
        public async Task<SddpListRegionResponse> SddpListRegionWithOptionsAsync(SddpListRegionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpListRegion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListRegionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions where OSS assets of the current account are synchronized, and the number of buckets in each region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Results are sorted in descending order by bucket count. If the bucket count is the same, results are sorted in ascending order by region ID. Regions without synchronized asset records are not included in the results.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListRegionRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListRegionResponse
        /// </returns>
        public SddpListRegionResponse SddpListRegion(SddpListRegionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListRegionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions where OSS assets of the current account are synchronized, and the number of buckets in each region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Results are sorted in descending order by bucket count. If the bucket count is the same, results are sorted in ascending order by region ID. Regions without synchronized asset records are not included in the results.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpListRegionRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListRegionResponse
        /// </returns>
        public async Task<SddpListRegionResponse> SddpListRegionAsync(SddpListRegionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListRegionWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries OSS epoch identification nodes in a specified region by paging. You can filter the results by node name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpListTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListTasksResponse
        /// </returns>
        public SddpListTasksResponse SddpListTasksWithOptions(SddpListTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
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
                Action = "SddpListTasks",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries OSS epoch identification nodes in a specified region by paging. You can filter the results by node name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpListTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpListTasksResponse
        /// </returns>
        public async Task<SddpListTasksResponse> SddpListTasksWithOptionsAsync(SddpListTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BucketRegionId))
            {
                query["BucketRegionId"] = request.BucketRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CurrentPage))
            {
                query["CurrentPage"] = request.CurrentPage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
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
                Action = "SddpListTasks",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpListTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries OSS epoch identification nodes in a specified region by paging. You can filter the results by node name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpListTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListTasksResponse
        /// </returns>
        public SddpListTasksResponse SddpListTasks(SddpListTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpListTasksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries OSS epoch identification nodes in a specified region by paging. You can filter the results by node name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SddpListTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpListTasksResponse
        /// </returns>
        public async Task<SddpListTasksResponse> SddpListTasksAsync(SddpListTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpListTasksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the periodic identification task for a specified OSS bucket, including the scheduling cycle, scan scope, and scan concurrency.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The bucket must have an existing identification task. The request must include the complete periodic configuration and scan scope. To pause or resume the task, call SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpModifyTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpModifyTaskResponse
        /// </returns>
        public SddpModifyTaskResponse SddpModifyTaskWithOptions(SddpModifyTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpModifyTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpModifyTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the periodic identification task for a specified OSS bucket, including the scheduling cycle, scan scope, and scan concurrency.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The bucket must have an existing identification task. The request must include the complete periodic configuration and scan scope. To pause or resume the task, call SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpModifyTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpModifyTaskResponse
        /// </returns>
        public async Task<SddpModifyTaskResponse> SddpModifyTaskWithOptionsAsync(SddpModifyTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Concurrency))
            {
                query["Concurrency"] = request.Concurrency;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncrementScan))
            {
                query["IncrementScan"] = request.IncrementScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstantlyScan))
            {
                query["InstantlyScan"] = request.InstantlyScan;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScanPeriodConfig))
            {
                query["ScanPeriodConfig"] = request.ScanPeriodConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UnStructIdentifyRange))
            {
                query["UnStructIdentifyRange"] = request.UnStructIdentifyRange;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpModifyTask",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpModifyTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the periodic identification task for a specified OSS bucket, including the scheduling cycle, scan scope, and scan concurrency.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The bucket must have an existing identification task. The request must include the complete periodic configuration and scan scope. To pause or resume the task, call SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpModifyTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpModifyTaskResponse
        /// </returns>
        public SddpModifyTaskResponse SddpModifyTask(SddpModifyTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpModifyTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the periodic identification task for a specified OSS bucket, including the scheduling cycle, scan scope, and scan concurrency.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The bucket must have an existing identification task. The request must include the complete periodic configuration and scan scope. To pause or resume the task, call SddpUpdateTaskStatus.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpModifyTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpModifyTaskResponse
        /// </returns>
        public async Task<SddpModifyTaskResponse> SddpModifyTaskAsync(SddpModifyTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpModifyTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers asynchronous OSS bucket asset synchronization for the current account. You can query the synchronized asset records after the request is accepted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Accepted indicates that the synchronization request is accepted. You can call SddpListRegion to view the regions of existing assets, and then call SddpListBucketStatus to query the buckets in each region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpSyncAssetsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpSyncAssetsResponse
        /// </returns>
        public SddpSyncAssetsResponse SddpSyncAssetsWithOptions(SddpSyncAssetsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpSyncAssets",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpSyncAssetsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers asynchronous OSS bucket asset synchronization for the current account. You can query the synchronized asset records after the request is accepted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Accepted indicates that the synchronization request is accepted. You can call SddpListRegion to view the regions of existing assets, and then call SddpListBucketStatus to query the buckets in each region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpSyncAssetsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpSyncAssetsResponse
        /// </returns>
        public async Task<SddpSyncAssetsResponse> SddpSyncAssetsWithOptionsAsync(SddpSyncAssetsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SddpSyncAssets",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpSyncAssetsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers asynchronous OSS bucket asset synchronization for the current account. You can query the synchronized asset records after the request is accepted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Accepted indicates that the synchronization request is accepted. You can call SddpListRegion to view the regions of existing assets, and then call SddpListBucketStatus to query the buckets in each region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpSyncAssetsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpSyncAssetsResponse
        /// </returns>
        public SddpSyncAssetsResponse SddpSyncAssets(SddpSyncAssetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpSyncAssetsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers asynchronous OSS bucket asset synchronization for the current account. You can query the synchronized asset records after the request is accepted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Accepted indicates that the synchronization request is accepted. You can call SddpListRegion to view the regions of existing assets, and then call SddpListBucketStatus to query the buckets in each region.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpSyncAssetsRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpSyncAssetsResponse
        /// </returns>
        public async Task<SddpSyncAssetsResponse> SddpSyncAssetsAsync(SddpSyncAssetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpSyncAssetsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses or resumes the periodic recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pausing prevents subsequent periodic runs and stops subtasks that are still being created or running. After resumption, subsequent tasks continue to be scheduled based on the original cycle.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTaskStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTaskStatusResponse
        /// </returns>
        public SddpUpdateTaskStatusResponse SddpUpdateTaskStatusWithOptions(SddpUpdateTaskStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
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
                Action = "SddpUpdateTaskStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpUpdateTaskStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses or resumes the periodic recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pausing prevents subsequent periodic runs and stops subtasks that are still being created or running. After resumption, subsequent tasks continue to be scheduled based on the original cycle.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTaskStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTaskStatusResponse
        /// </returns>
        public async Task<SddpUpdateTaskStatusResponse> SddpUpdateTaskStatusWithOptionsAsync(SddpUpdateTaskStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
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
                Action = "SddpUpdateTaskStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpUpdateTaskStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses or resumes the periodic recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pausing prevents subsequent periodic runs and stops subtasks that are still being created or running. After resumption, subsequent tasks continue to be scheduled based on the original cycle.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTaskStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTaskStatusResponse
        /// </returns>
        public SddpUpdateTaskStatusResponse SddpUpdateTaskStatus(SddpUpdateTaskStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpUpdateTaskStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pauses or resumes the periodic recognition task for a specified OSS bucket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Pausing prevents subsequent periodic runs and stops subtasks that are still being created or running. After resumption, subsequent tasks continue to be scheduled based on the original cycle.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTaskStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTaskStatusResponse
        /// </returns>
        public async Task<SddpUpdateTaskStatusResponse> SddpUpdateTaskStatusAsync(SddpUpdateTaskStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpUpdateTaskStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the model switch or AI recognition switch for a specified recognition model in the built-in new national standard template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call SddpGetTemplate to obtain the model ID whose CategoryType is 1. You must specify at least one of Status and LlmStatus. If you specify only one of them, the other switch retains its existing setting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTemplateRuleStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTemplateRuleStatusResponse
        /// </returns>
        public SddpUpdateTemplateRuleStatusResponse SddpUpdateTemplateRuleStatusWithOptions(SddpUpdateTemplateRuleStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LlmStatus))
            {
                query["LlmStatus"] = request.LlmStatus;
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
                Action = "SddpUpdateTemplateRuleStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpUpdateTemplateRuleStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the model switch or AI recognition switch for a specified recognition model in the built-in new national standard template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call SddpGetTemplate to obtain the model ID whose CategoryType is 1. You must specify at least one of Status and LlmStatus. If you specify only one of them, the other switch retains its existing setting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTemplateRuleStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTemplateRuleStatusResponse
        /// </returns>
        public async Task<SddpUpdateTemplateRuleStatusResponse> SddpUpdateTemplateRuleStatusWithOptionsAsync(SddpUpdateTemplateRuleStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Id))
            {
                query["Id"] = request.Id;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["Lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LlmStatus))
            {
                query["LlmStatus"] = request.LlmStatus;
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
                Action = "SddpUpdateTemplateRuleStatus",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SddpUpdateTemplateRuleStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the model switch or AI recognition switch for a specified recognition model in the built-in new national standard template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call SddpGetTemplate to obtain the model ID whose CategoryType is 1. You must specify at least one of Status and LlmStatus. If you specify only one of them, the other switch retains its existing setting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTemplateRuleStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTemplateRuleStatusResponse
        /// </returns>
        public SddpUpdateTemplateRuleStatusResponse SddpUpdateTemplateRuleStatus(SddpUpdateTemplateRuleStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SddpUpdateTemplateRuleStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the model switch or AI recognition switch for a specified recognition model in the built-in new national standard template for OSS for the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Call SddpGetTemplate to obtain the model ID whose CategoryType is 1. You must specify at least one of Status and LlmStatus. If you specify only one of them, the other switch retains its existing setting.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SddpUpdateTemplateRuleStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// SddpUpdateTemplateRuleStatusResponse
        /// </returns>
        public async Task<SddpUpdateTemplateRuleStatusResponse> SddpUpdateTemplateRuleStatusAsync(SddpUpdateTemplateRuleStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SddpUpdateTemplateRuleStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the Sensitive Data Protection version.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpgradeSddpVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeSddpVersionResponse
        /// </returns>
        public UpgradeSddpVersionResponse UpgradeSddpVersionWithOptions(UpgradeSddpVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssVersion))
            {
                query["OssVersion"] = request.OssVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeSddpVersion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeSddpVersionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the Sensitive Data Protection version.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpgradeSddpVersionRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpgradeSddpVersionResponse
        /// </returns>
        public async Task<UpgradeSddpVersionResponse> UpgradeSddpVersionWithOptionsAsync(UpgradeSddpVersionRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssVersion))
            {
                query["OssVersion"] = request.OssVersion;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpgradeSddpVersion",
                Version = "2024-02-22",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpgradeSddpVersionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the Sensitive Data Protection version.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpgradeSddpVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeSddpVersionResponse
        /// </returns>
        public UpgradeSddpVersionResponse UpgradeSddpVersion(UpgradeSddpVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpgradeSddpVersionWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the Sensitive Data Protection version.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpgradeSddpVersionRequest
        /// </param>
        /// 
        /// <returns>
        /// UpgradeSddpVersionResponse
        /// </returns>
        public async Task<UpgradeSddpVersionResponse> UpgradeSddpVersionAsync(UpgradeSddpVersionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpgradeSddpVersionWithOptionsAsync(request, runtime);
        }

    }
}
