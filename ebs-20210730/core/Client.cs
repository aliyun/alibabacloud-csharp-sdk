// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Ebs20210730.Models;

namespace AlibabaCloud.SDK.Ebs20210730
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "ebs";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("ebs", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds a replication pair to a consistency replication group. You can specify parameters such as ReplicaGroupId, ReplicaPairId, and ClientToken to manage replication pairs in batches by using the consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>You can add a replication pair to a consistency replication group only if the data replication direction of the replication pair is the same as that of the consistency replication group. Specifically, the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>Both the replication pair to be added and the consistency replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>A single consistency replication group supports a maximum of 17 replication pairs.</description></item>
        /// <item><description>After a replication pair is added to a consistency replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and the replication pair operates based on the RPO of the consistency replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddDiskReplicaPairResponse
        /// </returns>
        public AddDiskReplicaPairResponse AddDiskReplicaPairWithOptions(AddDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a replication pair to a consistency replication group. You can specify parameters such as ReplicaGroupId, ReplicaPairId, and ClientToken to manage replication pairs in batches by using the consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>You can add a replication pair to a consistency replication group only if the data replication direction of the replication pair is the same as that of the consistency replication group. Specifically, the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>Both the replication pair to be added and the consistency replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>A single consistency replication group supports a maximum of 17 replication pairs.</description></item>
        /// <item><description>After a replication pair is added to a consistency replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and the replication pair operates based on the RPO of the consistency replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddDiskReplicaPairResponse
        /// </returns>
        public async Task<AddDiskReplicaPairResponse> AddDiskReplicaPairWithOptionsAsync(AddDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a replication pair to a consistency replication group. You can specify parameters such as ReplicaGroupId, ReplicaPairId, and ClientToken to manage replication pairs in batches by using the consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>You can add a replication pair to a consistency replication group only if the data replication direction of the replication pair is the same as that of the consistency replication group. Specifically, the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>Both the replication pair to be added and the consistency replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>A single consistency replication group supports a maximum of 17 replication pairs.</description></item>
        /// <item><description>After a replication pair is added to a consistency replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and the replication pair operates based on the RPO of the consistency replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// AddDiskReplicaPairResponse
        /// </returns>
        public AddDiskReplicaPairResponse AddDiskReplicaPair(AddDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a replication pair to a consistency replication group. You can specify parameters such as ReplicaGroupId, ReplicaPairId, and ClientToken to manage replication pairs in batches by using the consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>You can add a replication pair to a consistency replication group only if the data replication direction of the replication pair is the same as that of the consistency replication group. Specifically, the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>Both the replication pair to be added and the consistency replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>A single consistency replication group supports a maximum of 17 replication pairs.</description></item>
        /// <item><description>After a replication pair is added to a consistency replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and the replication pair operates based on the RPO of the consistency replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// AddDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// AddDiskReplicaPairResponse
        /// </returns>
        public async Task<AddDiskReplicaPairResponse> AddDiskReplicaPairAsync(AddDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates EBS Lens (CloudLens for EBS).</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyLensServiceResponse
        /// </returns>
        public ApplyLensServiceResponse ApplyLensServiceWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyLensService",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyLensServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates EBS Lens (CloudLens for EBS).</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyLensServiceResponse
        /// </returns>
        public async Task<ApplyLensServiceResponse> ApplyLensServiceWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyLensService",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyLensServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates EBS Lens (CloudLens for EBS).</para>
        /// </summary>
        /// 
        /// <returns>
        /// ApplyLensServiceResponse
        /// </returns>
        public ApplyLensServiceResponse ApplyLensService()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ApplyLensServiceWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates EBS Lens (CloudLens for EBS).</para>
        /// </summary>
        /// 
        /// <returns>
        /// ApplyLensServiceResponse
        /// </returns>
        public async Task<ApplyLensServiceResponse> ApplyLensServiceAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ApplyLensServiceWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Binds cloud disks to an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public BindEnterpriseSnapshotPolicyResponse BindEnterpriseSnapshotPolicyWithOptions(BindEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskTargets))
            {
                query["DiskTargets"] = request.DiskTargets;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "BindEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BindEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Binds cloud disks to an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<BindEnterpriseSnapshotPolicyResponse> BindEnterpriseSnapshotPolicyWithOptionsAsync(BindEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskTargets))
            {
                query["DiskTargets"] = request.DiskTargets;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "BindEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BindEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Binds cloud disks to an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// BindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public BindEnterpriseSnapshotPolicyResponse BindEnterpriseSnapshotPolicy(BindEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BindEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Binds cloud disks to an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// BindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<BindEnterpriseSnapshotPolicyResponse> BindEnterpriseSnapshotPolicyAsync(BindEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BindEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels EBS Lens.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelLensServiceResponse
        /// </returns>
        public CancelLensServiceResponse CancelLensServiceWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelLensService",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelLensServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels EBS Lens.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelLensServiceResponse
        /// </returns>
        public async Task<CancelLensServiceResponse> CancelLensServiceWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelLensService",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelLensServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels EBS Lens.</para>
        /// </summary>
        /// 
        /// <returns>
        /// CancelLensServiceResponse
        /// </returns>
        public CancelLensServiceResponse CancelLensService()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelLensServiceWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cancels EBS Lens.</para>
        /// </summary>
        /// 
        /// <returns>
        /// CancelLensServiceResponse
        /// </returns>
        public async Task<CancelLensServiceResponse> CancelLensServiceAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelLensServiceWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the resource group of an EBS resource.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeResourceGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeResourceGroupResponse
        /// </returns>
        public ChangeResourceGroupResponse ChangeResourceGroupWithOptions(ChangeResourceGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewResourceGroupId))
            {
                query["NewResourceGroupId"] = request.NewResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Action = "ChangeResourceGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeResourceGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the resource group of an EBS resource.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeResourceGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeResourceGroupResponse
        /// </returns>
        public async Task<ChangeResourceGroupResponse> ChangeResourceGroupWithOptionsAsync(ChangeResourceGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewResourceGroupId))
            {
                query["NewResourceGroupId"] = request.NewResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Action = "ChangeResourceGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeResourceGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the resource group of an EBS resource.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeResourceGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeResourceGroupResponse
        /// </returns>
        public ChangeResourceGroupResponse ChangeResourceGroup(ChangeResourceGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ChangeResourceGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the resource group of an EBS resource.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeResourceGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeResourceGroupResponse
        /// </returns>
        public async Task<ChangeResourceGroupResponse> ChangeResourceGroupAsync(ChangeResourceGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ChangeResourceGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.
        /// Before you call this operation, prepare an asynchronous replication pair with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary disk and a secondary disk. Asynchronous replication currently supports only ESSD cloud disks. You can call the CreateDisk operation of ECS to create cloud disks. The secondary disk must reside in a different region from the primary disk.</description></item>
        /// <item><description>Call CreateDiskReplicaPair to create an asynchronous replication relationship by specifying the primary disk, the secondary disk, and their regions and active zones.</description></item>
        /// <item><description>Call StartDiskReplicaPair to start asynchronous replication.</description></item>
        /// <item><description>Call StartPairDrill to start a disaster recovery drill on the secondary disk and obtain the drill ID (DrillId) from the response.
        /// After you call this operation, you can call DescribePairDrills to query the drill status.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearPairDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ClearPairDrillResponse
        /// </returns>
        public ClearPairDrillResponse ClearPairDrillWithOptions(ClearPairDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "ClearPairDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ClearPairDrillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.
        /// Before you call this operation, prepare an asynchronous replication pair with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary disk and a secondary disk. Asynchronous replication currently supports only ESSD cloud disks. You can call the CreateDisk operation of ECS to create cloud disks. The secondary disk must reside in a different region from the primary disk.</description></item>
        /// <item><description>Call CreateDiskReplicaPair to create an asynchronous replication relationship by specifying the primary disk, the secondary disk, and their regions and active zones.</description></item>
        /// <item><description>Call StartDiskReplicaPair to start asynchronous replication.</description></item>
        /// <item><description>Call StartPairDrill to start a disaster recovery drill on the secondary disk and obtain the drill ID (DrillId) from the response.
        /// After you call this operation, you can call DescribePairDrills to query the drill status.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearPairDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ClearPairDrillResponse
        /// </returns>
        public async Task<ClearPairDrillResponse> ClearPairDrillWithOptionsAsync(ClearPairDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "ClearPairDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ClearPairDrillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.
        /// Before you call this operation, prepare an asynchronous replication pair with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary disk and a secondary disk. Asynchronous replication currently supports only ESSD cloud disks. You can call the CreateDisk operation of ECS to create cloud disks. The secondary disk must reside in a different region from the primary disk.</description></item>
        /// <item><description>Call CreateDiskReplicaPair to create an asynchronous replication relationship by specifying the primary disk, the secondary disk, and their regions and active zones.</description></item>
        /// <item><description>Call StartDiskReplicaPair to start asynchronous replication.</description></item>
        /// <item><description>Call StartPairDrill to start a disaster recovery drill on the secondary disk and obtain the drill ID (DrillId) from the response.
        /// After you call this operation, you can call DescribePairDrills to query the drill status.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearPairDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// ClearPairDrillResponse
        /// </returns>
        public ClearPairDrillResponse ClearPairDrill(ClearPairDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ClearPairDrillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started on the secondary disk of a replication pair and attempts to delete the automatically created drill cloud disks.
        /// Before you call this operation, prepare an asynchronous replication pair with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary disk and a secondary disk. Asynchronous replication currently supports only ESSD cloud disks. You can call the CreateDisk operation of ECS to create cloud disks. The secondary disk must reside in a different region from the primary disk.</description></item>
        /// <item><description>Call CreateDiskReplicaPair to create an asynchronous replication relationship by specifying the primary disk, the secondary disk, and their regions and active zones.</description></item>
        /// <item><description>Call StartDiskReplicaPair to start asynchronous replication.</description></item>
        /// <item><description>Call StartPairDrill to start a disaster recovery drill on the secondary disk and obtain the drill ID (DrillId) from the response.
        /// After you call this operation, you can call DescribePairDrills to query the drill status.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearPairDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// ClearPairDrillResponse
        /// </returns>
        public async Task<ClearPairDrillResponse> ClearPairDrillAsync(ClearPairDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ClearPairDrillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started for the secondary cloud disks of a replication group and attempts to delete the drill cloud disks resulting from automatic creation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started for the secondary cloud disks of a consistent replication group and attempts to delete the cloud disks resulting from automatic creation for the drills.
        /// Before invoking this operation, prepare a consistent replication group with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD cloud disks. You can invoke the CreateDisk operation of ECS to create cloud disks. The secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke CreateDiskReplicaPair to create an asynchronous replication relationship.</description></item>
        /// <item><description>Invoke CreateDiskReplicaGroup to create a consistent replication group.</description></item>
        /// <item><description>Invoke AddDiskReplicaPair to add the asynchronous replication relationship to the consistent replication group. Both the replication pair and the consistent replication group must be in the Created or Stopped state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke StartDiskReplicaGroup to start asynchronous replication for the replication pairs in the replication group.</description></item>
        /// <item><description>Invoke StartReplicaGroupDrill to start disaster recovery drills for the consistent replication group and obtain the drill ID (DrillId) from the response.
        /// You can invoke DescribeDiskReplicaGroups to query the replication group ID and invoke DescribeReplicaGroupDrills to query the drill ID.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearReplicaGroupDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ClearReplicaGroupDrillResponse
        /// </returns>
        public ClearReplicaGroupDrillResponse ClearReplicaGroupDrillWithOptions(ClearReplicaGroupDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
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
                Action = "ClearReplicaGroupDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ClearReplicaGroupDrillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started for the secondary cloud disks of a replication group and attempts to delete the drill cloud disks resulting from automatic creation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started for the secondary cloud disks of a consistent replication group and attempts to delete the cloud disks resulting from automatic creation for the drills.
        /// Before invoking this operation, prepare a consistent replication group with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD cloud disks. You can invoke the CreateDisk operation of ECS to create cloud disks. The secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke CreateDiskReplicaPair to create an asynchronous replication relationship.</description></item>
        /// <item><description>Invoke CreateDiskReplicaGroup to create a consistent replication group.</description></item>
        /// <item><description>Invoke AddDiskReplicaPair to add the asynchronous replication relationship to the consistent replication group. Both the replication pair and the consistent replication group must be in the Created or Stopped state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke StartDiskReplicaGroup to start asynchronous replication for the replication pairs in the replication group.</description></item>
        /// <item><description>Invoke StartReplicaGroupDrill to start disaster recovery drills for the consistent replication group and obtain the drill ID (DrillId) from the response.
        /// You can invoke DescribeDiskReplicaGroups to query the replication group ID and invoke DescribeReplicaGroupDrills to query the drill ID.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearReplicaGroupDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ClearReplicaGroupDrillResponse
        /// </returns>
        public async Task<ClearReplicaGroupDrillResponse> ClearReplicaGroupDrillWithOptionsAsync(ClearReplicaGroupDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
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
                Action = "ClearReplicaGroupDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ClearReplicaGroupDrillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started for the secondary cloud disks of a replication group and attempts to delete the drill cloud disks resulting from automatic creation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started for the secondary cloud disks of a consistent replication group and attempts to delete the cloud disks resulting from automatic creation for the drills.
        /// Before invoking this operation, prepare a consistent replication group with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD cloud disks. You can invoke the CreateDisk operation of ECS to create cloud disks. The secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke CreateDiskReplicaPair to create an asynchronous replication relationship.</description></item>
        /// <item><description>Invoke CreateDiskReplicaGroup to create a consistent replication group.</description></item>
        /// <item><description>Invoke AddDiskReplicaPair to add the asynchronous replication relationship to the consistent replication group. Both the replication pair and the consistent replication group must be in the Created or Stopped state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke StartDiskReplicaGroup to start asynchronous replication for the replication pairs in the replication group.</description></item>
        /// <item><description>Invoke StartReplicaGroupDrill to start disaster recovery drills for the consistent replication group and obtain the drill ID (DrillId) from the response.
        /// You can invoke DescribeDiskReplicaGroups to query the replication group ID and invoke DescribeReplicaGroupDrills to query the drill ID.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearReplicaGroupDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// ClearReplicaGroupDrillResponse
        /// </returns>
        public ClearReplicaGroupDrillResponse ClearReplicaGroupDrill(ClearReplicaGroupDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ClearReplicaGroupDrillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up disaster recovery drills previously started for the secondary cloud disks of a replication group and attempts to delete the drill cloud disks resulting from automatic creation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation cleans up disaster recovery drills started for the secondary cloud disks of a consistent replication group and attempts to delete the cloud disks resulting from automatic creation for the drills.
        /// Before invoking this operation, prepare a consistent replication group with replication started:</para>
        /// <ol>
        /// <item><description>Create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD cloud disks. You can invoke the CreateDisk operation of ECS to create cloud disks. The secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke CreateDiskReplicaPair to create an asynchronous replication relationship.</description></item>
        /// <item><description>Invoke CreateDiskReplicaGroup to create a consistent replication group.</description></item>
        /// <item><description>Invoke AddDiskReplicaPair to add the asynchronous replication relationship to the consistent replication group. Both the replication pair and the consistent replication group must be in the Created or Stopped state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke StartDiskReplicaGroup to start asynchronous replication for the replication pairs in the replication group.</description></item>
        /// <item><description>Invoke StartReplicaGroupDrill to start disaster recovery drills for the consistent replication group and obtain the drill ID (DrillId) from the response.
        /// You can invoke DescribeDiskReplicaGroups to query the replication group ID and invoke DescribeReplicaGroupDrills to query the drill ID.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// ClearReplicaGroupDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// ClearReplicaGroupDrillResponse
        /// </returns>
        public async Task<ClearReplicaGroupDrillResponse> ClearReplicaGroupDrillAsync(ClearReplicaGroupDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ClearReplicaGroupDrillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an app.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAppResponse
        /// </returns>
        public CreateAppResponse CreateAppWithOptions(CreateAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppTags))
            {
                query["AppTags"] = request.AppTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportSendEnabled))
            {
                query["ReportSendEnabled"] = request.ReportSendEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribePeriod))
            {
                query["SubscribePeriod"] = request.SubscribePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribeStatus))
            {
                query["SubscribeStatus"] = request.SubscribeStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAppResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an app.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateAppResponse
        /// </returns>
        public async Task<CreateAppResponse> CreateAppWithOptionsAsync(CreateAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppTags))
            {
                query["AppTags"] = request.AppTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportSendEnabled))
            {
                query["ReportSendEnabled"] = request.ReportSendEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribePeriod))
            {
                query["SubscribePeriod"] = request.SubscribePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribeStatus))
            {
                query["SubscribeStatus"] = request.SubscribeStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateAppResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an app.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAppRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAppResponse
        /// </returns>
        public CreateAppResponse CreateApp(CreateAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateAppWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an app.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateAppRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateAppResponse
        /// </returns>
        public async Task<CreateAppResponse> CreateAppAsync(CreateAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateAppWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A dedicated block storage cluster is a block storage service that is physically isolated from other public cloud block storage clusters. The owner has exclusive access to all resources in the cluster.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208883.html">What is a dedicated block storage cluster?</a>.</description></item>
        /// <item><description>Cloud disks created in a dedicated block storage cluster can only be mounted to ECS instances in the same zone. Before you create a dedicated block storage cluster, plan the region and zone to which the resources belong.</description></item>
        /// <item><description>Dedicated block storage clusters are divided into basic and premium types. When you create a cluster, select the appropriate cluster performance type based on your actual needs.</description></item>
        /// <item><description>Creating a dedicated block storage cluster incurs fees.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208884.html">Billing</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDedicatedBlockStorageClusterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDedicatedBlockStorageClusterResponse
        /// </returns>
        public CreateDedicatedBlockStorageClusterResponse CreateDedicatedBlockStorageClusterWithOptions(CreateDedicatedBlockStorageClusterRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Azone))
            {
                query["Azone"] = request.Azone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Capacity))
            {
                query["Capacity"] = request.Capacity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscName))
            {
                query["DbscName"] = request.DbscName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PeriodUnit))
            {
                query["PeriodUnit"] = request.PeriodUnit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDedicatedBlockStorageCluster",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDedicatedBlockStorageClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A dedicated block storage cluster is a block storage service that is physically isolated from other public cloud block storage clusters. The owner has exclusive access to all resources in the cluster.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208883.html">What is a dedicated block storage cluster?</a>.</description></item>
        /// <item><description>Cloud disks created in a dedicated block storage cluster can only be mounted to ECS instances in the same zone. Before you create a dedicated block storage cluster, plan the region and zone to which the resources belong.</description></item>
        /// <item><description>Dedicated block storage clusters are divided into basic and premium types. When you create a cluster, select the appropriate cluster performance type based on your actual needs.</description></item>
        /// <item><description>Creating a dedicated block storage cluster incurs fees.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208884.html">Billing</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDedicatedBlockStorageClusterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDedicatedBlockStorageClusterResponse
        /// </returns>
        public async Task<CreateDedicatedBlockStorageClusterResponse> CreateDedicatedBlockStorageClusterWithOptionsAsync(CreateDedicatedBlockStorageClusterRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Azone))
            {
                query["Azone"] = request.Azone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Capacity))
            {
                query["Capacity"] = request.Capacity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscName))
            {
                query["DbscName"] = request.DbscName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PeriodUnit))
            {
                query["PeriodUnit"] = request.PeriodUnit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDedicatedBlockStorageCluster",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDedicatedBlockStorageClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A dedicated block storage cluster is a block storage service that is physically isolated from other public cloud block storage clusters. The owner has exclusive access to all resources in the cluster.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208883.html">What is a dedicated block storage cluster?</a>.</description></item>
        /// <item><description>Cloud disks created in a dedicated block storage cluster can only be mounted to ECS instances in the same zone. Before you create a dedicated block storage cluster, plan the region and zone to which the resources belong.</description></item>
        /// <item><description>Dedicated block storage clusters are divided into basic and premium types. When you create a cluster, select the appropriate cluster performance type based on your actual needs.</description></item>
        /// <item><description>Creating a dedicated block storage cluster incurs fees.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208884.html">Billing</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDedicatedBlockStorageClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDedicatedBlockStorageClusterResponse
        /// </returns>
        public CreateDedicatedBlockStorageClusterResponse CreateDedicatedBlockStorageCluster(CreateDedicatedBlockStorageClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDedicatedBlockStorageClusterWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A dedicated block storage cluster is a block storage service that is physically isolated from other public cloud block storage clusters. The owner has exclusive access to all resources in the cluster.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208883.html">What is a dedicated block storage cluster?</a>.</description></item>
        /// <item><description>Cloud disks created in a dedicated block storage cluster can only be mounted to ECS instances in the same zone. Before you create a dedicated block storage cluster, plan the region and zone to which the resources belong.</description></item>
        /// <item><description>Dedicated block storage clusters are divided into basic and premium types. When you create a cluster, select the appropriate cluster performance type based on your actual needs.</description></item>
        /// <item><description>Creating a dedicated block storage cluster incurs fees.&lt;props=&quot;china&quot;&gt;For more information, see <a href="https://help.aliyun.com/document_detail/208884.html">Billing</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDedicatedBlockStorageClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDedicatedBlockStorageClusterResponse
        /// </returns>
        public async Task<CreateDedicatedBlockStorageClusterResponse> CreateDedicatedBlockStorageClusterAsync(CreateDedicatedBlockStorageClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDedicatedBlockStorageClusterWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a diagnostic task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation creates a performance diagnostics report (DiagnoseType set to Performance) for an existing cloud disk.
        /// The diagnostic target is specified by ResourceType and ResourceId: set ResourceType to Disk and pass the cloud disk ID to ResourceId. You can create a cloud disk by calling the CreateDisk operation of ECS, and query the cloud disk ID by calling the DescribeDisks operation of ECS.
        /// ResourceId and ResourceType must be specified at the same time. If you specify only DiagnoseType and the region ID without specifying these two parameters, the operation returns InvalidParameter.Conflict. You can query the generated diagnostic report by calling the DescribeDiagnoseReport operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiagnoseReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiagnoseReportResponse
        /// </returns>
        public CreateDiagnoseReportResponse CreateDiagnoseReportWithOptions(CreateDiagnoseReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiagnoseType))
            {
                query["DiagnoseType"] = request.DiagnoseType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDiagnoseReport",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiagnoseReportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a diagnostic task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation creates a performance diagnostics report (DiagnoseType set to Performance) for an existing cloud disk.
        /// The diagnostic target is specified by ResourceType and ResourceId: set ResourceType to Disk and pass the cloud disk ID to ResourceId. You can create a cloud disk by calling the CreateDisk operation of ECS, and query the cloud disk ID by calling the DescribeDisks operation of ECS.
        /// ResourceId and ResourceType must be specified at the same time. If you specify only DiagnoseType and the region ID without specifying these two parameters, the operation returns InvalidParameter.Conflict. You can query the generated diagnostic report by calling the DescribeDiagnoseReport operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiagnoseReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiagnoseReportResponse
        /// </returns>
        public async Task<CreateDiagnoseReportResponse> CreateDiagnoseReportWithOptionsAsync(CreateDiagnoseReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiagnoseType))
            {
                query["DiagnoseType"] = request.DiagnoseType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDiagnoseReport",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiagnoseReportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a diagnostic task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation creates a performance diagnostics report (DiagnoseType set to Performance) for an existing cloud disk.
        /// The diagnostic target is specified by ResourceType and ResourceId: set ResourceType to Disk and pass the cloud disk ID to ResourceId. You can create a cloud disk by calling the CreateDisk operation of ECS, and query the cloud disk ID by calling the DescribeDisks operation of ECS.
        /// ResourceId and ResourceType must be specified at the same time. If you specify only DiagnoseType and the region ID without specifying these two parameters, the operation returns InvalidParameter.Conflict. You can query the generated diagnostic report by calling the DescribeDiagnoseReport operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiagnoseReportRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiagnoseReportResponse
        /// </returns>
        public CreateDiagnoseReportResponse CreateDiagnoseReport(CreateDiagnoseReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDiagnoseReportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a diagnostic task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>This operation creates a performance diagnostics report (DiagnoseType set to Performance) for an existing cloud disk.
        /// The diagnostic target is specified by ResourceType and ResourceId: set ResourceType to Disk and pass the cloud disk ID to ResourceId. You can create a cloud disk by calling the CreateDisk operation of ECS, and query the cloud disk ID by calling the DescribeDisks operation of ECS.
        /// ResourceId and ResourceType must be specified at the same time. If you specify only DiagnoseType and the region ID without specifying these two parameters, the operation returns InvalidParameter.Conflict. You can query the generated diagnostic report by calling the DescribeDiagnoseReport operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiagnoseReportRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiagnoseReportResponse
        /// </returns>
        public async Task<CreateDiagnoseReportResponse> CreateDiagnoseReportAsync(CreateDiagnoseReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDiagnoseReportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskPoolResponse
        /// </returns>
        public CreateDiskPoolResponse CreateDiskPoolWithOptions(CreateDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapacityGb))
            {
                body["CapacityGb"] = request.CapacityGb;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                body["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAutoExpand))
            {
                body["EnableAutoExpand"] = request.EnableAutoExpand;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTargetThreshold))
            {
                body["ExpandTargetThreshold"] = request.ExpandTargetThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTriggerFreeThreshold))
            {
                body["ExpandTriggerFreeThreshold"] = request.ExpandTriggerFreeThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentType))
            {
                body["PaymentType"] = request.PaymentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                body["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskPoolResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskPoolResponse
        /// </returns>
        public async Task<CreateDiskPoolResponse> CreateDiskPoolWithOptionsAsync(CreateDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapacityGb))
            {
                body["CapacityGb"] = request.CapacityGb;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                body["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAutoExpand))
            {
                body["EnableAutoExpand"] = request.EnableAutoExpand;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTargetThreshold))
            {
                body["ExpandTargetThreshold"] = request.ExpandTargetThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTriggerFreeThreshold))
            {
                body["ExpandTriggerFreeThreshold"] = request.ExpandTriggerFreeThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentType))
            {
                body["PaymentType"] = request.PaymentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["Type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                body["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskPoolResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskPoolResponse
        /// </returns>
        public CreateDiskPoolResponse CreateDiskPool(CreateDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDiskPoolWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskPoolResponse
        /// </returns>
        public async Task<CreateDiskPoolResponse> CreateDiskPoolAsync(CreateDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDiskPoolWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a consistent replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Consistent replication groups allow you to centrally manage and operate asynchronous replication across multiple cloud disks in disaster recovery scenarios for business systems. They also ensure that data on multiple cloud disks within the same replication group can be restored to the same point in time, providing instance-level or multi-instance-level disaster recovery protection.
        /// When you create a consistent replication group, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>For the regions where consistent replication groups are supported, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Consistent replication groups support asynchronous disaster recovery across zones within the same region or across regions.</description></item>
        /// <item><description>You can add a replication pair to a consistent replication group only if the data replication direction of the replication pair is the same as that of the consistent replication group. This means the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>After a replication pair is added to a consistent replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and replication is performed based on the RPO of the consistent replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaGroupResponse
        /// </returns>
        public CreateDiskReplicaGroupResponse CreateDiskReplicaGroupWithOptions(CreateDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationRegionId))
            {
                query["DestinationRegionId"] = request.DestinationRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationZoneId))
            {
                query["DestinationZoneId"] = request.DestinationZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                query["GroupName"] = request.GroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceZoneId))
            {
                query["SourceZoneId"] = request.SourceZoneId;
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
                Action = "CreateDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a consistent replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Consistent replication groups allow you to centrally manage and operate asynchronous replication across multiple cloud disks in disaster recovery scenarios for business systems. They also ensure that data on multiple cloud disks within the same replication group can be restored to the same point in time, providing instance-level or multi-instance-level disaster recovery protection.
        /// When you create a consistent replication group, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>For the regions where consistent replication groups are supported, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Consistent replication groups support asynchronous disaster recovery across zones within the same region or across regions.</description></item>
        /// <item><description>You can add a replication pair to a consistent replication group only if the data replication direction of the replication pair is the same as that of the consistent replication group. This means the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>After a replication pair is added to a consistent replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and replication is performed based on the RPO of the consistent replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaGroupResponse
        /// </returns>
        public async Task<CreateDiskReplicaGroupResponse> CreateDiskReplicaGroupWithOptionsAsync(CreateDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationRegionId))
            {
                query["DestinationRegionId"] = request.DestinationRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationZoneId))
            {
                query["DestinationZoneId"] = request.DestinationZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                query["GroupName"] = request.GroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceZoneId))
            {
                query["SourceZoneId"] = request.SourceZoneId;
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
                Action = "CreateDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a consistent replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Consistent replication groups allow you to centrally manage and operate asynchronous replication across multiple cloud disks in disaster recovery scenarios for business systems. They also ensure that data on multiple cloud disks within the same replication group can be restored to the same point in time, providing instance-level or multi-instance-level disaster recovery protection.
        /// When you create a consistent replication group, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>For the regions where consistent replication groups are supported, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Consistent replication groups support asynchronous disaster recovery across zones within the same region or across regions.</description></item>
        /// <item><description>You can add a replication pair to a consistent replication group only if the data replication direction of the replication pair is the same as that of the consistent replication group. This means the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>After a replication pair is added to a consistent replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and replication is performed based on the RPO of the consistent replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaGroupResponse
        /// </returns>
        public CreateDiskReplicaGroupResponse CreateDiskReplicaGroup(CreateDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a consistent replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Consistent replication groups allow you to centrally manage and operate asynchronous replication across multiple cloud disks in disaster recovery scenarios for business systems. They also ensure that data on multiple cloud disks within the same replication group can be restored to the same point in time, providing instance-level or multi-instance-level disaster recovery protection.
        /// When you create a consistent replication group, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>For the regions where consistent replication groups are supported, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Consistent replication groups support asynchronous disaster recovery across zones within the same region or across regions.</description></item>
        /// <item><description>You can add a replication pair to a consistent replication group only if the data replication direction of the replication pair is the same as that of the consistent replication group. This means the production region, production zone, disaster recovery region, and disaster recovery zone must be identical.</description></item>
        /// <item><description>After a replication pair is added to a consistent replication group, the original recovery point objective (RPO) of the replication pair becomes invalid, and replication is performed based on the RPO of the consistent replication group.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaGroupResponse
        /// </returns>
        public async Task<CreateDiskReplicaGroupResponse> CreateDiskReplicaGroupAsync(CreateDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous replication relationship for cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>&lt;props=&quot;china&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. For more information about the precautions and billing of this feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method and also supports charging traffic fees to the payer based on the pay-as-you-go billing method.
        /// &lt;props=&quot;intl&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method.
        /// Currently, the asynchronous replication feature supports only Enhanced SSDs (ESSDs), and cloud disk features are subject to certain limits.
        /// Before you create an asynchronous replication relationship, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>The source cloud disk (primary disk in the replication relationship) that requires disaster recovery is prepared, and the destination cloud disk (secondary disk in the replication relationship) is created. You can call the <a href="https://help.aliyun.com/document_detail/25513.html">CreateDisk</a> operation to create a cloud disk.</description></item>
        /// <item><description>The region of the secondary disk must be different from that of the primary disk. For more information about the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>.</description></item>
        /// <item><description>Calling this operation only creates an asynchronous replication relationship between the primary and secondary disks. After the relationship is created, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation to activate the asynchronous replication feature. This enables cross-region asynchronous replication of data from the primary disk to the secondary disk on a periodic basis.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaPairResponse
        /// </returns>
        public CreateDiskReplicaPairResponse CreateDiskReplicaPairWithOptions(CreateDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["ChargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationDiskId))
            {
                query["DestinationDiskId"] = request.DestinationDiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationRegionId))
            {
                query["DestinationRegionId"] = request.DestinationRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationZoneId))
            {
                query["DestinationZoneId"] = request.DestinationZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                query["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairName))
            {
                query["PairName"] = request.PairName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PeriodUnit))
            {
                query["PeriodUnit"] = request.PeriodUnit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceZoneId))
            {
                query["SourceZoneId"] = request.SourceZoneId;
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
                Action = "CreateDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous replication relationship for cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>&lt;props=&quot;china&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. For more information about the precautions and billing of this feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method and also supports charging traffic fees to the payer based on the pay-as-you-go billing method.
        /// &lt;props=&quot;intl&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method.
        /// Currently, the asynchronous replication feature supports only Enhanced SSDs (ESSDs), and cloud disk features are subject to certain limits.
        /// Before you create an asynchronous replication relationship, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>The source cloud disk (primary disk in the replication relationship) that requires disaster recovery is prepared, and the destination cloud disk (secondary disk in the replication relationship) is created. You can call the <a href="https://help.aliyun.com/document_detail/25513.html">CreateDisk</a> operation to create a cloud disk.</description></item>
        /// <item><description>The region of the secondary disk must be different from that of the primary disk. For more information about the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>.</description></item>
        /// <item><description>Calling this operation only creates an asynchronous replication relationship between the primary and secondary disks. After the relationship is created, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation to activate the asynchronous replication feature. This enables cross-region asynchronous replication of data from the primary disk to the secondary disk on a periodic basis.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaPairResponse
        /// </returns>
        public async Task<CreateDiskReplicaPairResponse> CreateDiskReplicaPairWithOptionsAsync(CreateDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["ChargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationDiskId))
            {
                query["DestinationDiskId"] = request.DestinationDiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationRegionId))
            {
                query["DestinationRegionId"] = request.DestinationRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DestinationZoneId))
            {
                query["DestinationZoneId"] = request.DestinationZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                query["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairName))
            {
                query["PairName"] = request.PairName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PeriodUnit))
            {
                query["PeriodUnit"] = request.PeriodUnit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceZoneId))
            {
                query["SourceZoneId"] = request.SourceZoneId;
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
                Action = "CreateDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous replication relationship for cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>&lt;props=&quot;china&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. For more information about the precautions and billing of this feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method and also supports charging traffic fees to the payer based on the pay-as-you-go billing method.
        /// &lt;props=&quot;intl&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method.
        /// Currently, the asynchronous replication feature supports only Enhanced SSDs (ESSDs), and cloud disk features are subject to certain limits.
        /// Before you create an asynchronous replication relationship, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>The source cloud disk (primary disk in the replication relationship) that requires disaster recovery is prepared, and the destination cloud disk (secondary disk in the replication relationship) is created. You can call the <a href="https://help.aliyun.com/document_detail/25513.html">CreateDisk</a> operation to create a cloud disk.</description></item>
        /// <item><description>The region of the secondary disk must be different from that of the primary disk. For more information about the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>.</description></item>
        /// <item><description>Calling this operation only creates an asynchronous replication relationship between the primary and secondary disks. After the relationship is created, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation to activate the asynchronous replication feature. This enables cross-region asynchronous replication of data from the primary disk to the secondary disk on a periodic basis.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaPairResponse
        /// </returns>
        public CreateDiskReplicaPairResponse CreateDiskReplicaPair(CreateDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an asynchronous replication relationship for cloud disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>&lt;props=&quot;china&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. For more information about the precautions and billing of this feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method and also supports charging traffic fees to the payer based on the pay-as-you-go billing method.
        /// &lt;props=&quot;intl&quot;&gt;Asynchronous replication for cloud disks is a feature that implements cross-region data protection based on the data replication capability of block storage. This feature allows you to asynchronously replicate data from one cloud disk to another cloud disk in a different region to implement cross-region disaster recovery and backup for stored data. You can use this feature to build disaster recovery capabilities for critical workloads, protect database data, and improve business continuity. In addition, the asynchronous replication feature charges bandwidth fees based on the subscription billing method.
        /// Currently, the asynchronous replication feature supports only Enhanced SSDs (ESSDs), and cloud disk features are subject to certain limits.
        /// Before you create an asynchronous replication relationship, take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>The source cloud disk (primary disk in the replication relationship) that requires disaster recovery is prepared, and the destination cloud disk (secondary disk in the replication relationship) is created. You can call the <a href="https://help.aliyun.com/document_detail/25513.html">CreateDisk</a> operation to create a cloud disk.</description></item>
        /// <item><description>The region of the secondary disk must be different from that of the primary disk. For more information about the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Asynchronous replication overview</a>.</description></item>
        /// <item><description>Calling this operation only creates an asynchronous replication relationship between the primary and secondary disks. After the relationship is created, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation to activate the asynchronous replication feature. This enables cross-region asynchronous replication of data from the primary disk to the secondary disk on a periodic basis.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDiskReplicaPairResponse
        /// </returns>
        public async Task<CreateDiskReplicaPairResponse> CreateDiskReplicaPairAsync(CreateDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// CreateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public CreateEnterpriseSnapshotPolicyResponse CreateEnterpriseSnapshotPolicyWithOptions(CreateEnterpriseSnapshotPolicyRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateEnterpriseSnapshotPolicyShrinkRequest request = new CreateEnterpriseSnapshotPolicyShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CrossRegionCopyInfo))
            {
                request.CrossRegionCopyInfoShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CrossRegionCopyInfo, "CrossRegionCopyInfo", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.RetainRule))
            {
                request.RetainRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.RetainRule, "RetainRule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Schedule))
            {
                request.ScheduleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Schedule, "Schedule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SpecialRetainRules))
            {
                request.SpecialRetainRulesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SpecialRetainRules, "SpecialRetainRules", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StorageRule))
            {
                request.StorageRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StorageRule, "StorageRule", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrossRegionCopyInfoShrink))
            {
                query["CrossRegionCopyInfo"] = request.CrossRegionCopyInfoShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Desc))
            {
                query["Desc"] = request.Desc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainRuleShrink))
            {
                query["RetainRule"] = request.RetainRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleShrink))
            {
                query["Schedule"] = request.ScheduleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecialRetainRulesShrink))
            {
                query["SpecialRetainRules"] = request.SpecialRetainRulesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageRuleShrink))
            {
                query["StorageRule"] = request.StorageRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetType))
            {
                query["TargetType"] = request.TargetType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// CreateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<CreateEnterpriseSnapshotPolicyResponse> CreateEnterpriseSnapshotPolicyWithOptionsAsync(CreateEnterpriseSnapshotPolicyRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            CreateEnterpriseSnapshotPolicyShrinkRequest request = new CreateEnterpriseSnapshotPolicyShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CrossRegionCopyInfo))
            {
                request.CrossRegionCopyInfoShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CrossRegionCopyInfo, "CrossRegionCopyInfo", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.RetainRule))
            {
                request.RetainRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.RetainRule, "RetainRule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Schedule))
            {
                request.ScheduleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Schedule, "Schedule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SpecialRetainRules))
            {
                request.SpecialRetainRulesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SpecialRetainRules, "SpecialRetainRules", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StorageRule))
            {
                request.StorageRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StorageRule, "StorageRule", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrossRegionCopyInfoShrink))
            {
                query["CrossRegionCopyInfo"] = request.CrossRegionCopyInfoShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Desc))
            {
                query["Desc"] = request.Desc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainRuleShrink))
            {
                query["RetainRule"] = request.RetainRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleShrink))
            {
                query["Schedule"] = request.ScheduleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecialRetainRulesShrink))
            {
                query["SpecialRetainRules"] = request.SpecialRetainRulesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageRuleShrink))
            {
                query["StorageRule"] = request.StorageRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetType))
            {
                query["TargetType"] = request.TargetType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public CreateEnterpriseSnapshotPolicyResponse CreateEnterpriseSnapshotPolicy(CreateEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<CreateEnterpriseSnapshotPolicyResponse> CreateEnterpriseSnapshotPolicyAsync(CreateEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAppResponse
        /// </returns>
        public DeleteAppResponse DeleteAppWithOptions(DeleteAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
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
                Action = "DeleteApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAppResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteAppResponse
        /// </returns>
        public async Task<DeleteAppResponse> DeleteAppWithOptionsAsync(DeleteAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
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
                Action = "DeleteApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteAppResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAppRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAppResponse
        /// </returns>
        public DeleteAppResponse DeleteApp(DeleteAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteAppWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteAppRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteAppResponse
        /// </returns>
        public async Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteAppWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Releases a DiskPool instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskPoolResponse
        /// </returns>
        public DeleteDiskPoolResponse DeleteDiskPoolWithOptions(DeleteDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskPoolResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Releases a DiskPool instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskPoolResponse
        /// </returns>
        public async Task<DeleteDiskPoolResponse> DeleteDiskPoolWithOptionsAsync(DeleteDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskPoolResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Releases a DiskPool instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskPoolResponse
        /// </returns>
        public DeleteDiskPoolResponse DeleteDiskPool(DeleteDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteDiskPoolWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Releases a DiskPool instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskPoolResponse
        /// </returns>
        public async Task<DeleteDiskPoolResponse> DeleteDiskPoolAsync(DeleteDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteDiskPoolWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Before deleting a consistency replication group, ensure that all replication pairs are removed from the group.</description></item>
        /// <item><description>The consistency replication group must be in the <b>Created</b> (<c>created</c>), <b>Creation Failed</b> (<c>create_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>Failover Completed</b> (<c>failovered</c>), <b>Deleting</b> (<c>deleting</c>), <b>Deletion Failed</b> (<c>delete_failed</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaGroupResponse
        /// </returns>
        public DeleteDiskReplicaGroupResponse DeleteDiskReplicaGroupWithOptions(DeleteDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Before deleting a consistency replication group, ensure that all replication pairs are removed from the group.</description></item>
        /// <item><description>The consistency replication group must be in the <b>Created</b> (<c>created</c>), <b>Creation Failed</b> (<c>create_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>Failover Completed</b> (<c>failovered</c>), <b>Deleting</b> (<c>deleting</c>), <b>Deletion Failed</b> (<c>delete_failed</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaGroupResponse
        /// </returns>
        public async Task<DeleteDiskReplicaGroupResponse> DeleteDiskReplicaGroupWithOptionsAsync(DeleteDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Before deleting a consistency replication group, ensure that all replication pairs are removed from the group.</description></item>
        /// <item><description>The consistency replication group must be in the <b>Created</b> (<c>created</c>), <b>Creation Failed</b> (<c>create_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>Failover Completed</b> (<c>failovered</c>), <b>Deleting</b> (<c>deleting</c>), <b>Deletion Failed</b> (<c>delete_failed</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaGroupResponse
        /// </returns>
        public DeleteDiskReplicaGroupResponse DeleteDiskReplicaGroup(DeleteDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a consistency replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistency replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>Before deleting a consistency replication group, ensure that all replication pairs are removed from the group.</description></item>
        /// <item><description>The consistency replication group must be in the <b>Created</b> (<c>created</c>), <b>Creation Failed</b> (<c>create_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>Failover Completed</b> (<c>failovered</c>), <b>Deleting</b> (<c>deleting</c>), <b>Deletion Failed</b> (<c>delete_failed</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaGroupResponse
        /// </returns>
        public async Task<DeleteDiskReplicaGroupResponse> DeleteDiskReplicaGroupAsync(DeleteDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an asynchronous replication relationship.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>You can delete an asynchronous replication relationship only when it is in the <b>Stopped</b> (<c>stopped</c>), <b>Invalid</b> (<c>invalid</c>), or <b>Failovered</b> (<c>failovered</c>) state. Deleting an asynchronous replication relationship removes only the relationship. The cloud disk resources corresponding to the primary and secondary disks are retained.</description></item>
        /// <item><description>You must perform the deletion operation in the region where the primary disk resides. After the asynchronous replication relationship is deleted, the restrictions on the primary and secondary disks are lifted. For example, you can perform operations such as mounting, reading, writing, and resizing on the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaPairResponse
        /// </returns>
        public DeleteDiskReplicaPairResponse DeleteDiskReplicaPairWithOptions(DeleteDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an asynchronous replication relationship.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>You can delete an asynchronous replication relationship only when it is in the <b>Stopped</b> (<c>stopped</c>), <b>Invalid</b> (<c>invalid</c>), or <b>Failovered</b> (<c>failovered</c>) state. Deleting an asynchronous replication relationship removes only the relationship. The cloud disk resources corresponding to the primary and secondary disks are retained.</description></item>
        /// <item><description>You must perform the deletion operation in the region where the primary disk resides. After the asynchronous replication relationship is deleted, the restrictions on the primary and secondary disks are lifted. For example, you can perform operations such as mounting, reading, writing, and resizing on the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaPairResponse
        /// </returns>
        public async Task<DeleteDiskReplicaPairResponse> DeleteDiskReplicaPairWithOptionsAsync(DeleteDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an asynchronous replication relationship.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>You can delete an asynchronous replication relationship only when it is in the <b>Stopped</b> (<c>stopped</c>), <b>Invalid</b> (<c>invalid</c>), or <b>Failovered</b> (<c>failovered</c>) state. Deleting an asynchronous replication relationship removes only the relationship. The cloud disk resources corresponding to the primary and secondary disks are retained.</description></item>
        /// <item><description>You must perform the deletion operation in the region where the primary disk resides. After the asynchronous replication relationship is deleted, the restrictions on the primary and secondary disks are lifted. For example, you can perform operations such as mounting, reading, writing, and resizing on the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaPairResponse
        /// </returns>
        public DeleteDiskReplicaPairResponse DeleteDiskReplicaPair(DeleteDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an asynchronous replication relationship.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>You can delete an asynchronous replication relationship only when it is in the <b>Stopped</b> (<c>stopped</c>), <b>Invalid</b> (<c>invalid</c>), or <b>Failovered</b> (<c>failovered</c>) state. Deleting an asynchronous replication relationship removes only the relationship. The cloud disk resources corresponding to the primary and secondary disks are retained.</description></item>
        /// <item><description>You must perform the deletion operation in the region where the primary disk resides. After the asynchronous replication relationship is deleted, the restrictions on the primary and secondary disks are lifted. For example, you can perform operations such as mounting, reading, writing, and resizing on the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDiskReplicaPairResponse
        /// </returns>
        public async Task<DeleteDiskReplicaPairResponse> DeleteDiskReplicaPairAsync(DeleteDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEnterpriseSnapshotPolicyResponse
        /// </returns>
        public DeleteEnterpriseSnapshotPolicyResponse DeleteEnterpriseSnapshotPolicyWithOptions(DeleteEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "DeleteEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<DeleteEnterpriseSnapshotPolicyResponse> DeleteEnterpriseSnapshotPolicyWithOptionsAsync(DeleteEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "DeleteEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEnterpriseSnapshotPolicyResponse
        /// </returns>
        public DeleteEnterpriseSnapshotPolicyResponse DeleteEnterpriseSnapshotPolicy(DeleteEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an enterprise snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<DeleteEnterpriseSnapshotPolicyResponse> DeleteEnterpriseSnapshotPolicyAsync(DeleteEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries application information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Queries the tag keys and values of the cloud disks and snapshots contained in user-defined applications. You can use filterTagKey to narrow the query scope.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeAppsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAppsResponse
        /// </returns>
        public DescribeAppsResponse DescribeAppsWithOptions(DescribeAppsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIds))
            {
                query["AppIds"] = request.AppIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppNames))
            {
                query["AppNames"] = request.AppNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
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
                Action = "DescribeApps",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAppsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries application information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Queries the tag keys and values of the cloud disks and snapshots contained in user-defined applications. You can use filterTagKey to narrow the query scope.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeAppsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAppsResponse
        /// </returns>
        public async Task<DescribeAppsResponse> DescribeAppsWithOptionsAsync(DescribeAppsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppIds))
            {
                query["AppIds"] = request.AppIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppNames))
            {
                query["AppNames"] = request.AppNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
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
                Action = "DescribeApps",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAppsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries application information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Queries the tag keys and values of the cloud disks and snapshots contained in user-defined applications. You can use filterTagKey to narrow the query scope.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeAppsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAppsResponse
        /// </returns>
        public DescribeAppsResponse DescribeApps(DescribeAppsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeAppsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries application information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Queries the tag keys and values of the cloud disks and snapshots contained in user-defined applications. You can use filterTagKey to narrow the query scope.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeAppsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAppsResponse
        /// </returns>
        public async Task<DescribeAppsResponse> DescribeAppsAsync(DescribeAppsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeAppsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of one or more cloud disks in a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can use one of the following methods to view the returned data:<list type="bullet">
        /// <item><description>Method 1: Set the query token by using <c>NextToken</c>. The value is the <c>NextToken</c> parameter value returned from the previous call to DescribeDisks. Then, set the maximum number of entries per page by using <c>MaxResults</c>.</description></item>
        /// <item><description>Method 2: Set the number of entries per page by using <c>PageSize</c>, and then set the page number by using <c>PageNumber</c>.
        /// You can use only one of the preceding methods. Use Method 1 when a large number of entries are returned. If <c>NextToken</c> is specified, the <c>PageSize</c> and <c>PageNumber</c> request parameters become invalid, and the <c>TotalCount</c> value in the response is invalid.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>A cloud disk with the multi-attach feature enabled can be attached to multiple instances. You can view all attachment information of the cloud disk based on the <c>Attachment</c> list in the response.
        /// When you invoke API operations by using Cloud Assistant CLI, request parameter values of different data types must meet format requirements. For more information, see <a href="https://help.aliyun.com/document_detail/110340.html">CLI parameter formats</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClusterDisksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClusterDisksResponse
        /// </returns>
        public DescribeDedicatedBlockStorageClusterDisksResponse DescribeDedicatedBlockStorageClusterDisksWithOptions(DescribeDedicatedBlockStorageClusterDisksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "DescribeDedicatedBlockStorageClusterDisks",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDedicatedBlockStorageClusterDisksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of one or more cloud disks in a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can use one of the following methods to view the returned data:<list type="bullet">
        /// <item><description>Method 1: Set the query token by using <c>NextToken</c>. The value is the <c>NextToken</c> parameter value returned from the previous call to DescribeDisks. Then, set the maximum number of entries per page by using <c>MaxResults</c>.</description></item>
        /// <item><description>Method 2: Set the number of entries per page by using <c>PageSize</c>, and then set the page number by using <c>PageNumber</c>.
        /// You can use only one of the preceding methods. Use Method 1 when a large number of entries are returned. If <c>NextToken</c> is specified, the <c>PageSize</c> and <c>PageNumber</c> request parameters become invalid, and the <c>TotalCount</c> value in the response is invalid.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>A cloud disk with the multi-attach feature enabled can be attached to multiple instances. You can view all attachment information of the cloud disk based on the <c>Attachment</c> list in the response.
        /// When you invoke API operations by using Cloud Assistant CLI, request parameter values of different data types must meet format requirements. For more information, see <a href="https://help.aliyun.com/document_detail/110340.html">CLI parameter formats</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClusterDisksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClusterDisksResponse
        /// </returns>
        public async Task<DescribeDedicatedBlockStorageClusterDisksResponse> DescribeDedicatedBlockStorageClusterDisksWithOptionsAsync(DescribeDedicatedBlockStorageClusterDisksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "DescribeDedicatedBlockStorageClusterDisks",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDedicatedBlockStorageClusterDisksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of one or more cloud disks in a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can use one of the following methods to view the returned data:<list type="bullet">
        /// <item><description>Method 1: Set the query token by using <c>NextToken</c>. The value is the <c>NextToken</c> parameter value returned from the previous call to DescribeDisks. Then, set the maximum number of entries per page by using <c>MaxResults</c>.</description></item>
        /// <item><description>Method 2: Set the number of entries per page by using <c>PageSize</c>, and then set the page number by using <c>PageNumber</c>.
        /// You can use only one of the preceding methods. Use Method 1 when a large number of entries are returned. If <c>NextToken</c> is specified, the <c>PageSize</c> and <c>PageNumber</c> request parameters become invalid, and the <c>TotalCount</c> value in the response is invalid.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>A cloud disk with the multi-attach feature enabled can be attached to multiple instances. You can view all attachment information of the cloud disk based on the <c>Attachment</c> list in the response.
        /// When you invoke API operations by using Cloud Assistant CLI, request parameter values of different data types must meet format requirements. For more information, see <a href="https://help.aliyun.com/document_detail/110340.html">CLI parameter formats</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClusterDisksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClusterDisksResponse
        /// </returns>
        public DescribeDedicatedBlockStorageClusterDisksResponse DescribeDedicatedBlockStorageClusterDisks(DescribeDedicatedBlockStorageClusterDisksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDedicatedBlockStorageClusterDisksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of one or more cloud disks in a dedicated block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <list type="bullet">
        /// <item><description>You can use one of the following methods to view the returned data:<list type="bullet">
        /// <item><description>Method 1: Set the query token by using <c>NextToken</c>. The value is the <c>NextToken</c> parameter value returned from the previous call to DescribeDisks. Then, set the maximum number of entries per page by using <c>MaxResults</c>.</description></item>
        /// <item><description>Method 2: Set the number of entries per page by using <c>PageSize</c>, and then set the page number by using <c>PageNumber</c>.
        /// You can use only one of the preceding methods. Use Method 1 when a large number of entries are returned. If <c>NextToken</c> is specified, the <c>PageSize</c> and <c>PageNumber</c> request parameters become invalid, and the <c>TotalCount</c> value in the response is invalid.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>A cloud disk with the multi-attach feature enabled can be attached to multiple instances. You can view all attachment information of the cloud disk based on the <c>Attachment</c> list in the response.
        /// When you invoke API operations by using Cloud Assistant CLI, request parameter values of different data types must meet format requirements. For more information, see <a href="https://help.aliyun.com/document_detail/110340.html">CLI parameter formats</a>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClusterDisksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClusterDisksResponse
        /// </returns>
        public async Task<DescribeDedicatedBlockStorageClusterDisksResponse> DescribeDedicatedBlockStorageClusterDisksAsync(DescribeDedicatedBlockStorageClusterDisksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDedicatedBlockStorageClusterDisksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the China (Heyuan), Indonesia (Jakarta), and China (Shenzhen) regions.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Request parameters act as filters and use the logical AND operator. If a parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>When performing a paging query, we recommend that you use the MaxResults and NextToken parameters. Instructions: When querying the first page of a paging query, you only need to configure the Settings for MaxResults to limit the number of returned entries. The NextToken value in the response serves as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the NextToken value obtained from the previous response, and configure the Settings for MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClustersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClustersResponse
        /// </returns>
        public DescribeDedicatedBlockStorageClustersResponse DescribeDedicatedBlockStorageClustersWithOptions(DescribeDedicatedBlockStorageClustersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DedicatedBlockStorageClusterId))
            {
                query["DedicatedBlockStorageClusterId"] = request.DedicatedBlockStorageClusterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AzoneId))
            {
                body["AzoneId"] = request.AzoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Category))
            {
                body["Category"] = request.Category;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDedicatedBlockStorageClusters",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDedicatedBlockStorageClustersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the China (Heyuan), Indonesia (Jakarta), and China (Shenzhen) regions.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Request parameters act as filters and use the logical AND operator. If a parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>When performing a paging query, we recommend that you use the MaxResults and NextToken parameters. Instructions: When querying the first page of a paging query, you only need to configure the Settings for MaxResults to limit the number of returned entries. The NextToken value in the response serves as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the NextToken value obtained from the previous response, and configure the Settings for MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClustersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClustersResponse
        /// </returns>
        public async Task<DescribeDedicatedBlockStorageClustersResponse> DescribeDedicatedBlockStorageClustersWithOptionsAsync(DescribeDedicatedBlockStorageClustersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DedicatedBlockStorageClusterId))
            {
                query["DedicatedBlockStorageClusterId"] = request.DedicatedBlockStorageClusterId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tag))
            {
                query["Tag"] = request.Tag;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AzoneId))
            {
                body["AzoneId"] = request.AzoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Category))
            {
                body["Category"] = request.Category;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDedicatedBlockStorageClusters",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDedicatedBlockStorageClustersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the China (Heyuan), Indonesia (Jakarta), and China (Shenzhen) regions.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Request parameters act as filters and use the logical AND operator. If a parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>When performing a paging query, we recommend that you use the MaxResults and NextToken parameters. Instructions: When querying the first page of a paging query, you only need to configure the Settings for MaxResults to limit the number of returned entries. The NextToken value in the response serves as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the NextToken value obtained from the previous response, and configure the Settings for MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClustersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClustersResponse
        /// </returns>
        public DescribeDedicatedBlockStorageClustersResponse DescribeDedicatedBlockStorageClusters(DescribeDedicatedBlockStorageClustersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDedicatedBlockStorageClustersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the China (Heyuan), Indonesia (Jakarta), and China (Shenzhen) regions.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Request parameters act as filters and use the logical AND operator. If a parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>When performing a paging query, we recommend that you use the MaxResults and NextToken parameters. Instructions: When querying the first page of a paging query, you only need to configure the Settings for MaxResults to limit the number of returned entries. The NextToken value in the response serves as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the NextToken value obtained from the previous response, and configure the Settings for MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDedicatedBlockStorageClustersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDedicatedBlockStorageClustersResponse
        /// </returns>
        public async Task<DescribeDedicatedBlockStorageClustersResponse> DescribeDedicatedBlockStorageClustersAsync(DescribeDedicatedBlockStorageClustersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDedicatedBlockStorageClustersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries diagnostic reports.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiagnoseReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiagnoseReportResponse
        /// </returns>
        public DescribeDiagnoseReportResponse DescribeDiagnoseReportWithOptions(DescribeDiagnoseReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiagnoseType))
            {
                query["DiagnoseType"] = request.DiagnoseType;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportIds))
            {
                query["ReportIds"] = request.ReportIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIds))
            {
                query["ResourceIds"] = request.ResourceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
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
                Action = "DescribeDiagnoseReport",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiagnoseReportResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries diagnostic reports.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiagnoseReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiagnoseReportResponse
        /// </returns>
        public async Task<DescribeDiagnoseReportResponse> DescribeDiagnoseReportWithOptionsAsync(DescribeDiagnoseReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiagnoseType))
            {
                query["DiagnoseType"] = request.DiagnoseType;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportIds))
            {
                query["ReportIds"] = request.ReportIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIds))
            {
                query["ResourceIds"] = request.ResourceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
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
                Action = "DescribeDiagnoseReport",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiagnoseReportResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries diagnostic reports.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiagnoseReportRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiagnoseReportResponse
        /// </returns>
        public DescribeDiagnoseReportResponse DescribeDiagnoseReport(DescribeDiagnoseReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDiagnoseReportWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries diagnostic reports.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiagnoseReportRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiagnoseReportResponse
        /// </returns>
        public async Task<DescribeDiagnoseReportResponse> DescribeDiagnoseReportAsync(DescribeDiagnoseReportRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDiagnoseReportWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the second-level monitoring data of a single cloud disk.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A single query returns a maximum of 400 data entries. The value of <c>(EndTime - StartTime) / Period</c> cannot exceed 400.</description></item>
        /// <item><description>A single query can retrieve monitoring data from the last three days. The time specified by <c>StartTime</c> cannot be more than three days earlier than the current time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskMonitorDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskMonitorDataResponse
        /// </returns>
        public DescribeDiskMonitorDataResponse DescribeDiskMonitorDataWithOptions(DescribeDiskMonitorDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                query["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDiskMonitorData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskMonitorDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the second-level monitoring data of a single cloud disk.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A single query returns a maximum of 400 data entries. The value of <c>(EndTime - StartTime) / Period</c> cannot exceed 400.</description></item>
        /// <item><description>A single query can retrieve monitoring data from the last three days. The time specified by <c>StartTime</c> cannot be more than three days earlier than the current time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskMonitorDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskMonitorDataResponse
        /// </returns>
        public async Task<DescribeDiskMonitorDataResponse> DescribeDiskMonitorDataWithOptionsAsync(DescribeDiskMonitorDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                query["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDiskMonitorData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskMonitorDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the second-level monitoring data of a single cloud disk.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A single query returns a maximum of 400 data entries. The value of <c>(EndTime - StartTime) / Period</c> cannot exceed 400.</description></item>
        /// <item><description>A single query can retrieve monitoring data from the last three days. The time specified by <c>StartTime</c> cannot be more than three days earlier than the current time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskMonitorDataRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskMonitorDataResponse
        /// </returns>
        public DescribeDiskMonitorDataResponse DescribeDiskMonitorData(DescribeDiskMonitorDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDiskMonitorDataWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the second-level monitoring data of a single cloud disk.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>A single query returns a maximum of 400 data entries. The value of <c>(EndTime - StartTime) / Period</c> cannot exceed 400.</description></item>
        /// <item><description>A single query can retrieve monitoring data from the last three days. The time specified by <c>StartTime</c> cannot be more than three days earlier than the current time.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskMonitorDataRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskMonitorDataResponse
        /// </returns>
        public async Task<DescribeDiskMonitorDataResponse> DescribeDiskMonitorDataAsync(DescribeDiskMonitorDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDiskMonitorDataWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pair-consistent groups in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <para>To perform a paged query, you can use the MaxResults and NextToken parameters.
        /// When you query the first page, set <c>MaxResults</c> to specify the number of entries to return. The <c>NextToken</c> value in the response is the token used to query subsequent pages. To query a subsequent page, set <c>NextToken</c> to the value from the previous response and set MaxResults to specify the number of entries for the current page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaGroupsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaGroupsResponse
        /// </returns>
        public DescribeDiskReplicaGroupsResponse DescribeDiskReplicaGroupsWithOptions(DescribeDiskReplicaGroupsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupIds))
            {
                query["GroupIds"] = request.GroupIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Site))
            {
                query["Site"] = request.Site;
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
                Action = "DescribeDiskReplicaGroups",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaGroupsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pair-consistent groups in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <para>To perform a paged query, you can use the MaxResults and NextToken parameters.
        /// When you query the first page, set <c>MaxResults</c> to specify the number of entries to return. The <c>NextToken</c> value in the response is the token used to query subsequent pages. To query a subsequent page, set <c>NextToken</c> to the value from the previous response and set MaxResults to specify the number of entries for the current page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaGroupsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaGroupsResponse
        /// </returns>
        public async Task<DescribeDiskReplicaGroupsResponse> DescribeDiskReplicaGroupsWithOptionsAsync(DescribeDiskReplicaGroupsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupIds))
            {
                query["GroupIds"] = request.GroupIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Site))
            {
                query["Site"] = request.Site;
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
                Action = "DescribeDiskReplicaGroups",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaGroupsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pair-consistent groups in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <para>To perform a paged query, you can use the MaxResults and NextToken parameters.
        /// When you query the first page, set <c>MaxResults</c> to specify the number of entries to return. The <c>NextToken</c> value in the response is the token used to query subsequent pages. To query a subsequent page, set <c>NextToken</c> to the value from the previous response and set MaxResults to specify the number of entries for the current page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaGroupsResponse
        /// </returns>
        public DescribeDiskReplicaGroupsResponse DescribeDiskReplicaGroups(DescribeDiskReplicaGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDiskReplicaGroupsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pair-consistent groups in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <para>To perform a paged query, you can use the MaxResults and NextToken parameters.
        /// When you query the first page, set <c>MaxResults</c> to specify the number of entries to return. The <c>NextToken</c> value in the response is the token used to query subsequent pages. To query a subsequent page, set <c>NextToken</c> to the value from the previous response and set MaxResults to specify the number of entries for the current page.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaGroupsResponse
        /// </returns>
        public async Task<DescribeDiskReplicaGroupsResponse> DescribeDiskReplicaGroupsAsync(DescribeDiskReplicaGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDiskReplicaGroupsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the replication progress of a replication pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairProgressRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairProgressResponse
        /// </returns>
        public DescribeDiskReplicaPairProgressResponse DescribeDiskReplicaPairProgressWithOptions(DescribeDiskReplicaPairProgressRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDiskReplicaPairProgress",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaPairProgressResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the replication progress of a replication pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairProgressRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairProgressResponse
        /// </returns>
        public async Task<DescribeDiskReplicaPairProgressResponse> DescribeDiskReplicaPairProgressWithOptionsAsync(DescribeDiskReplicaPairProgressRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDiskReplicaPairProgress",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaPairProgressResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the replication progress of a replication pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairProgressRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairProgressResponse
        /// </returns>
        public DescribeDiskReplicaPairProgressResponse DescribeDiskReplicaPairProgress(DescribeDiskReplicaPairProgressRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDiskReplicaPairProgressWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the replication progress of a replication pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairProgressRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairProgressResponse
        /// </returns>
        public async Task<DescribeDiskReplicaPairProgressResponse> DescribeDiskReplicaPairProgressAsync(DescribeDiskReplicaPairProgressRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDiskReplicaPairProgressWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pairs in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support asynchronous replication, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for disks</a>.</description></item>
        /// <item><description>If the primary or secondary disk of an asynchronous replication pair is in the specified region, the query returns information about that replication pair.</description></item>
        /// <item><description>To perform a paged query, use the MaxResults and NextToken parameters. For the first page, set MaxResults to limit the number of entries returned. The <c>NextToken</c> value in the response is the token for the next page. For subsequent pages, set <c>NextToken</c> to the value from the previous response and set <c>MaxResults</c> to limit the number of entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairsResponse
        /// </returns>
        public DescribeDiskReplicaPairsResponse DescribeDiskReplicaPairsWithOptions(DescribeDiskReplicaPairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairIds))
            {
                query["PairIds"] = request.PairIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Site))
            {
                query["Site"] = request.Site;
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
                Action = "DescribeDiskReplicaPairs",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaPairsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pairs in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support asynchronous replication, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for disks</a>.</description></item>
        /// <item><description>If the primary or secondary disk of an asynchronous replication pair is in the specified region, the query returns information about that replication pair.</description></item>
        /// <item><description>To perform a paged query, use the MaxResults and NextToken parameters. For the first page, set MaxResults to limit the number of entries returned. The <c>NextToken</c> value in the response is the token for the next page. For subsequent pages, set <c>NextToken</c> to the value from the previous response and set <c>MaxResults</c> to limit the number of entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairsResponse
        /// </returns>
        public async Task<DescribeDiskReplicaPairsResponse> DescribeDiskReplicaPairsWithOptionsAsync(DescribeDiskReplicaPairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairIds))
            {
                query["PairIds"] = request.PairIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Site))
            {
                query["Site"] = request.Site;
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
                Action = "DescribeDiskReplicaPairs",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDiskReplicaPairsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pairs in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support asynchronous replication, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for disks</a>.</description></item>
        /// <item><description>If the primary or secondary disk of an asynchronous replication pair is in the specified region, the query returns information about that replication pair.</description></item>
        /// <item><description>To perform a paged query, use the MaxResults and NextToken parameters. For the first page, set MaxResults to limit the number of entries returned. The <c>NextToken</c> value in the response is the token for the next page. For subsequent pages, set <c>NextToken</c> to the value from the previous response and set <c>MaxResults</c> to limit the number of entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairsResponse
        /// </returns>
        public DescribeDiskReplicaPairsResponse DescribeDiskReplicaPairs(DescribeDiskReplicaPairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDiskReplicaPairsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries information about one or more replication pairs in a specified region.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support asynchronous replication, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for disks</a>.</description></item>
        /// <item><description>If the primary or secondary disk of an asynchronous replication pair is in the specified region, the query returns information about that replication pair.</description></item>
        /// <item><description>To perform a paged query, use the MaxResults and NextToken parameters. For the first page, set MaxResults to limit the number of entries returned. The <c>NextToken</c> value in the response is the token for the next page. For subsequent pages, set <c>NextToken</c> to the value from the previous response and set <c>MaxResults</c> to limit the number of entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeDiskReplicaPairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDiskReplicaPairsResponse
        /// </returns>
        public async Task<DescribeDiskReplicaPairsResponse> DescribeDiskReplicaPairsAsync(DescribeDiskReplicaPairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDiskReplicaPairsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries enterprise snapshot policies by specifying parameters such as PolicyIds, ResourceGroupId, and Tag.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeEnterpriseSnapshotPolicyResponse
        /// </returns>
        public DescribeEnterpriseSnapshotPolicyResponse DescribeEnterpriseSnapshotPolicyWithOptions(DescribeEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIds))
            {
                query["DiskIds"] = request.DiskIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyIds))
            {
                query["PolicyIds"] = request.PolicyIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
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
                Action = "DescribeEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries enterprise snapshot policies by specifying parameters such as PolicyIds, ResourceGroupId, and Tag.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<DescribeEnterpriseSnapshotPolicyResponse> DescribeEnterpriseSnapshotPolicyWithOptionsAsync(DescribeEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIds))
            {
                query["DiskIds"] = request.DiskIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyIds))
            {
                query["PolicyIds"] = request.PolicyIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceGroupId))
            {
                query["ResourceGroupId"] = request.ResourceGroupId;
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
                Action = "DescribeEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries enterprise snapshot policies by specifying parameters such as PolicyIds, ResourceGroupId, and Tag.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeEnterpriseSnapshotPolicyResponse
        /// </returns>
        public DescribeEnterpriseSnapshotPolicyResponse DescribeEnterpriseSnapshotPolicy(DescribeEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries enterprise snapshot policies by specifying parameters such as PolicyIds, ResourceGroupId, and Tag.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<DescribeEnterpriseSnapshotPolicyResponse> DescribeEnterpriseSnapshotPolicyAsync(DescribeEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries risk events for cloud disks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEventsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeEventsResponse
        /// </returns>
        public DescribeEventsResponse DescribeEventsWithOptions(DescribeEventsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EventLevel))
            {
                query["EventLevel"] = request.EventLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EventName))
            {
                query["EventName"] = request.EventName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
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
                Action = "DescribeEvents",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeEventsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries risk events for cloud disks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEventsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeEventsResponse
        /// </returns>
        public async Task<DescribeEventsResponse> DescribeEventsWithOptionsAsync(DescribeEventsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EventLevel))
            {
                query["EventLevel"] = request.EventLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EventName))
            {
                query["EventName"] = request.EventName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["ResourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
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
                Action = "DescribeEvents",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeEventsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries risk events for cloud disks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeEventsResponse
        /// </returns>
        public DescribeEventsResponse DescribeEvents(DescribeEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeEventsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries risk events for cloud disks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeEventsResponse
        /// </returns>
        public async Task<DescribeEventsResponse> DescribeEventsAsync(DescribeEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeEventsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries one or more block storage cloud disks that you have created.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeLensMonitorDisksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensMonitorDisksResponse
        /// </returns>
        public DescribeLensMonitorDisksResponse DescribeLensMonitorDisksWithOptions(DescribeLensMonitorDisksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskCategory))
            {
                query["DiskCategory"] = request.DiskCategory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIdPattern))
            {
                query["DiskIdPattern"] = request.DiskIdPattern;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIds))
            {
                query["DiskIds"] = request.DiskIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EcsInstanceId))
            {
                query["EcsInstanceId"] = request.EcsInstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LensTags))
            {
                query["LensTags"] = request.LensTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "DescribeLensMonitorDisks",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeLensMonitorDisksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries one or more block storage cloud disks that you have created.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeLensMonitorDisksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensMonitorDisksResponse
        /// </returns>
        public async Task<DescribeLensMonitorDisksResponse> DescribeLensMonitorDisksWithOptionsAsync(DescribeLensMonitorDisksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskCategory))
            {
                query["DiskCategory"] = request.DiskCategory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIdPattern))
            {
                query["DiskIdPattern"] = request.DiskIdPattern;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskIds))
            {
                query["DiskIds"] = request.DiskIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EcsInstanceId))
            {
                query["EcsInstanceId"] = request.EcsInstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LensTags))
            {
                query["LensTags"] = request.LensTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "DescribeLensMonitorDisks",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeLensMonitorDisksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries one or more block storage cloud disks that you have created.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeLensMonitorDisksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensMonitorDisksResponse
        /// </returns>
        public DescribeLensMonitorDisksResponse DescribeLensMonitorDisks(DescribeLensMonitorDisksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeLensMonitorDisksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries one or more block storage cloud disks that you have created.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeLensMonitorDisksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensMonitorDisksResponse
        /// </returns>
        public async Task<DescribeLensMonitorDisksResponse> DescribeLensMonitorDisksAsync(DescribeLensMonitorDisksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeLensMonitorDisksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of the EBS Lens service activated by the user.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensServiceStatusResponse
        /// </returns>
        public DescribeLensServiceStatusResponse DescribeLensServiceStatusWithOptions(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeLensServiceStatus",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeLensServiceStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of the EBS Lens service activated by the user.</para>
        /// </summary>
        /// 
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeLensServiceStatusResponse
        /// </returns>
        public async Task<DescribeLensServiceStatusResponse> DescribeLensServiceStatusWithOptionsAsync(AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest();
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeLensServiceStatus",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeLensServiceStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of the EBS Lens service activated by the user.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DescribeLensServiceStatusResponse
        /// </returns>
        public DescribeLensServiceStatusResponse DescribeLensServiceStatus()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeLensServiceStatusWithOptions(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the status of the EBS Lens service activated by the user.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DescribeLensServiceStatusResponse
        /// </returns>
        public async Task<DescribeLensServiceStatusResponse> DescribeLensServiceStatusAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeLensServiceStatusWithOptionsAsync(runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries resource monitoring metrics.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// DescribeMetricDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeMetricDataResponse
        /// </returns>
        public DescribeMetricDataResponse DescribeMetricDataWithOptions(DescribeMetricDataRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            DescribeMetricDataShrinkRequest request = new DescribeMetricDataShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupByLabels))
            {
                request.GroupByLabelsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupByLabels, "GroupByLabels", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggreOps))
            {
                query["AggreOps"] = request.AggreOps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggreOverLineOps))
            {
                query["AggreOverLineOps"] = request.AggreOverLineOps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Dimensions))
            {
                query["Dimensions"] = request.Dimensions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByLabelsShrink))
            {
                query["GroupByLabels"] = request.GroupByLabelsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MetricName))
            {
                query["MetricName"] = request.MetricName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeMetricData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeMetricDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries resource monitoring metrics.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// DescribeMetricDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeMetricDataResponse
        /// </returns>
        public async Task<DescribeMetricDataResponse> DescribeMetricDataWithOptionsAsync(DescribeMetricDataRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            DescribeMetricDataShrinkRequest request = new DescribeMetricDataShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupByLabels))
            {
                request.GroupByLabelsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupByLabels, "GroupByLabels", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggreOps))
            {
                query["AggreOps"] = request.AggreOps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggreOverLineOps))
            {
                query["AggreOverLineOps"] = request.AggreOverLineOps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Dimensions))
            {
                query["Dimensions"] = request.Dimensions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByLabelsShrink))
            {
                query["GroupByLabels"] = request.GroupByLabelsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MetricName))
            {
                query["MetricName"] = request.MetricName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                query["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeMetricData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeMetricDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries resource monitoring metrics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeMetricDataRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeMetricDataResponse
        /// </returns>
        public DescribeMetricDataResponse DescribeMetricData(DescribeMetricDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeMetricDataWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries resource monitoring metrics.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeMetricDataRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeMetricDataResponse
        /// </returns>
        public async Task<DescribeMetricDataResponse> DescribeMetricDataAsync(DescribeMetricDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeMetricDataWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills initiated for a replication pair when the disk in the current region serves as the secondary disk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribePairDrillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribePairDrillsResponse
        /// </returns>
        public DescribePairDrillsResponse DescribePairDrillsWithOptions(DescribePairDrillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "DescribePairDrills",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribePairDrillsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills initiated for a replication pair when the disk in the current region serves as the secondary disk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribePairDrillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribePairDrillsResponse
        /// </returns>
        public async Task<DescribePairDrillsResponse> DescribePairDrillsWithOptionsAsync(DescribePairDrillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "DescribePairDrills",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribePairDrillsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills initiated for a replication pair when the disk in the current region serves as the secondary disk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribePairDrillsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribePairDrillsResponse
        /// </returns>
        public DescribePairDrillsResponse DescribePairDrills(DescribePairDrillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribePairDrillsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills initiated for a replication pair when the disk in the current region serves as the secondary disk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribePairDrillsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribePairDrillsResponse
        /// </returns>
        public async Task<DescribePairDrillsResponse> DescribePairDrillsAsync(DescribePairDrillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribePairDrillsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions supported by Elastic Block Storage (EBS) features, including asynchronous replication, EBS Lens, and dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public DescribeRegionsResponse DescribeRegionsWithOptions(DescribeRegionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AcceptLanguage))
            {
                query["AcceptLanguage"] = request.AcceptLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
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
                Action = "DescribeRegions",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions supported by Elastic Block Storage (EBS) features, including asynchronous replication, EBS Lens, and dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public async Task<DescribeRegionsResponse> DescribeRegionsWithOptionsAsync(DescribeRegionsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AcceptLanguage))
            {
                query["AcceptLanguage"] = request.AcceptLanguage;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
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
                Action = "DescribeRegions",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRegionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions supported by Elastic Block Storage (EBS) features, including asynchronous replication, EBS Lens, and dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public DescribeRegionsResponse DescribeRegions(DescribeRegionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeRegionsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the regions supported by Elastic Block Storage (EBS) features, including asynchronous replication, EBS Lens, and dedicated block storage clusters.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRegionsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRegionsResponse
        /// </returns>
        public async Task<DescribeRegionsResponse> DescribeRegionsAsync(DescribeRegionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeRegionsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills that were performed on the replication pair-consistent group whose secondary disk resides in a specific region.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeReplicaGroupDrillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeReplicaGroupDrillsResponse
        /// </returns>
        public DescribeReplicaGroupDrillsResponse DescribeReplicaGroupDrillsWithOptions(DescribeReplicaGroupDrillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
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
                Action = "DescribeReplicaGroupDrills",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeReplicaGroupDrillsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills that were performed on the replication pair-consistent group whose secondary disk resides in a specific region.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeReplicaGroupDrillsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeReplicaGroupDrillsResponse
        /// </returns>
        public async Task<DescribeReplicaGroupDrillsResponse> DescribeReplicaGroupDrillsWithOptionsAsync(DescribeReplicaGroupDrillsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrillId))
            {
                query["DrillId"] = request.DrillId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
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
                Action = "DescribeReplicaGroupDrills",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeReplicaGroupDrillsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills that were performed on the replication pair-consistent group whose secondary disk resides in a specific region.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeReplicaGroupDrillsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeReplicaGroupDrillsResponse
        /// </returns>
        public DescribeReplicaGroupDrillsResponse DescribeReplicaGroupDrills(DescribeReplicaGroupDrillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeReplicaGroupDrillsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery drills that were performed on the replication pair-consistent group whose secondary disk resides in a specific region.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeReplicaGroupDrillsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeReplicaGroupDrillsResponse
        /// </returns>
        public async Task<DescribeReplicaGroupDrillsResponse> DescribeReplicaGroupDrillsAsync(DescribeReplicaGroupDrillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeReplicaGroupDrillsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the default configurations of Solutions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSolutionInstanceConfigurationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSolutionInstanceConfigurationResponse
        /// </returns>
        public DescribeSolutionInstanceConfigurationResponse DescribeSolutionInstanceConfigurationWithOptions(DescribeSolutionInstanceConfigurationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                query["Parameters"] = request.Parameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SolutionId))
            {
                query["SolutionId"] = request.SolutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSolutionInstanceConfiguration",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSolutionInstanceConfigurationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the default configurations of Solutions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSolutionInstanceConfigurationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSolutionInstanceConfigurationResponse
        /// </returns>
        public async Task<DescribeSolutionInstanceConfigurationResponse> DescribeSolutionInstanceConfigurationWithOptionsAsync(DescribeSolutionInstanceConfigurationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Parameters))
            {
                query["Parameters"] = request.Parameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SolutionId))
            {
                query["SolutionId"] = request.SolutionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSolutionInstanceConfiguration",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSolutionInstanceConfigurationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the default configurations of Solutions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSolutionInstanceConfigurationRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSolutionInstanceConfigurationResponse
        /// </returns>
        public DescribeSolutionInstanceConfigurationResponse DescribeSolutionInstanceConfiguration(DescribeSolutionInstanceConfigurationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSolutionInstanceConfigurationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the default configurations of Solutions.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSolutionInstanceConfigurationRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSolutionInstanceConfigurationResponse
        /// </returns>
        public async Task<DescribeSolutionInstanceConfigurationResponse> DescribeSolutionInstanceConfigurationAsync(DescribeSolutionInstanceConfigurationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSolutionInstanceConfigurationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk Snapshot tagKeys</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <para>Query the tag key-value pairs of user\&quot;s cloud disk and snapshot. The search scope can be narrowed down by using filterTagKey.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagKeysRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagKeysResponse
        /// </returns>
        public DescribeUserTagKeysResponse DescribeUserTagKeysWithOptions(DescribeUserTagKeysRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagFilterKey))
            {
                body["TagFilterKey"] = request.TagFilterKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeUserTagKeys",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeUserTagKeysResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk Snapshot tagKeys</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <para>Query the tag key-value pairs of user\&quot;s cloud disk and snapshot. The search scope can be narrowed down by using filterTagKey.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagKeysRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagKeysResponse
        /// </returns>
        public async Task<DescribeUserTagKeysResponse> DescribeUserTagKeysWithOptionsAsync(DescribeUserTagKeysRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagFilterKey))
            {
                body["TagFilterKey"] = request.TagFilterKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeUserTagKeys",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeUserTagKeysResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk Snapshot tagKeys</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <para>Query the tag key-value pairs of user\&quot;s cloud disk and snapshot. The search scope can be narrowed down by using filterTagKey.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagKeysResponse
        /// </returns>
        public DescribeUserTagKeysResponse DescribeUserTagKeys(DescribeUserTagKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeUserTagKeysWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk Snapshot tagKeys</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <para>Query the tag key-value pairs of user\&quot;s cloud disk and snapshot. The search scope can be narrowed down by using filterTagKey.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagKeysResponse
        /// </returns>
        public async Task<DescribeUserTagKeysResponse> DescribeUserTagKeysAsync(DescribeUserTagKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeUserTagKeysWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk and Snapshot tagValues</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the following regions: South China 2 (Heyuan), Indonesia (Jakarta), and South China 1 (Shenzhen).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The request parameters act as a filter, with a logical AND relationship. If any parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>For paginated queries, it is recommended to use the MaxResults and NextToken parameters. Usage instructions: When querying the first page, set only MaxResults to limit the number of returned entries. The NextToken in the response will serve as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the value obtained from the previous response, and set MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagValuesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagValuesResponse
        /// </returns>
        public DescribeUserTagValuesResponse DescribeUserTagValuesWithOptions(DescribeUserTagValuesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagFilterValue))
            {
                body["TagFilterValue"] = request.TagFilterValue;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKey))
            {
                body["TagKey"] = request.TagKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeUserTagValues",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeUserTagValuesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk and Snapshot tagValues</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the following regions: South China 2 (Heyuan), Indonesia (Jakarta), and South China 1 (Shenzhen).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The request parameters act as a filter, with a logical AND relationship. If any parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>For paginated queries, it is recommended to use the MaxResults and NextToken parameters. Usage instructions: When querying the first page, set only MaxResults to limit the number of returned entries. The NextToken in the response will serve as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the value obtained from the previous response, and set MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagValuesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagValuesResponse
        /// </returns>
        public async Task<DescribeUserTagValuesResponse> DescribeUserTagValuesWithOptionsAsync(DescribeUserTagValuesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                body["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                body["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagFilterValue))
            {
                body["TagFilterValue"] = request.TagFilterValue;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagKey))
            {
                body["TagKey"] = request.TagKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeUserTagValues",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeUserTagValuesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk and Snapshot tagValues</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the following regions: South China 2 (Heyuan), Indonesia (Jakarta), and South China 1 (Shenzhen).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The request parameters act as a filter, with a logical AND relationship. If any parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>For paginated queries, it is recommended to use the MaxResults and NextToken parameters. Usage instructions: When querying the first page, set only MaxResults to limit the number of returned entries. The NextToken in the response will serve as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the value obtained from the previous response, and set MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagValuesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagValuesResponse
        /// </returns>
        public DescribeUserTagValuesResponse DescribeUserTagValues(DescribeUserTagValuesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeUserTagValuesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Centralized Role: Query User Disk and Snapshot tagValues</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Interface Description</h2>
        /// <remarks>
        /// <para>The dedicated block storage cluster feature is currently supported in the following regions: South China 2 (Heyuan), Indonesia (Jakarta), and South China 1 (Shenzhen).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The request parameters act as a filter, with a logical AND relationship. If any parameter is empty, the filter does not take effect.</description></item>
        /// <item><description>For paginated queries, it is recommended to use the MaxResults and NextToken parameters. Usage instructions: When querying the first page, set only MaxResults to limit the number of returned entries. The NextToken in the response will serve as the token for querying subsequent pages. When querying subsequent pages, set the NextToken parameter to the value obtained from the previous response, and set MaxResults to limit the number of returned entries.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DescribeUserTagValuesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeUserTagValuesResponse
        /// </returns>
        public async Task<DescribeUserTagValuesResponse> DescribeUserTagValuesAsync(DescribeUserTagValuesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeUserTagValuesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs in a replication pair-consistent group. When the primary disks of specific replication pairs in a replication pair-consistent group fail, you can call this operation to enable the read and write permissions on the secondary disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>In Failover</b> (<c>failovering</c>), <b>Failover Failed</b> (<c>failover_failed</c>), or <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair-consistent group enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>Before you perform a failover, make sure that the first full data synchronization is completed between the primary site and secondary site.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaGroupResponse
        /// </returns>
        public FailoverDiskReplicaGroupResponse FailoverDiskReplicaGroupWithOptions(FailoverDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FailoverDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailoverDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs in a replication pair-consistent group. When the primary disks of specific replication pairs in a replication pair-consistent group fail, you can call this operation to enable the read and write permissions on the secondary disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>In Failover</b> (<c>failovering</c>), <b>Failover Failed</b> (<c>failover_failed</c>), or <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair-consistent group enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>Before you perform a failover, make sure that the first full data synchronization is completed between the primary site and secondary site.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaGroupResponse
        /// </returns>
        public async Task<FailoverDiskReplicaGroupResponse> FailoverDiskReplicaGroupWithOptionsAsync(FailoverDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FailoverDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailoverDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs in a replication pair-consistent group. When the primary disks of specific replication pairs in a replication pair-consistent group fail, you can call this operation to enable the read and write permissions on the secondary disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>In Failover</b> (<c>failovering</c>), <b>Failover Failed</b> (<c>failover_failed</c>), or <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair-consistent group enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>Before you perform a failover, make sure that the first full data synchronization is completed between the primary site and secondary site.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaGroupResponse
        /// </returns>
        public FailoverDiskReplicaGroupResponse FailoverDiskReplicaGroup(FailoverDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return FailoverDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs in a replication pair-consistent group. When the primary disks of specific replication pairs in a replication pair-consistent group fail, you can call this operation to enable the read and write permissions on the secondary disks.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), <b>Stopped</b> (<c>stopped</c>), <b>In Failover</b> (<c>failovering</c>), <b>Failover Failed</b> (<c>failover_failed</c>), or <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair-consistent group enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// <item><description>Before you perform a failover, make sure that the first full data synchronization is completed between the primary site and secondary site.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaGroupResponse
        /// </returns>
        public async Task<FailoverDiskReplicaGroupResponse> FailoverDiskReplicaGroupAsync(FailoverDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await FailoverDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable failover cannot be in the <b>Invalid</b> (<c>invalid</c>) or <b>Deleted</b> (<c>deleted</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaPairResponse
        /// </returns>
        public FailoverDiskReplicaPairResponse FailoverDiskReplicaPairWithOptions(FailoverDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FailoverDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailoverDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable failover cannot be in the <b>Invalid</b> (<c>invalid</c>) or <b>Deleted</b> (<c>deleted</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaPairResponse
        /// </returns>
        public async Task<FailoverDiskReplicaPairResponse> FailoverDiskReplicaPairWithOptionsAsync(FailoverDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FailoverDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailoverDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable failover cannot be in the <b>Invalid</b> (<c>invalid</c>) or <b>Deleted</b> (<c>deleted</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaPairResponse
        /// </returns>
        public FailoverDiskReplicaPairResponse FailoverDiskReplicaPair(FailoverDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return FailoverDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the failover feature for replication pairs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable failover cannot be in the <b>Invalid</b> (<c>invalid</c>) or <b>Deleted</b> (<c>deleted</c>) state.</description></item>
        /// <item><description>After a failover is performed, the replication pair enters the <b>Failovered</b> (<c>failovered</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// FailoverDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// FailoverDiskReplicaPairResponse
        /// </returns>
        public async Task<FailoverDiskReplicaPairResponse> FailoverDiskReplicaPairAsync(FailoverDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await FailoverDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDiskPoolResponse
        /// </returns>
        public GetDiskPoolResponse GetDiskPoolWithOptions(GetDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDiskPoolResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDiskPoolResponse
        /// </returns>
        public async Task<GetDiskPoolResponse> GetDiskPoolWithOptionsAsync(GetDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDiskPoolResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDiskPoolResponse
        /// </returns>
        public GetDiskPoolResponse GetDiskPool(GetDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetDiskPoolWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDiskPoolResponse
        /// </returns>
        public async Task<GetDiskPoolResponse> GetDiskPoolAsync(GetDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetDiskPoolWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a user usage report by report ID using the centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public GetReportResponse GetReportWithOptions(GetReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                body["ReportId"] = request.ReportId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReport",
                Version = "2021-07-30",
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
        /// <para>Retrieves a user usage report by report ID using the centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReportRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReportResponse
        /// </returns>
        public async Task<GetReportResponse> GetReportWithOptionsAsync(GetReportRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                body["ReportId"] = request.ReportId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReport",
                Version = "2021-07-30",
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
        /// <para>Retrieves a user usage report by report ID using the centralized role.</para>
        /// </summary>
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
        /// <para>Retrieves a user usage report by report ID using the centralized role.</para>
        /// </summary>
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
        /// <para>Queries a list of DiskPool instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDiskPoolsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDiskPoolsResponse
        /// </returns>
        public ListDiskPoolsResponse ListDiskPoolsWithOptions(ListDiskPoolsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolIds))
            {
                query["DiskPoolIds"] = request.DiskPoolIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                query["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                body["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDiskPools",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDiskPoolsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of DiskPool instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDiskPoolsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDiskPoolsResponse
        /// </returns>
        public async Task<ListDiskPoolsResponse> ListDiskPoolsWithOptionsAsync(ListDiskPoolsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolIds))
            {
                query["DiskPoolIds"] = request.DiskPoolIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                query["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                body["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDiskPools",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDiskPoolsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of DiskPool instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDiskPoolsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDiskPoolsResponse
        /// </returns>
        public ListDiskPoolsResponse ListDiskPools(ListDiskPoolsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListDiskPoolsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of DiskPool instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListDiskPoolsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDiskPoolsResponse
        /// </returns>
        public async Task<ListDiskPoolsResponse> ListDiskPoolsAsync(ListDiskPoolsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListDiskPoolsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the destination regions and zones supported for asynchronous replication in a specified zone.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReplicaEdgeSupportedRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListReplicaEdgeSupportedResponse
        /// </returns>
        public ListReplicaEdgeSupportedResponse ListReplicaEdgeSupportedWithOptions(ListReplicaEdgeSupportedRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Azone))
            {
                query["Azone"] = request.Azone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "ListReplicaEdgeSupported",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListReplicaEdgeSupportedResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the destination regions and zones supported for asynchronous replication in a specified zone.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReplicaEdgeSupportedRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListReplicaEdgeSupportedResponse
        /// </returns>
        public async Task<ListReplicaEdgeSupportedResponse> ListReplicaEdgeSupportedWithOptionsAsync(ListReplicaEdgeSupportedRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Azone))
            {
                query["Azone"] = request.Azone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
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
                Action = "ListReplicaEdgeSupported",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListReplicaEdgeSupportedResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the destination regions and zones supported for asynchronous replication in a specified zone.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReplicaEdgeSupportedRequest
        /// </param>
        /// 
        /// <returns>
        /// ListReplicaEdgeSupportedResponse
        /// </returns>
        public ListReplicaEdgeSupportedResponse ListReplicaEdgeSupported(ListReplicaEdgeSupportedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListReplicaEdgeSupportedWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the destination regions and zones supported for asynchronous replication in a specified zone.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReplicaEdgeSupportedRequest
        /// </param>
        /// 
        /// <returns>
        /// ListReplicaEdgeSupportedResponse
        /// </returns>
        public async Task<ListReplicaEdgeSupportedResponse> ListReplicaEdgeSupportedAsync(ListReplicaEdgeSupportedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListReplicaEdgeSupportedWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical report list for a specified application using a centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReportsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListReportsResponse
        /// </returns>
        public ListReportsResponse ListReportsWithOptions(ListReportsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListReports",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListReportsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical report list for a specified application using a centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReportsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListReportsResponse
        /// </returns>
        public async Task<ListReportsResponse> ListReportsWithOptionsAsync(ListReportsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["MaxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListReports",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListReportsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical report list for a specified application using a centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReportsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListReportsResponse
        /// </returns>
        public ListReportsResponse ListReports(ListReportsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListReportsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the historical report list for a specified application using a centralized role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListReportsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListReportsResponse
        /// </returns>
        public async Task<ListReportsResponse> ListReportsAsync(ListReportsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListReportsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the tag information bound to one or more Elastic Block Storage (EBS) resources, or queries the resource IDs and tag information in a specified non-default resource group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Specify at least one of the following parameters in the request to identify the resources to query:</para>
        /// <list type="bullet">
        /// <item><description><c>ResourceId.N</c></description></item>
        /// <item><description><c>Tag.N</c> (<c>Tag.N.Key</c> and <c>Tag.N.Value</c>)
        /// If you specify both <c>Tag.N</c> and <c>ResourceId.N</c>, the response includes only the EBS resources that meet both conditions.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Queries the tag information bound to one or more Elastic Block Storage (EBS) resources, or queries the resource IDs and tag information in a specified non-default resource group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Specify at least one of the following parameters in the request to identify the resources to query:</para>
        /// <list type="bullet">
        /// <item><description><c>ResourceId.N</c></description></item>
        /// <item><description><c>Tag.N</c> (<c>Tag.N.Key</c> and <c>Tag.N.Value</c>)
        /// If you specify both <c>Tag.N</c> and <c>ResourceId.N</c>, the response includes only the EBS resources that meet both conditions.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["NextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Queries the tag information bound to one or more Elastic Block Storage (EBS) resources, or queries the resource IDs and tag information in a specified non-default resource group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Specify at least one of the following parameters in the request to identify the resources to query:</para>
        /// <list type="bullet">
        /// <item><description><c>ResourceId.N</c></description></item>
        /// <item><description><c>Tag.N</c> (<c>Tag.N.Key</c> and <c>Tag.N.Value</c>)
        /// If you specify both <c>Tag.N</c> and <c>ResourceId.N</c>, the response includes only the EBS resources that meet both conditions.</description></item>
        /// </list>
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
        /// <para>Queries the tag information bound to one or more Elastic Block Storage (EBS) resources, or queries the resource IDs and tag information in a specified non-default resource group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Specify at least one of the following parameters in the request to identify the resources to query:</para>
        /// <list type="bullet">
        /// <item><description><c>ResourceId.N</c></description></item>
        /// <item><description><c>Tag.N</c> (<c>Tag.N.Key</c> and <c>Tag.N.Value</c>)
        /// If you specify both <c>Tag.N</c> and <c>ResourceId.N</c>, the response includes only the EBS resources that meet both conditions.</description></item>
        /// </list>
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
        /// <para>Modifies an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyAppResponse
        /// </returns>
        public ModifyAppResponse ModifyAppWithOptions(ModifyAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppTags))
            {
                query["AppTags"] = request.AppTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportSendEnabled))
            {
                query["ReportSendEnabled"] = request.ReportSendEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribePeriod))
            {
                query["SubscribePeriod"] = request.SubscribePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribeStatus))
            {
                query["SubscribeStatus"] = request.SubscribeStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyAppResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyAppResponse
        /// </returns>
        public async Task<ModifyAppResponse> ModifyAppWithOptionsAsync(ModifyAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                query["AppId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppName))
            {
                query["AppName"] = request.AppName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppTags))
            {
                query["AppTags"] = request.AppTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Owner))
            {
                query["Owner"] = request.Owner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportSendEnabled))
            {
                query["ReportSendEnabled"] = request.ReportSendEnabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribePeriod))
            {
                query["SubscribePeriod"] = request.SubscribePeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubscribeStatus))
            {
                query["SubscribeStatus"] = request.SubscribeStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyApp",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyAppResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyAppRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyAppResponse
        /// </returns>
        public ModifyAppResponse ModifyApp(ModifyAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyAppWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyAppRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyAppResponse
        /// </returns>
        public async Task<ModifyAppResponse> ModifyAppAsync(ModifyAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyAppWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of a dedicated elastic block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to modify the information of a dedicated block storage cluster. The information includes the name and description of the cluster.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDedicatedBlockStorageClusterAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDedicatedBlockStorageClusterAttributeResponse
        /// </returns>
        public ModifyDedicatedBlockStorageClusterAttributeResponse ModifyDedicatedBlockStorageClusterAttributeWithOptions(ModifyDedicatedBlockStorageClusterAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscName))
            {
                query["DbscName"] = request.DbscName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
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
                Action = "ModifyDedicatedBlockStorageClusterAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDedicatedBlockStorageClusterAttributeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of a dedicated elastic block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to modify the information of a dedicated block storage cluster. The information includes the name and description of the cluster.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDedicatedBlockStorageClusterAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDedicatedBlockStorageClusterAttributeResponse
        /// </returns>
        public async Task<ModifyDedicatedBlockStorageClusterAttributeResponse> ModifyDedicatedBlockStorageClusterAttributeWithOptionsAsync(ModifyDedicatedBlockStorageClusterAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                query["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscName))
            {
                query["DbscName"] = request.DbscName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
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
                Action = "ModifyDedicatedBlockStorageClusterAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDedicatedBlockStorageClusterAttributeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of a dedicated elastic block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to modify the information of a dedicated block storage cluster. The information includes the name and description of the cluster.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDedicatedBlockStorageClusterAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDedicatedBlockStorageClusterAttributeResponse
        /// </returns>
        public ModifyDedicatedBlockStorageClusterAttributeResponse ModifyDedicatedBlockStorageClusterAttribute(ModifyDedicatedBlockStorageClusterAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyDedicatedBlockStorageClusterAttributeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of a dedicated elastic block storage cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to modify the information of a dedicated block storage cluster. The information includes the name and description of the cluster.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDedicatedBlockStorageClusterAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDedicatedBlockStorageClusterAttributeResponse
        /// </returns>
        public async Task<ModifyDedicatedBlockStorageClusterAttributeResponse> ModifyDedicatedBlockStorageClusterAttributeAsync(ModifyDedicatedBlockStorageClusterAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyDedicatedBlockStorageClusterAttributeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyDiskPoolAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskPoolAttributeResponse
        /// </returns>
        public ModifyDiskPoolAttributeResponse ModifyDiskPoolAttributeWithOptions(ModifyDiskPoolAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                body["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAutoExpand))
            {
                body["EnableAutoExpand"] = request.EnableAutoExpand;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTargetThreshold))
            {
                body["ExpandTargetThreshold"] = request.ExpandTargetThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTriggerFreeThreshold))
            {
                body["ExpandTriggerFreeThreshold"] = request.ExpandTriggerFreeThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskPoolAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskPoolAttributeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyDiskPoolAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskPoolAttributeResponse
        /// </returns>
        public async Task<ModifyDiskPoolAttributeResponse> ModifyDiskPoolAttributeWithOptionsAsync(ModifyDiskPoolAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                body["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolName))
            {
                body["DiskPoolName"] = request.DiskPoolName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableAutoExpand))
            {
                body["EnableAutoExpand"] = request.EnableAutoExpand;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTargetThreshold))
            {
                body["ExpandTargetThreshold"] = request.ExpandTargetThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpandTriggerFreeThreshold))
            {
                body["ExpandTriggerFreeThreshold"] = request.ExpandTriggerFreeThreshold;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskPoolAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskPoolAttributeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyDiskPoolAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskPoolAttributeResponse
        /// </returns>
        public ModifyDiskPoolAttributeResponse ModifyDiskPoolAttribute(ModifyDiskPoolAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyDiskPoolAttributeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of a disk pool.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ModifyDiskPoolAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskPoolAttributeResponse
        /// </returns>
        public async Task<ModifyDiskPoolAttributeResponse> ModifyDiskPoolAttributeAsync(ModifyDiskPoolAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyDiskPoolAttributeWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the name, description, or recovery point objective (RPO) of a replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>The replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaGroupResponse
        /// </returns>
        public ModifyDiskReplicaGroupResponse ModifyDiskReplicaGroupWithOptions(ModifyDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                query["GroupName"] = request.GroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the name, description, or recovery point objective (RPO) of a replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>The replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaGroupResponse
        /// </returns>
        public async Task<ModifyDiskReplicaGroupResponse> ModifyDiskReplicaGroupWithOptionsAsync(ModifyDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                query["GroupName"] = request.GroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the name, description, or recovery point objective (RPO) of a replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>The replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaGroupResponse
        /// </returns>
        public ModifyDiskReplicaGroupResponse ModifyDiskReplicaGroup(ModifyDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the name, description, or recovery point objective (RPO) of a replication group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the replication group feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>The replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaGroupResponse
        /// </returns>
        public async Task<ModifyDiskReplicaGroupResponse> ModifyDiskReplicaGroupAsync(ModifyDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an async replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication</a>.</description></item>
        /// <item><description>You can modify the name or description of a replication pair only when the pair is in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaPairResponse
        /// </returns>
        public ModifyDiskReplicaPairResponse ModifyDiskReplicaPairWithOptions(ModifyDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairName))
            {
                query["PairName"] = request.PairName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an async replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication</a>.</description></item>
        /// <item><description>You can modify the name or description of a replication pair only when the pair is in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaPairResponse
        /// </returns>
        public async Task<ModifyDiskReplicaPairResponse> ModifyDiskReplicaPairWithOptionsAsync(ModifyDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bandwidth))
            {
                query["Bandwidth"] = request.Bandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableRtc))
            {
                query["EnableRtc"] = request.EnableRtc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairName))
            {
                query["PairName"] = request.PairName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RPO))
            {
                query["RPO"] = request.RPO;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ModifyDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ModifyDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an async replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication</a>.</description></item>
        /// <item><description>You can modify the name or description of a replication pair only when the pair is in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaPairResponse
        /// </returns>
        public ModifyDiskReplicaPairResponse ModifyDiskReplicaPair(ModifyDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ModifyDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an async replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Description</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions that support the asynchronous replication feature, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication</a>.</description></item>
        /// <item><description>You can modify the name or description of a replication pair only when the pair is in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ModifyDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// ModifyDiskReplicaPairResponse
        /// </returns>
        public async Task<ModifyDiskReplicaPairResponse> ModifyDiskReplicaPairAsync(ModifyDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ModifyDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query the throughput status of a dedicated block storage cluster disk which has been set through the SetDedicatedBlockStorageClusterDiskThroughput API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse
        /// </returns>
        public QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse QueryDedicatedBlockStorageClusterDiskThroughputStatusWithOptions(QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QosRequestId))
            {
                body["QosRequestId"] = request.QosRequestId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDedicatedBlockStorageClusterDiskThroughputStatus",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query the throughput status of a dedicated block storage cluster disk which has been set through the SetDedicatedBlockStorageClusterDiskThroughput API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse
        /// </returns>
        public async Task<QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse> QueryDedicatedBlockStorageClusterDiskThroughputStatusWithOptionsAsync(QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QosRequestId))
            {
                body["QosRequestId"] = request.QosRequestId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDedicatedBlockStorageClusterDiskThroughputStatus",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query the throughput status of a dedicated block storage cluster disk which has been set through the SetDedicatedBlockStorageClusterDiskThroughput API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse
        /// </returns>
        public QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse QueryDedicatedBlockStorageClusterDiskThroughputStatus(QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDedicatedBlockStorageClusterDiskThroughputStatusWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query the throughput status of a dedicated block storage cluster disk which has been set through the SetDedicatedBlockStorageClusterDiskThroughput API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse
        /// </returns>
        public async Task<QueryDedicatedBlockStorageClusterDiskThroughputStatusResponse> QueryDedicatedBlockStorageClusterDiskThroughputStatusAsync(QueryDedicatedBlockStorageClusterDiskThroughputStatusRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDedicatedBlockStorageClusterDiskThroughputStatusWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the capacity trend data of a dedicated block storage cluster within a specified time range, including the available capacity and total capacity.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Period is the interval between returned data points. If Period is set to 60 (minute interval), a maximum of 1,440 data points are returned. If Period is set to 3600 (hour interval), a maximum of 744 data points are returned. If Period is set to 86400 (day interval), a maximum of 366 data points are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterInventoryDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterInventoryDataResponse
        /// </returns>
        public QueryDedicatedBlockStorageClusterInventoryDataResponse QueryDedicatedBlockStorageClusterInventoryDataWithOptions(QueryDedicatedBlockStorageClusterInventoryDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                body["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                body["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                body["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                body["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDedicatedBlockStorageClusterInventoryData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDedicatedBlockStorageClusterInventoryDataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the capacity trend data of a dedicated block storage cluster within a specified time range, including the available capacity and total capacity.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Period is the interval between returned data points. If Period is set to 60 (minute interval), a maximum of 1,440 data points are returned. If Period is set to 3600 (hour interval), a maximum of 744 data points are returned. If Period is set to 86400 (day interval), a maximum of 366 data points are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterInventoryDataRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterInventoryDataResponse
        /// </returns>
        public async Task<QueryDedicatedBlockStorageClusterInventoryDataResponse> QueryDedicatedBlockStorageClusterInventoryDataWithOptionsAsync(QueryDedicatedBlockStorageClusterInventoryDataRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbscId))
            {
                body["DbscId"] = request.DbscId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                body["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                body["Period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                body["StartTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDedicatedBlockStorageClusterInventoryData",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDedicatedBlockStorageClusterInventoryDataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the capacity trend data of a dedicated block storage cluster within a specified time range, including the available capacity and total capacity.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Period is the interval between returned data points. If Period is set to 60 (minute interval), a maximum of 1,440 data points are returned. If Period is set to 3600 (hour interval), a maximum of 744 data points are returned. If Period is set to 86400 (day interval), a maximum of 366 data points are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterInventoryDataRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterInventoryDataResponse
        /// </returns>
        public QueryDedicatedBlockStorageClusterInventoryDataResponse QueryDedicatedBlockStorageClusterInventoryData(QueryDedicatedBlockStorageClusterInventoryDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDedicatedBlockStorageClusterInventoryDataWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the capacity trend data of a dedicated block storage cluster within a specified time range, including the available capacity and total capacity.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Period is the interval between returned data points. If Period is set to 60 (minute interval), a maximum of 1,440 data points are returned. If Period is set to 3600 (hour interval), a maximum of 744 data points are returned. If Period is set to 86400 (day interval), a maximum of 366 data points are returned.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDedicatedBlockStorageClusterInventoryDataRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDedicatedBlockStorageClusterInventoryDataResponse
        /// </returns>
        public async Task<QueryDedicatedBlockStorageClusterInventoryDataResponse> QueryDedicatedBlockStorageClusterInventoryDataAsync(QueryDedicatedBlockStorageClusterInventoryDataRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDedicatedBlockStorageClusterInventoryDataWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a replication pair from a replication pair-consistent group. After a replication pair is removed from a replication pair-consistent group, the pair is disassociated from the group but is not deleted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group from which you want to remove a replication pair must be in the <b>Created</b> (<c>created</c>), <b>Stopped</b> (<c>stopped</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveDiskReplicaPairResponse
        /// </returns>
        public RemoveDiskReplicaPairResponse RemoveDiskReplicaPairWithOptions(RemoveDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a replication pair from a replication pair-consistent group. After a replication pair is removed from a replication pair-consistent group, the pair is disassociated from the group but is not deleted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group from which you want to remove a replication pair must be in the <b>Created</b> (<c>created</c>), <b>Stopped</b> (<c>stopped</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveDiskReplicaPairResponse
        /// </returns>
        public async Task<RemoveDiskReplicaPairResponse> RemoveDiskReplicaPairWithOptionsAsync(RemoveDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a replication pair from a replication pair-consistent group. After a replication pair is removed from a replication pair-consistent group, the pair is disassociated from the group but is not deleted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group from which you want to remove a replication pair must be in the <b>Created</b> (<c>created</c>), <b>Stopped</b> (<c>stopped</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveDiskReplicaPairResponse
        /// </returns>
        public RemoveDiskReplicaPairResponse RemoveDiskReplicaPair(RemoveDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RemoveDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a replication pair from a replication pair-consistent group. After a replication pair is removed from a replication pair-consistent group, the pair is disassociated from the group but is not deleted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group from which you want to remove a replication pair must be in the <b>Created</b> (<c>created</c>), <b>Stopped</b> (<c>stopped</c>), or <b>Invalid</b> (<c>invalid</c>) state.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveDiskReplicaPairResponse
        /// </returns>
        public async Task<RemoveDiskReplicaPairResponse> RemoveDiskReplicaPairAsync(RemoveDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RemoveDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables reverse replication for replication pairs in a consistent replication group. After you enable reverse replication, you can replicate data from cloud disks at the original disaster recovery site to cloud disks at the original production site. During reverse replication, the original site information in the consistent replication group remains unchanged, but the primary and secondary roles are reversed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistent replication group feature, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>The consistent replication group must be in the <b>Fault switch completed</b> (<c>failovered</c>) state. You can invoke the <c>FailoverDiskReplicaGroup</c> operation to enable the fault switch feature.</description></item>
        /// <item><description>If the consistent replication group is not in the <c>failovered</c> state, you must complete the following prerequisite operations in order before you invoke this operation:<ol>
        /// <item><description>Invoke the ECS CreateDisk operation to create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD standard SSDs, and the secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke the CreateDiskReplicaPair operation to create an asynchronous replication relationship for the two cloud disks.</description></item>
        /// <item><description>Invoke the AddDiskReplicaPair operation to add the replication pair to the consistent replication group. Both the replication pair and the consistent replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke the StartDiskReplicaGroup operation to start asynchronous replication and wait for the initial data synchronization to complete.</description></item>
        /// <item><description>Invoke the FailoverDiskReplicaGroup operation to execute a fault switch and transition the consistent replication group to the <b>Fault switch completed</b> (<c>failovered</c>) state.
        /// You can check the Status field returned by <a href="https://help.aliyun.com/document_detail/426614.html">DescribeDiskReplicaGroups</a> to confirm whether the current state has reached <c>failovered</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description>Before reverse replication, the primary cloud disk at the production site must be uninstalled from its associated ECS instance, meaning it must be in the unmounted state. You can invoke the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to uninstall the cloud disk.</description></item>
        /// <item><description>After you enable the reverse replication feature, you must invoke the <c>StartDiskReplicaGroup</c> operation again to start asynchronous replication before data can be replicated from cloud disks at the original disaster recovery site to cloud disks at the original production site.</description></item>
        /// <item><description>By changing the Settings of the ReverseReplicate parameter to false, you can cancel the <b>Fault switch completed</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaGroupResponse
        /// </returns>
        public ReprotectDiskReplicaGroupResponse ReprotectDiskReplicaGroupWithOptions(ReprotectDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReverseReplicate))
            {
                query["ReverseReplicate"] = request.ReverseReplicate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReprotectDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReprotectDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables reverse replication for replication pairs in a consistent replication group. After you enable reverse replication, you can replicate data from cloud disks at the original disaster recovery site to cloud disks at the original production site. During reverse replication, the original site information in the consistent replication group remains unchanged, but the primary and secondary roles are reversed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistent replication group feature, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>The consistent replication group must be in the <b>Fault switch completed</b> (<c>failovered</c>) state. You can invoke the <c>FailoverDiskReplicaGroup</c> operation to enable the fault switch feature.</description></item>
        /// <item><description>If the consistent replication group is not in the <c>failovered</c> state, you must complete the following prerequisite operations in order before you invoke this operation:<ol>
        /// <item><description>Invoke the ECS CreateDisk operation to create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD standard SSDs, and the secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke the CreateDiskReplicaPair operation to create an asynchronous replication relationship for the two cloud disks.</description></item>
        /// <item><description>Invoke the AddDiskReplicaPair operation to add the replication pair to the consistent replication group. Both the replication pair and the consistent replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke the StartDiskReplicaGroup operation to start asynchronous replication and wait for the initial data synchronization to complete.</description></item>
        /// <item><description>Invoke the FailoverDiskReplicaGroup operation to execute a fault switch and transition the consistent replication group to the <b>Fault switch completed</b> (<c>failovered</c>) state.
        /// You can check the Status field returned by <a href="https://help.aliyun.com/document_detail/426614.html">DescribeDiskReplicaGroups</a> to confirm whether the current state has reached <c>failovered</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description>Before reverse replication, the primary cloud disk at the production site must be uninstalled from its associated ECS instance, meaning it must be in the unmounted state. You can invoke the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to uninstall the cloud disk.</description></item>
        /// <item><description>After you enable the reverse replication feature, you must invoke the <c>StartDiskReplicaGroup</c> operation again to start asynchronous replication before data can be replicated from cloud disks at the original disaster recovery site to cloud disks at the original production site.</description></item>
        /// <item><description>By changing the Settings of the ReverseReplicate parameter to false, you can cancel the <b>Fault switch completed</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaGroupResponse
        /// </returns>
        public async Task<ReprotectDiskReplicaGroupResponse> ReprotectDiskReplicaGroupWithOptionsAsync(ReprotectDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReverseReplicate))
            {
                query["ReverseReplicate"] = request.ReverseReplicate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReprotectDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReprotectDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables reverse replication for replication pairs in a consistent replication group. After you enable reverse replication, you can replicate data from cloud disks at the original disaster recovery site to cloud disks at the original production site. During reverse replication, the original site information in the consistent replication group remains unchanged, but the primary and secondary roles are reversed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistent replication group feature, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>The consistent replication group must be in the <b>Fault switch completed</b> (<c>failovered</c>) state. You can invoke the <c>FailoverDiskReplicaGroup</c> operation to enable the fault switch feature.</description></item>
        /// <item><description>If the consistent replication group is not in the <c>failovered</c> state, you must complete the following prerequisite operations in order before you invoke this operation:<ol>
        /// <item><description>Invoke the ECS CreateDisk operation to create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD standard SSDs, and the secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke the CreateDiskReplicaPair operation to create an asynchronous replication relationship for the two cloud disks.</description></item>
        /// <item><description>Invoke the AddDiskReplicaPair operation to add the replication pair to the consistent replication group. Both the replication pair and the consistent replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke the StartDiskReplicaGroup operation to start asynchronous replication and wait for the initial data synchronization to complete.</description></item>
        /// <item><description>Invoke the FailoverDiskReplicaGroup operation to execute a fault switch and transition the consistent replication group to the <b>Fault switch completed</b> (<c>failovered</c>) state.
        /// You can check the Status field returned by <a href="https://help.aliyun.com/document_detail/426614.html">DescribeDiskReplicaGroups</a> to confirm whether the current state has reached <c>failovered</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description>Before reverse replication, the primary cloud disk at the production site must be uninstalled from its associated ECS instance, meaning it must be in the unmounted state. You can invoke the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to uninstall the cloud disk.</description></item>
        /// <item><description>After you enable the reverse replication feature, you must invoke the <c>StartDiskReplicaGroup</c> operation again to start asynchronous replication before data can be replicated from cloud disks at the original disaster recovery site to cloud disks at the original production site.</description></item>
        /// <item><description>By changing the Settings of the ReverseReplicate parameter to false, you can cancel the <b>Fault switch completed</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaGroupResponse
        /// </returns>
        public ReprotectDiskReplicaGroupResponse ReprotectDiskReplicaGroup(ReprotectDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReprotectDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables reverse replication for replication pairs in a consistent replication group. After you enable reverse replication, you can replicate data from cloud disks at the original disaster recovery site to cloud disks at the original production site. During reverse replication, the original site information in the consistent replication group remains unchanged, but the primary and secondary roles are reversed.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions supported by the consistent replication group feature, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of cloud disk asynchronous replication</a>.</description></item>
        /// <item><description>The consistent replication group must be in the <b>Fault switch completed</b> (<c>failovered</c>) state. You can invoke the <c>FailoverDiskReplicaGroup</c> operation to enable the fault switch feature.</description></item>
        /// <item><description>If the consistent replication group is not in the <c>failovered</c> state, you must complete the following prerequisite operations in order before you invoke this operation:<ol>
        /// <item><description>Invoke the ECS CreateDisk operation to create a primary cloud disk and a secondary cloud disk. Asynchronous replication currently supports only ESSD standard SSDs, and the secondary cloud disk must reside in a different region from the primary cloud disk.</description></item>
        /// <item><description>Invoke the CreateDiskReplicaPair operation to create an asynchronous replication relationship for the two cloud disks.</description></item>
        /// <item><description>Invoke the AddDiskReplicaPair operation to add the replication pair to the consistent replication group. Both the replication pair and the consistent replication group must be in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state, and the data replication direction must be the same.</description></item>
        /// <item><description>Invoke the StartDiskReplicaGroup operation to start asynchronous replication and wait for the initial data synchronization to complete.</description></item>
        /// <item><description>Invoke the FailoverDiskReplicaGroup operation to execute a fault switch and transition the consistent replication group to the <b>Fault switch completed</b> (<c>failovered</c>) state.
        /// You can check the Status field returned by <a href="https://help.aliyun.com/document_detail/426614.html">DescribeDiskReplicaGroups</a> to confirm whether the current state has reached <c>failovered</c>.</description></item>
        /// </ol>
        /// </description></item>
        /// <item><description>Before reverse replication, the primary cloud disk at the production site must be uninstalled from its associated ECS instance, meaning it must be in the unmounted state. You can invoke the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to uninstall the cloud disk.</description></item>
        /// <item><description>After you enable the reverse replication feature, you must invoke the <c>StartDiskReplicaGroup</c> operation again to start asynchronous replication before data can be replicated from cloud disks at the original disaster recovery site to cloud disks at the original production site.</description></item>
        /// <item><description>By changing the Settings of the ReverseReplicate parameter to false, you can cancel the <b>Fault switch completed</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaGroupResponse
        /// </returns>
        public async Task<ReprotectDiskReplicaGroupResponse> ReprotectDiskReplicaGroupAsync(ReprotectDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReprotectDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the reverse replication feature for a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable reverse replication must be in the <b>Failovered</b> (<c>failovered</c>) state. You can call the <a href="https://help.aliyun.com/document_detail/354358.html">FailoverDiskReplicaPair</a> operation to enable failover.</description></item>
        /// <item><description>The primary disk must be detached from its associated Elastic Compute Service (ECS) instance and is in the Unattached state. You can call the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to detach the disk.</description></item>
        /// <item><description>After you enable reverse replication, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation again to activate the replication pair before data can be replicated from the original secondary disk to the original primary disk.</description></item>
        /// <item><description>You can set the ReverseReplicate parameter to false to cancel the <b>Failovered</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaPairResponse
        /// </returns>
        public ReprotectDiskReplicaPairResponse ReprotectDiskReplicaPairWithOptions(ReprotectDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReverseReplicate))
            {
                query["ReverseReplicate"] = request.ReverseReplicate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReprotectDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReprotectDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the reverse replication feature for a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable reverse replication must be in the <b>Failovered</b> (<c>failovered</c>) state. You can call the <a href="https://help.aliyun.com/document_detail/354358.html">FailoverDiskReplicaPair</a> operation to enable failover.</description></item>
        /// <item><description>The primary disk must be detached from its associated Elastic Compute Service (ECS) instance and is in the Unattached state. You can call the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to detach the disk.</description></item>
        /// <item><description>After you enable reverse replication, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation again to activate the replication pair before data can be replicated from the original secondary disk to the original primary disk.</description></item>
        /// <item><description>You can set the ReverseReplicate parameter to false to cancel the <b>Failovered</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaPairResponse
        /// </returns>
        public async Task<ReprotectDiskReplicaPairResponse> ReprotectDiskReplicaPairWithOptionsAsync(ReprotectDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReverseReplicate))
            {
                query["ReverseReplicate"] = request.ReverseReplicate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReprotectDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReprotectDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the reverse replication feature for a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable reverse replication must be in the <b>Failovered</b> (<c>failovered</c>) state. You can call the <a href="https://help.aliyun.com/document_detail/354358.html">FailoverDiskReplicaPair</a> operation to enable failover.</description></item>
        /// <item><description>The primary disk must be detached from its associated Elastic Compute Service (ECS) instance and is in the Unattached state. You can call the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to detach the disk.</description></item>
        /// <item><description>After you enable reverse replication, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation again to activate the replication pair before data can be replicated from the original secondary disk to the original primary disk.</description></item>
        /// <item><description>You can set the ReverseReplicate parameter to false to cancel the <b>Failovered</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaPairResponse
        /// </returns>
        public ReprotectDiskReplicaPairResponse ReprotectDiskReplicaPair(ReprotectDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReprotectDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables the reverse replication feature for a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair for which you want to enable reverse replication must be in the <b>Failovered</b> (<c>failovered</c>) state. You can call the <a href="https://help.aliyun.com/document_detail/354358.html">FailoverDiskReplicaPair</a> operation to enable failover.</description></item>
        /// <item><description>The primary disk must be detached from its associated Elastic Compute Service (ECS) instance and is in the Unattached state. You can call the <a href="https://help.aliyun.com/document_detail/25516.html">DetachDisk</a> operation to detach the disk.</description></item>
        /// <item><description>After you enable reverse replication, you must call the <a href="https://help.aliyun.com/document_detail/354205.html">StartDiskReplicaPair</a> operation again to activate the replication pair before data can be replicated from the original secondary disk to the original primary disk.</description></item>
        /// <item><description>You can set the ReverseReplicate parameter to false to cancel the <b>Failovered</b> (<c>failovered</c>) state and restore the original replication direction.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ReprotectDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// ReprotectDiskReplicaPairResponse
        /// </returns>
        public async Task<ReprotectDiskReplicaPairResponse> ReprotectDiskReplicaPairAsync(ReprotectDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReprotectDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>In the elastic type dedicated block storage cluster, you can easily achieve the specified throughput (Bps) for the target disk. You only need to set the cloud disk ID and the target throughput, simplifying the process of configuring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>接口限制：</para>
        /// <list type="bullet">
        /// <item><description>吞吐下限：取值范围：60
        /// ~ 单盘最大吞吐量；更多信息，请参见<a href="https://help.aliyun.com/document_detail/25382.html">云盘性能</a>。</description></item>
        /// <item><description>吞吐上限：受限于<a href="https://help.aliyun.com/document_detail/368372.html">AutoPL云盘</a>规格限制。</description></item>
        /// <item><description>云盘限制：规格AutoPL，是running状态的弹性型专属存储集群下的云盘，云盘状态需要是 In_use（使用中）或者Available（待挂载）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetDedicatedBlockStorageClusterDiskThroughputRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetDedicatedBlockStorageClusterDiskThroughputResponse
        /// </returns>
        public SetDedicatedBlockStorageClusterDiskThroughputResponse SetDedicatedBlockStorageClusterDiskThroughputWithOptions(SetDedicatedBlockStorageClusterDiskThroughputRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bps))
            {
                body["Bps"] = request.Bps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                body["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetDedicatedBlockStorageClusterDiskThroughput",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetDedicatedBlockStorageClusterDiskThroughputResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>In the elastic type dedicated block storage cluster, you can easily achieve the specified throughput (Bps) for the target disk. You only need to set the cloud disk ID and the target throughput, simplifying the process of configuring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>接口限制：</para>
        /// <list type="bullet">
        /// <item><description>吞吐下限：取值范围：60
        /// ~ 单盘最大吞吐量；更多信息，请参见<a href="https://help.aliyun.com/document_detail/25382.html">云盘性能</a>。</description></item>
        /// <item><description>吞吐上限：受限于<a href="https://help.aliyun.com/document_detail/368372.html">AutoPL云盘</a>规格限制。</description></item>
        /// <item><description>云盘限制：规格AutoPL，是running状态的弹性型专属存储集群下的云盘，云盘状态需要是 In_use（使用中）或者Available（待挂载）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetDedicatedBlockStorageClusterDiskThroughputRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetDedicatedBlockStorageClusterDiskThroughputResponse
        /// </returns>
        public async Task<SetDedicatedBlockStorageClusterDiskThroughputResponse> SetDedicatedBlockStorageClusterDiskThroughputWithOptionsAsync(SetDedicatedBlockStorageClusterDiskThroughputRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Bps))
            {
                body["Bps"] = request.Bps;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskId))
            {
                body["DiskId"] = request.DiskId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                body["RegionId"] = request.RegionId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetDedicatedBlockStorageClusterDiskThroughput",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetDedicatedBlockStorageClusterDiskThroughputResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>In the elastic type dedicated block storage cluster, you can easily achieve the specified throughput (Bps) for the target disk. You only need to set the cloud disk ID and the target throughput, simplifying the process of configuring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>接口限制：</para>
        /// <list type="bullet">
        /// <item><description>吞吐下限：取值范围：60
        /// ~ 单盘最大吞吐量；更多信息，请参见<a href="https://help.aliyun.com/document_detail/25382.html">云盘性能</a>。</description></item>
        /// <item><description>吞吐上限：受限于<a href="https://help.aliyun.com/document_detail/368372.html">AutoPL云盘</a>规格限制。</description></item>
        /// <item><description>云盘限制：规格AutoPL，是running状态的弹性型专属存储集群下的云盘，云盘状态需要是 In_use（使用中）或者Available（待挂载）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetDedicatedBlockStorageClusterDiskThroughputRequest
        /// </param>
        /// 
        /// <returns>
        /// SetDedicatedBlockStorageClusterDiskThroughputResponse
        /// </returns>
        public SetDedicatedBlockStorageClusterDiskThroughputResponse SetDedicatedBlockStorageClusterDiskThroughput(SetDedicatedBlockStorageClusterDiskThroughputRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return SetDedicatedBlockStorageClusterDiskThroughputWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>In the elastic type dedicated block storage cluster, you can easily achieve the specified throughput (Bps) for the target disk. You only need to set the cloud disk ID and the target throughput, simplifying the process of configuring.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>接口限制：</para>
        /// <list type="bullet">
        /// <item><description>吞吐下限：取值范围：60
        /// ~ 单盘最大吞吐量；更多信息，请参见<a href="https://help.aliyun.com/document_detail/25382.html">云盘性能</a>。</description></item>
        /// <item><description>吞吐上限：受限于<a href="https://help.aliyun.com/document_detail/368372.html">AutoPL云盘</a>规格限制。</description></item>
        /// <item><description>云盘限制：规格AutoPL，是running状态的弹性型专属存储集群下的云盘，云盘状态需要是 In_use（使用中）或者Available（待挂载）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// SetDedicatedBlockStorageClusterDiskThroughputRequest
        /// </param>
        /// 
        /// <returns>
        /// SetDedicatedBlockStorageClusterDiskThroughputResponse
        /// </returns>
        public async Task<SetDedicatedBlockStorageClusterDiskThroughputResponse> SetDedicatedBlockStorageClusterDiskThroughputAsync(SetDedicatedBlockStorageClusterDiskThroughputRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await SetDedicatedBlockStorageClusterDiskThroughputWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts the asynchronous replication feature for replication pairs in a replication pair-consistent group. During the initial synchronization, the system performs a full synchronization and then performs incremental synchronization at intervals that guarantee the recovery point objective (RPO).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions where the replication pair-consistent group feature is supported, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>When you use automatic synchronization (that is, the <c>OneShot</c> setting is <c>false</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Synchronizing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When you use single synchronization (that is, the <c>OneShot</c> setting is <c>true</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Manual synchronizing</b> (<c>manual_syncing</c>), or <b>Stopped</b> (<c>stopped</c>) state. The interval between two single synchronization operations must be greater than half of the RPO.</description></item>
        /// <item><description>After a replication pair-consistent group is started, the system automatically performs the first asynchronous replication operation. During this operation, the replication pair-consistent group is in the <b>Initial synchronizing</b> (<c>initial_syncing</c>) state, and the system performs data replication to copy all data from the primary cloud disk to the secondary cloud disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaGroupResponse
        /// </returns>
        public StartDiskReplicaGroupResponse StartDiskReplicaGroupWithOptions(StartDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OneShot))
            {
                query["OneShot"] = request.OneShot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts the asynchronous replication feature for replication pairs in a replication pair-consistent group. During the initial synchronization, the system performs a full synchronization and then performs incremental synchronization at intervals that guarantee the recovery point objective (RPO).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions where the replication pair-consistent group feature is supported, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>When you use automatic synchronization (that is, the <c>OneShot</c> setting is <c>false</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Synchronizing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When you use single synchronization (that is, the <c>OneShot</c> setting is <c>true</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Manual synchronizing</b> (<c>manual_syncing</c>), or <b>Stopped</b> (<c>stopped</c>) state. The interval between two single synchronization operations must be greater than half of the RPO.</description></item>
        /// <item><description>After a replication pair-consistent group is started, the system automatically performs the first asynchronous replication operation. During this operation, the replication pair-consistent group is in the <b>Initial synchronizing</b> (<c>initial_syncing</c>) state, and the system performs data replication to copy all data from the primary cloud disk to the secondary cloud disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaGroupResponse
        /// </returns>
        public async Task<StartDiskReplicaGroupResponse> StartDiskReplicaGroupWithOptionsAsync(StartDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OneShot))
            {
                query["OneShot"] = request.OneShot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts the asynchronous replication feature for replication pairs in a replication pair-consistent group. During the initial synchronization, the system performs a full synchronization and then performs incremental synchronization at intervals that guarantee the recovery point objective (RPO).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions where the replication pair-consistent group feature is supported, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>When you use automatic synchronization (that is, the <c>OneShot</c> setting is <c>false</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Synchronizing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When you use single synchronization (that is, the <c>OneShot</c> setting is <c>true</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Manual synchronizing</b> (<c>manual_syncing</c>), or <b>Stopped</b> (<c>stopped</c>) state. The interval between two single synchronization operations must be greater than half of the RPO.</description></item>
        /// <item><description>After a replication pair-consistent group is started, the system automatically performs the first asynchronous replication operation. During this operation, the replication pair-consistent group is in the <b>Initial synchronizing</b> (<c>initial_syncing</c>) state, and the system performs data replication to copy all data from the primary cloud disk to the secondary cloud disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaGroupResponse
        /// </returns>
        public StartDiskReplicaGroupResponse StartDiskReplicaGroup(StartDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StartDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts the asynchronous replication feature for replication pairs in a replication pair-consistent group. During the initial synchronization, the system performs a full synchronization and then performs incremental synchronization at intervals that guarantee the recovery point objective (RPO).</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>For the regions where the replication pair-consistent group feature is supported, refer to <a href="https://help.aliyun.com/document_detail/314563.html">Overview of asynchronous replication for cloud disks</a>.</description></item>
        /// <item><description>When you use automatic synchronization (that is, the <c>OneShot</c> setting is <c>false</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Synchronizing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When you use single synchronization (that is, the <c>OneShot</c> setting is <c>true</c>), the replication pair-consistent group must be in the <b>Created</b> (<c>created</c>), <b>Manual synchronizing</b> (<c>manual_syncing</c>), or <b>Stopped</b> (<c>stopped</c>) state. The interval between two single synchronization operations must be greater than half of the RPO.</description></item>
        /// <item><description>After a replication pair-consistent group is started, the system automatically performs the first asynchronous replication operation. During this operation, the replication pair-consistent group is in the <b>Initial synchronizing</b> (<c>initial_syncing</c>) state, and the system performs data replication to copy all data from the primary cloud disk to the secondary cloud disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaGroupResponse
        /// </returns>
        public async Task<StartDiskReplicaGroupResponse> StartDiskReplicaGroupAsync(StartDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StartDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the async replication feature for a specific replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state can be activated.</description></item>
        /// <item><description>After a replication pair is activated, it enters the <b>Initial Syncing</b> (<c>initial_syncing</c>) state and the system performs the first asynchronous replication to replicate all data from the primary disk to the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaPairResponse
        /// </returns>
        public StartDiskReplicaPairResponse StartDiskReplicaPairWithOptions(StartDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OneShot))
            {
                query["OneShot"] = request.OneShot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the async replication feature for a specific replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state can be activated.</description></item>
        /// <item><description>After a replication pair is activated, it enters the <b>Initial Syncing</b> (<c>initial_syncing</c>) state and the system performs the first asynchronous replication to replicate all data from the primary disk to the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaPairResponse
        /// </returns>
        public async Task<StartDiskReplicaPairResponse> StartDiskReplicaPairWithOptionsAsync(StartDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OneShot))
            {
                query["OneShot"] = request.OneShot;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the async replication feature for a specific replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state can be activated.</description></item>
        /// <item><description>After a replication pair is activated, it enters the <b>Initial Syncing</b> (<c>initial_syncing</c>) state and the system performs the first asynchronous replication to replicate all data from the primary disk to the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaPairResponse
        /// </returns>
        public StartDiskReplicaPairResponse StartDiskReplicaPair(StartDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StartDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Activates the async replication feature for a specific replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Created</b> (<c>created</c>) or <b>Stopped</b> (<c>stopped</c>) state can be activated.</description></item>
        /// <item><description>After a replication pair is activated, it enters the <b>Initial Syncing</b> (<c>initial_syncing</c>) state and the system performs the first asynchronous replication to replicate all data from the primary disk to the secondary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StartDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// StartDiskReplicaPairResponse
        /// </returns>
        public async Task<StartDiskReplicaPairResponse> StartDiskReplicaPairAsync(StartDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StartDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill to ensure the continued replication and clone the data from the last recovery point of the secondary disk to a new disk. This helps you test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on the secondary disk, a pay-as-you-go drill disk that has the same capacity and category as the secondary disk is created in the zone where the secondary disk resides. The drill disk contains last-recovery-point data that can be used to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartPairDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartPairDrillResponse
        /// </returns>
        public StartPairDrillResponse StartPairDrillWithOptions(StartPairDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "StartPairDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartPairDrillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill to ensure the continued replication and clone the data from the last recovery point of the secondary disk to a new disk. This helps you test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on the secondary disk, a pay-as-you-go drill disk that has the same capacity and category as the secondary disk is created in the zone where the secondary disk resides. The drill disk contains last-recovery-point data that can be used to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartPairDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartPairDrillResponse
        /// </returns>
        public async Task<StartPairDrillResponse> StartPairDrillWithOptionsAsync(StartPairDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PairId))
            {
                query["PairId"] = request.PairId;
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
                Action = "StartPairDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartPairDrillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill to ensure the continued replication and clone the data from the last recovery point of the secondary disk to a new disk. This helps you test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on the secondary disk, a pay-as-you-go drill disk that has the same capacity and category as the secondary disk is created in the zone where the secondary disk resides. The drill disk contains last-recovery-point data that can be used to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartPairDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// StartPairDrillResponse
        /// </returns>
        public StartPairDrillResponse StartPairDrill(StartPairDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StartPairDrillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill to ensure the continued replication and clone the data from the last recovery point of the secondary disk to a new disk. This helps you test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on the secondary disk, a pay-as-you-go drill disk that has the same capacity and category as the secondary disk is created in the zone where the secondary disk resides. The drill disk contains last-recovery-point data that can be used to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartPairDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// StartPairDrillResponse
        /// </returns>
        public async Task<StartPairDrillResponse> StartPairDrillAsync(StartPairDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StartPairDrillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill in a replication pair-consistent group to ensure the continued replication and restores data from the latest recovery point of secondary disks to new disks. This helps test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on secondary disks, a pay-as-you-go drill disk is created in the zone where the secondary disk of each replication pair resides. The latest-recovery-point data is restored to the drill disks to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartReplicaGroupDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartReplicaGroupDrillResponse
        /// </returns>
        public StartReplicaGroupDrillResponse StartReplicaGroupDrillWithOptions(StartReplicaGroupDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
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
                Action = "StartReplicaGroupDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartReplicaGroupDrillResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill in a replication pair-consistent group to ensure the continued replication and restores data from the latest recovery point of secondary disks to new disks. This helps test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on secondary disks, a pay-as-you-go drill disk is created in the zone where the secondary disk of each replication pair resides. The latest-recovery-point data is restored to the drill disks to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartReplicaGroupDrillRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartReplicaGroupDrillResponse
        /// </returns>
        public async Task<StartReplicaGroupDrillResponse> StartReplicaGroupDrillWithOptionsAsync(StartReplicaGroupDrillRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                query["GroupId"] = request.GroupId;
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
                Action = "StartReplicaGroupDrill",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartReplicaGroupDrillResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill in a replication pair-consistent group to ensure the continued replication and restores data from the latest recovery point of secondary disks to new disks. This helps test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on secondary disks, a pay-as-you-go drill disk is created in the zone where the secondary disk of each replication pair resides. The latest-recovery-point data is restored to the drill disks to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartReplicaGroupDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// StartReplicaGroupDrillResponse
        /// </returns>
        public StartReplicaGroupDrillResponse StartReplicaGroupDrill(StartReplicaGroupDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StartReplicaGroupDrillWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a disaster recovery drill in a replication pair-consistent group to ensure the continued replication and restores data from the latest recovery point of secondary disks to new disks. This helps test the completeness and correctness of applications that are deployed on the disaster recovery site on a regular basis.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>After the disaster recovery drill is complete on secondary disks, a pay-as-you-go drill disk is created in the zone where the secondary disk of each replication pair resides. The latest-recovery-point data is restored to the drill disks to test the completeness and correctness of applications.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// StartReplicaGroupDrillRequest
        /// </param>
        /// 
        /// <returns>
        /// StartReplicaGroupDrillResponse
        /// </returns>
        public async Task<StartReplicaGroupDrillResponse> StartReplicaGroupDrillAsync(StartReplicaGroupDrillRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StartReplicaGroupDrillWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair-consistent group. This operation stops all replication pairs in the replication pair-consistent group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group that you want to stop must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When a replication pair-consistent group is stopped, it enters the <b>Stopped</b> (<c>stopped</c>) state. If a replication pair-consistent group cannot be stopped, the state of the group remains unchanged or changes to <b>Stop Failed</b> (<c>stop_failed</c>). In this case, try again later.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaGroupResponse
        /// </returns>
        public StopDiskReplicaGroupResponse StopDiskReplicaGroupWithOptions(StopDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopDiskReplicaGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair-consistent group. This operation stops all replication pairs in the replication pair-consistent group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group that you want to stop must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When a replication pair-consistent group is stopped, it enters the <b>Stopped</b> (<c>stopped</c>) state. If a replication pair-consistent group cannot be stopped, the state of the group remains unchanged or changes to <b>Stop Failed</b> (<c>stop_failed</c>). In this case, try again later.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaGroupResponse
        /// </returns>
        public async Task<StopDiskReplicaGroupResponse> StopDiskReplicaGroupWithOptionsAsync(StopDiskReplicaGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaGroupId))
            {
                query["ReplicaGroupId"] = request.ReplicaGroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopDiskReplicaGroup",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopDiskReplicaGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair-consistent group. This operation stops all replication pairs in the replication pair-consistent group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group that you want to stop must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When a replication pair-consistent group is stopped, it enters the <b>Stopped</b> (<c>stopped</c>) state. If a replication pair-consistent group cannot be stopped, the state of the group remains unchanged or changes to <b>Stop Failed</b> (<c>stop_failed</c>). In this case, try again later.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaGroupResponse
        /// </returns>
        public StopDiskReplicaGroupResponse StopDiskReplicaGroup(StopDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StopDiskReplicaGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair-consistent group. This operation stops all replication pairs in the replication pair-consistent group.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which the replication pair-consistent group feature is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>The replication pair-consistent group that you want to stop must be in the <b>One-time Syncing</b> (<c>manual_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>Normal</b> (<c>normal</c>), <b>Stopping</b> (<c>stopping</c>), <b>Stop Failed</b> (<c>stop_failed</c>), or <b>Stopped</b> (<c>stopped</c>) state.</description></item>
        /// <item><description>When a replication pair-consistent group is stopped, it enters the <b>Stopped</b> (<c>stopped</c>) state. If a replication pair-consistent group cannot be stopped, the state of the group remains unchanged or changes to <b>Stop Failed</b> (<c>stop_failed</c>). In this case, try again later.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaGroupResponse
        /// </returns>
        public async Task<StopDiskReplicaGroupResponse> StopDiskReplicaGroupAsync(StopDiskReplicaGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StopDiskReplicaGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Initial Syncing</b> (<c>initial_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>One-time Syncing</b> (<c>manual_syncing</c>), or <b>Normal</b> (<c>normal</c>) state can be stopped. When a replication pair is stopped, it enters the Stopped (<c>stopped</c>) state. The secondary disk rolls back to the point in time when the last async replication was complete and drops all the data that is being replicated from the primary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaPairResponse
        /// </returns>
        public StopDiskReplicaPairResponse StopDiskReplicaPairWithOptions(StopDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopDiskReplicaPairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Initial Syncing</b> (<c>initial_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>One-time Syncing</b> (<c>manual_syncing</c>), or <b>Normal</b> (<c>normal</c>) state can be stopped. When a replication pair is stopped, it enters the Stopped (<c>stopped</c>) state. The secondary disk rolls back to the point in time when the last async replication was complete and drops all the data that is being replicated from the primary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaPairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaPairResponse
        /// </returns>
        public async Task<StopDiskReplicaPairResponse> StopDiskReplicaPairWithOptionsAsync(StopDiskReplicaPairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaPairId))
            {
                query["ReplicaPairId"] = request.ReplicaPairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopDiskReplicaPair",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopDiskReplicaPairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Initial Syncing</b> (<c>initial_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>One-time Syncing</b> (<c>manual_syncing</c>), or <b>Normal</b> (<c>normal</c>) state can be stopped. When a replication pair is stopped, it enters the Stopped (<c>stopped</c>) state. The secondary disk rolls back to the point in time when the last async replication was complete and drops all the data that is being replicated from the primary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaPairResponse
        /// </returns>
        public StopDiskReplicaPairResponse StopDiskReplicaPair(StopDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return StopDiskReplicaPairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a replication pair.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2><a href="#"></a>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>For information about the regions in which async replication is available, see <a href="https://help.aliyun.com/document_detail/314563.html">Overview</a>.</description></item>
        /// <item><description>Only replication pairs that are in the <b>Initial Syncing</b> (<c>initial_syncing</c>), <b>Syncing</b> (<c>syncing</c>), <b>One-time Syncing</b> (<c>manual_syncing</c>), or <b>Normal</b> (<c>normal</c>) state can be stopped. When a replication pair is stopped, it enters the Stopped (<c>stopped</c>) state. The secondary disk rolls back to the point in time when the last async replication was complete and drops all the data that is being replicated from the primary disk.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// StopDiskReplicaPairRequest
        /// </param>
        /// 
        /// <returns>
        /// StopDiskReplicaPairResponse
        /// </returns>
        public async Task<StopDiskReplicaPairResponse> StopDiskReplicaPairAsync(StopDiskReplicaPairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await StopDiskReplicaPairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Binds tags to the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Before binding tags, Alibaba Cloud verifies the number of existing tags on the resource. If the limit is exceeded, an error message is returned. For more information, see <a href="https://help.aliyun.com/document_detail/25412.html">Limits</a>.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Binds tags to the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Before binding tags, Alibaba Cloud verifies the number of existing tags on the resource. If the limit is exceeded, an error message is returned. For more information, see <a href="https://help.aliyun.com/document_detail/25412.html">Limits</a>.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Binds tags to the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Before binding tags, Alibaba Cloud verifies the number of existing tags on the resource. If the limit is exceeded, an error message is returned. For more information, see <a href="https://help.aliyun.com/document_detail/25412.html">Limits</a>.</para>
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
        /// <para>Binds tags to the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <para>Before binding tags, Alibaba Cloud verifies the number of existing tags on the resource. If the limit is exceeded, an error message is returned. For more information, see <a href="https://help.aliyun.com/document_detail/25412.html">Limits</a>.</para>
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
        /// <para>Unbind disks from a enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnbindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnbindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public UnbindEnterpriseSnapshotPolicyResponse UnbindEnterpriseSnapshotPolicyWithOptions(UnbindEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskTargets))
            {
                query["DiskTargets"] = request.DiskTargets;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "UnbindEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnbindEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Unbind disks from a enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnbindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnbindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<UnbindEnterpriseSnapshotPolicyResponse> UnbindEnterpriseSnapshotPolicyWithOptionsAsync(UnbindEnterpriseSnapshotPolicyRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskTargets))
            {
                query["DiskTargets"] = request.DiskTargets;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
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
                Action = "UnbindEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnbindEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Unbind disks from a enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnbindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UnbindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public UnbindEnterpriseSnapshotPolicyResponse UnbindEnterpriseSnapshotPolicy(UnbindEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UnbindEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Unbind disks from a enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnbindEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UnbindEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<UnbindEnterpriseSnapshotPolicyResponse> UnbindEnterpriseSnapshotPolicyAsync(UnbindEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UnbindEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes tags from the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>You can remove up to 20 tags at a time.</description></item>
        /// <item><description>If a tag is not bound to any instances after it is removed, the tag is deleted.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Removes tags from the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>You can remove up to 20 tags at a time.</description></item>
        /// <item><description>If a tag is not bound to any instances after it is removed, the tag is deleted.</description></item>
        /// </list>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["ResourceId"] = request.ResourceId;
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
                Version = "2021-07-30",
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
        /// <para>Removes tags from the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>You can remove up to 20 tags at a time.</description></item>
        /// <item><description>If a tag is not bound to any instances after it is removed, the tag is deleted.</description></item>
        /// </list>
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
        /// <para>Removes tags from the specified Elastic Block Storage (EBS) resources.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Operation description</h2>
        /// <list type="bullet">
        /// <item><description>You can remove up to 20 tags at a time.</description></item>
        /// <item><description>If a tag is not bound to any instances after it is removed, the tag is deleted.</description></item>
        /// </list>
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
        /// <para>Updates the attributes of a DiskPool instance and triggers a specification change order. Currently, only capacity changes are supported.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDiskPoolResponse
        /// </returns>
        public UpdateDiskPoolResponse UpdateDiskPoolWithOptions(UpdateDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapacityGb))
            {
                query["CapacityGb"] = request.CapacityGb;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                query["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModifyType))
            {
                query["ModifyType"] = request.ModifyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDiskPoolResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a DiskPool instance and triggers a specification change order. Currently, only capacity changes are supported.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDiskPoolRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDiskPoolResponse
        /// </returns>
        public async Task<UpdateDiskPoolResponse> UpdateDiskPoolWithOptionsAsync(UpdateDiskPoolRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapacityGb))
            {
                query["CapacityGb"] = request.CapacityGb;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskPoolId))
            {
                query["DiskPoolId"] = request.DiskPoolId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModifyType))
            {
                query["ModifyType"] = request.ModifyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["Type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDiskPool",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDiskPoolResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a DiskPool instance and triggers a specification change order. Currently, only capacity changes are supported.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDiskPoolResponse
        /// </returns>
        public UpdateDiskPoolResponse UpdateDiskPool(UpdateDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateDiskPoolWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a DiskPool instance and triggers a specification change order. Currently, only capacity changes are supported.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDiskPoolRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDiskPoolResponse
        /// </returns>
        public async Task<UpdateDiskPoolResponse> UpdateDiskPoolAsync(UpdateDiskPoolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateDiskPoolWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UpdateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public UpdateEnterpriseSnapshotPolicyResponse UpdateEnterpriseSnapshotPolicyWithOptions(UpdateEnterpriseSnapshotPolicyRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateEnterpriseSnapshotPolicyShrinkRequest request = new UpdateEnterpriseSnapshotPolicyShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CrossRegionCopyInfo))
            {
                request.CrossRegionCopyInfoShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CrossRegionCopyInfo, "CrossRegionCopyInfo", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.RetainRule))
            {
                request.RetainRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.RetainRule, "RetainRule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Schedule))
            {
                request.ScheduleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Schedule, "Schedule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SpecialRetainRules))
            {
                request.SpecialRetainRulesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SpecialRetainRules, "SpecialRetainRules", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StorageRule))
            {
                request.StorageRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StorageRule, "StorageRule", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrossRegionCopyInfoShrink))
            {
                query["CrossRegionCopyInfo"] = request.CrossRegionCopyInfoShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Desc))
            {
                query["Desc"] = request.Desc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainRuleShrink))
            {
                query["RetainRule"] = request.RetainRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleShrink))
            {
                query["Schedule"] = request.ScheduleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecialRetainRulesShrink))
            {
                query["SpecialRetainRules"] = request.SpecialRetainRulesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageRuleShrink))
            {
                query["StorageRule"] = request.StorageRuleShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEnterpriseSnapshotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UpdateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<UpdateEnterpriseSnapshotPolicyResponse> UpdateEnterpriseSnapshotPolicyWithOptionsAsync(UpdateEnterpriseSnapshotPolicyRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateEnterpriseSnapshotPolicyShrinkRequest request = new UpdateEnterpriseSnapshotPolicyShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.CrossRegionCopyInfo))
            {
                request.CrossRegionCopyInfoShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.CrossRegionCopyInfo, "CrossRegionCopyInfo", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.RetainRule))
            {
                request.RetainRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.RetainRule, "RetainRule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Schedule))
            {
                request.ScheduleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Schedule, "Schedule", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.SpecialRetainRules))
            {
                request.SpecialRetainRulesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.SpecialRetainRules, "SpecialRetainRules", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.StorageRule))
            {
                request.StorageRuleShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.StorageRule, "StorageRule", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrossRegionCopyInfoShrink))
            {
                query["CrossRegionCopyInfo"] = request.CrossRegionCopyInfoShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Desc))
            {
                query["Desc"] = request.Desc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyId))
            {
                query["PolicyId"] = request.PolicyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RetainRuleShrink))
            {
                query["RetainRule"] = request.RetainRuleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleShrink))
            {
                query["Schedule"] = request.ScheduleShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecialRetainRulesShrink))
            {
                query["SpecialRetainRules"] = request.SpecialRetainRulesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.State))
            {
                query["State"] = request.State;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageRuleShrink))
            {
                query["StorageRule"] = request.StorageRuleShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateEnterpriseSnapshotPolicy",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateEnterpriseSnapshotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public UpdateEnterpriseSnapshotPolicyResponse UpdateEnterpriseSnapshotPolicy(UpdateEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateEnterpriseSnapshotPolicyWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the configuration of an enterprise-level snapshot policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateEnterpriseSnapshotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateEnterpriseSnapshotPolicyResponse
        /// </returns>
        public async Task<UpdateEnterpriseSnapshotPolicyResponse> UpdateEnterpriseSnapshotPolicyAsync(UpdateEnterpriseSnapshotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateEnterpriseSnapshotPolicyWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a solution instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSolutionInstanceAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSolutionInstanceAttributeResponse
        /// </returns>
        public UpdateSolutionInstanceAttributeResponse UpdateSolutionInstanceAttributeWithOptions(UpdateSolutionInstanceAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SolutionInstanceId))
            {
                query["SolutionInstanceId"] = request.SolutionInstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSolutionInstanceAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSolutionInstanceAttributeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a solution instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSolutionInstanceAttributeRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSolutionInstanceAttributeResponse
        /// </returns>
        public async Task<UpdateSolutionInstanceAttributeResponse> UpdateSolutionInstanceAttributeWithOptionsAsync(UpdateSolutionInstanceAttributeRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientToken))
            {
                query["ClientToken"] = request.ClientToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["RegionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SolutionInstanceId))
            {
                query["SolutionInstanceId"] = request.SolutionInstanceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSolutionInstanceAttribute",
                Version = "2021-07-30",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSolutionInstanceAttributeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a solution instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSolutionInstanceAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSolutionInstanceAttributeResponse
        /// </returns>
        public UpdateSolutionInstanceAttributeResponse UpdateSolutionInstanceAttribute(UpdateSolutionInstanceAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSolutionInstanceAttributeWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the attributes of a solution instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSolutionInstanceAttributeRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSolutionInstanceAttributeResponse
        /// </returns>
        public async Task<UpdateSolutionInstanceAttributeResponse> UpdateSolutionInstanceAttributeAsync(UpdateSolutionInstanceAttributeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSolutionInstanceAttributeWithOptionsAsync(request, runtime);
        }

    }
}
