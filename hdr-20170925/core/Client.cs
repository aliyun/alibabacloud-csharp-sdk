// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Hdr20170925.Models;

namespace AlibabaCloud.SDK.Hdr20170925
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "hdr";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("hdr", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds instances to a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddProtectionEntitiesIntoGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddProtectionEntitiesIntoGroupResponse
        /// </returns>
        public AddProtectionEntitiesIntoGroupResponse AddProtectionEntitiesIntoGroupWithOptions(AddProtectionEntitiesIntoGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentPort))
            {
                body["AgentPort"] = request.AgentPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletionProtection))
            {
                body["DeletionProtection"] = request.DeletionProtection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIds))
            {
                body["InstanceIds"] = request.InstanceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageSetId))
            {
                body["StorageSetId"] = request.StorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageSetPartitionNumber))
            {
                body["StorageSetPartitionNumber"] = request.StorageSetPartitionNumber;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddProtectionEntitiesIntoGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddProtectionEntitiesIntoGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds instances to a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddProtectionEntitiesIntoGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddProtectionEntitiesIntoGroupResponse
        /// </returns>
        public async Task<AddProtectionEntitiesIntoGroupResponse> AddProtectionEntitiesIntoGroupWithOptionsAsync(AddProtectionEntitiesIntoGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentPort))
            {
                body["AgentPort"] = request.AgentPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletionProtection))
            {
                body["DeletionProtection"] = request.DeletionProtection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIds))
            {
                body["InstanceIds"] = request.InstanceIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageSetId))
            {
                body["StorageSetId"] = request.StorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StorageSetPartitionNumber))
            {
                body["StorageSetPartitionNumber"] = request.StorageSetPartitionNumber;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddProtectionEntitiesIntoGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddProtectionEntitiesIntoGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds instances to a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddProtectionEntitiesIntoGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// AddProtectionEntitiesIntoGroupResponse
        /// </returns>
        public AddProtectionEntitiesIntoGroupResponse AddProtectionEntitiesIntoGroup(AddProtectionEntitiesIntoGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return AddProtectionEntitiesIntoGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds instances to a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddProtectionEntitiesIntoGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// AddProtectionEntitiesIntoGroupResponse
        /// </returns>
        public async Task<AddProtectionEntitiesIntoGroupResponse> AddProtectionEntitiesIntoGroupAsync(AddProtectionEntitiesIntoGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await AddProtectionEntitiesIntoGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the recovery point.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeRecoveryPointRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeRecoveryPointResponse
        /// </returns>
        public ChangeRecoveryPointResponse ChangeRecoveryPointWithOptions(ChangeRecoveryPointRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChangeRecoveryPoint",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeRecoveryPointResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the recovery point.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeRecoveryPointRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChangeRecoveryPointResponse
        /// </returns>
        public async Task<ChangeRecoveryPointResponse> ChangeRecoveryPointWithOptionsAsync(ChangeRecoveryPointRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChangeRecoveryPoint",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChangeRecoveryPointResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the recovery point.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeRecoveryPointRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeRecoveryPointResponse
        /// </returns>
        public ChangeRecoveryPointResponse ChangeRecoveryPoint(ChangeRecoveryPointRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ChangeRecoveryPointWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Replaces the recovery point.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChangeRecoveryPointRequest
        /// </param>
        /// 
        /// <returns>
        /// ChangeRecoveryPointResponse
        /// </returns>
        public async Task<ChangeRecoveryPointResponse> ChangeRecoveryPointAsync(ChangeRecoveryPointRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ChangeRecoveryPointWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Confirms a failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CommitFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CommitFailoverResponse
        /// </returns>
        public CommitFailoverResponse CommitFailoverWithOptions(CommitFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CommitFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CommitFailoverResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Confirms a failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CommitFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CommitFailoverResponse
        /// </returns>
        public async Task<CommitFailoverResponse> CommitFailoverWithOptionsAsync(CommitFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CommitFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CommitFailoverResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Confirms a failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CommitFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// CommitFailoverResponse
        /// </returns>
        public CommitFailoverResponse CommitFailover(CommitFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CommitFailoverWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Confirms a failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CommitFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// CommitFailoverResponse
        /// </returns>
        public async Task<CommitFailoverResponse> CommitFailoverAsync(CommitFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CommitFailoverWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDrSitePairResponse
        /// </returns>
        public CreateDrSitePairResponse CreateDrSitePairWithOptions(CreateDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateDrVpc))
            {
                body["AutoCreateDrVpc"] = request.AutoCreateDrVpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteCloudId))
            {
                body["PrimarySiteCloudId"] = request.PrimarySiteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                body["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteRegionId))
            {
                body["PrimarySiteRegionId"] = request.PrimarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteType))
            {
                body["PrimarySiteType"] = request.PrimarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteVpcId))
            {
                body["PrimarySiteVpcId"] = request.PrimarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteZoneId))
            {
                body["PrimarySiteZoneId"] = request.PrimarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationType))
            {
                body["ReplicationType"] = request.ReplicationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteCloudId))
            {
                body["SecondarySiteCloudId"] = request.SecondarySiteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                body["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteRegionId))
            {
                body["SecondarySiteRegionId"] = request.SecondarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteType))
            {
                body["SecondarySiteType"] = request.SecondarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteVpcId))
            {
                body["SecondarySiteVpcId"] = request.SecondarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteZoneId))
            {
                body["SecondarySiteZoneId"] = request.SecondarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                body["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDrSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDrSitePairResponse
        /// </returns>
        public async Task<CreateDrSitePairResponse> CreateDrSitePairWithOptionsAsync(CreateDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateDrVpc))
            {
                body["AutoCreateDrVpc"] = request.AutoCreateDrVpc;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteCloudId))
            {
                body["PrimarySiteCloudId"] = request.PrimarySiteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                body["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteRegionId))
            {
                body["PrimarySiteRegionId"] = request.PrimarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteType))
            {
                body["PrimarySiteType"] = request.PrimarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteVpcId))
            {
                body["PrimarySiteVpcId"] = request.PrimarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteZoneId))
            {
                body["PrimarySiteZoneId"] = request.PrimarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationType))
            {
                body["ReplicationType"] = request.ReplicationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteCloudId))
            {
                body["SecondarySiteCloudId"] = request.SecondarySiteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                body["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteRegionId))
            {
                body["SecondarySiteRegionId"] = request.SecondarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteType))
            {
                body["SecondarySiteType"] = request.SecondarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteVpcId))
            {
                body["SecondarySiteVpcId"] = request.SecondarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteZoneId))
            {
                body["SecondarySiteZoneId"] = request.SecondarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                body["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDrSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDrSitePairResponse
        /// </returns>
        public CreateDrSitePairResponse CreateDrSitePair(CreateDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateDrSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDrSitePairResponse
        /// </returns>
        public async Task<CreateDrSitePairResponse> CreateDrSitePairAsync(CreateDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateDrSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateNetworkMappingResponse
        /// </returns>
        public CreateNetworkMappingResponse CreateNetworkMappingWithOptions(CreateNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryNetworkId))
            {
                body["PrimaryNetworkId"] = request.PrimaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryNetworkId))
            {
                body["SecondaryNetworkId"] = request.SecondaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateNetworkMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateNetworkMappingResponse
        /// </returns>
        public async Task<CreateNetworkMappingResponse> CreateNetworkMappingWithOptionsAsync(CreateNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryNetworkId))
            {
                body["PrimaryNetworkId"] = request.PrimaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryNetworkId))
            {
                body["SecondaryNetworkId"] = request.SecondaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateNetworkMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateNetworkMappingResponse
        /// </returns>
        public CreateNetworkMappingResponse CreateNetworkMapping(CreateNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateNetworkMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateNetworkMappingResponse
        /// </returns>
        public async Task<CreateNetworkMappingResponse> CreateNetworkMappingAsync(CreateNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateNetworkMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Create a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProtectionGroupResponse
        /// </returns>
        public CreateProtectionGroupResponse CreateProtectionGroupWithOptions(CreateProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrStorageSetId))
            {
                body["DrStorageSetId"] = request.DrStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryZoneId))
            {
                body["PrimaryZoneId"] = request.PrimaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductStorageSetId))
            {
                body["ProductStorageSetId"] = request.ProductStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaBandwidth))
            {
                body["ReplicaBandwidth"] = request.ReplicaBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Rpo))
            {
                body["Rpo"] = request.Rpo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryZoneId))
            {
                body["SecondaryZoneId"] = request.SecondaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProtectionGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Create a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProtectionGroupResponse
        /// </returns>
        public async Task<CreateProtectionGroupResponse> CreateProtectionGroupWithOptionsAsync(CreateProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrStorageSetId))
            {
                body["DrStorageSetId"] = request.DrStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryZoneId))
            {
                body["PrimaryZoneId"] = request.PrimaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductStorageSetId))
            {
                body["ProductStorageSetId"] = request.ProductStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaBandwidth))
            {
                body["ReplicaBandwidth"] = request.ReplicaBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Rpo))
            {
                body["Rpo"] = request.Rpo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryZoneId))
            {
                body["SecondaryZoneId"] = request.SecondaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProtectionGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Create a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProtectionGroupResponse
        /// </returns>
        public CreateProtectionGroupResponse CreateProtectionGroup(CreateProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateProtectionGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Create a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProtectionGroupResponse
        /// </returns>
        public async Task<CreateProtectionGroupResponse> CreateProtectionGroupAsync(CreateProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateProtectionGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRecoveryPlanResponse
        /// </returns>
        public CreateRecoveryPlanResponse CreateRecoveryPlanWithOptions(CreateRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Direction))
            {
                query["Direction"] = request.Direction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRecoveryPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRecoveryPlanResponse
        /// </returns>
        public async Task<CreateRecoveryPlanResponse> CreateRecoveryPlanWithOptionsAsync(CreateRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Direction))
            {
                query["Direction"] = request.Direction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRecoveryPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRecoveryPlanResponse
        /// </returns>
        public CreateRecoveryPlanResponse CreateRecoveryPlan(CreateRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateRecoveryPlanWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRecoveryPlanResponse
        /// </returns>
        public async Task<CreateRecoveryPlanResponse> CreateRecoveryPlanAsync(CreateRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateRecoveryPlanWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSecurityGroupMappingResponse
        /// </returns>
        public CreateSecurityGroupMappingResponse CreateSecurityGroupMappingWithOptions(CreateSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateSecurityGroup))
            {
                body["AutoCreateSecurityGroup"] = request.AutoCreateSecurityGroup;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoSyncRule))
            {
                body["AutoSyncRule"] = request.AutoSyncRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateSecurityGroupName))
            {
                body["CreateSecurityGroupName"] = request.CreateSecurityGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySecurityGroupId))
            {
                body["PrimarySecurityGroupId"] = request.PrimarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySecurityGroupId))
            {
                body["SecondarySecurityGroupId"] = request.SecondarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSecurityGroupMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSecurityGroupMappingResponse
        /// </returns>
        public async Task<CreateSecurityGroupMappingResponse> CreateSecurityGroupMappingWithOptionsAsync(CreateSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateSecurityGroup))
            {
                body["AutoCreateSecurityGroup"] = request.AutoCreateSecurityGroup;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoSyncRule))
            {
                body["AutoSyncRule"] = request.AutoSyncRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateSecurityGroupName))
            {
                body["CreateSecurityGroupName"] = request.CreateSecurityGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryInfrastructureId))
            {
                body["PrimaryInfrastructureId"] = request.PrimaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySecurityGroupId))
            {
                body["PrimarySecurityGroupId"] = request.PrimarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryInfrastructureId))
            {
                body["SecondaryInfrastructureId"] = request.SecondaryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySecurityGroupId))
            {
                body["SecondarySecurityGroupId"] = request.SecondarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSecurityGroupMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSecurityGroupMappingResponse
        /// </returns>
        public CreateSecurityGroupMappingResponse CreateSecurityGroupMapping(CreateSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSecurityGroupMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSecurityGroupMappingResponse
        /// </returns>
        public async Task<CreateSecurityGroupMappingResponse> CreateSecurityGroupMappingAsync(CreateSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSecurityGroupMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disaster recovery site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSitePairResponse
        /// </returns>
        public CreateSitePairResponse CreateSitePairWithOptions(CreateSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                query["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteRegionId))
            {
                query["PrimarySiteRegionId"] = request.PrimarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteType))
            {
                query["PrimarySiteType"] = request.PrimarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteVpcId))
            {
                query["PrimarySiteVpcId"] = request.PrimarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteZoneId))
            {
                query["PrimarySiteZoneId"] = request.PrimarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                query["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteRegionId))
            {
                query["SecondarySiteRegionId"] = request.SecondarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteType))
            {
                query["SecondarySiteType"] = request.SecondarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteVpcId))
            {
                query["SecondarySiteVpcId"] = request.SecondarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteZoneId))
            {
                query["SecondarySiteZoneId"] = request.SecondarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                query["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disaster recovery site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSitePairResponse
        /// </returns>
        public async Task<CreateSitePairResponse> CreateSitePairWithOptionsAsync(CreateSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                query["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteRegionId))
            {
                query["PrimarySiteRegionId"] = request.PrimarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteType))
            {
                query["PrimarySiteType"] = request.PrimarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteVpcId))
            {
                query["PrimarySiteVpcId"] = request.PrimarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteZoneId))
            {
                query["PrimarySiteZoneId"] = request.PrimarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                query["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteRegionId))
            {
                query["SecondarySiteRegionId"] = request.SecondarySiteRegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteType))
            {
                query["SecondarySiteType"] = request.SecondarySiteType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteVpcId))
            {
                query["SecondarySiteVpcId"] = request.SecondarySiteVpcId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteZoneId))
            {
                query["SecondarySiteZoneId"] = request.SecondarySiteZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                query["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disaster recovery site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSitePairResponse
        /// </returns>
        public CreateSitePairResponse CreateSitePair(CreateSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a disaster recovery site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSitePairResponse
        /// </returns>
        public async Task<CreateSitePairResponse> CreateSitePairAsync(CreateSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateZoneMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateZoneMappingResponse
        /// </returns>
        public CreateZoneMappingResponse CreateZoneMappingWithOptions(CreateZoneMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryZoneId))
            {
                body["PrimaryZoneId"] = request.PrimaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryZoneId))
            {
                body["SecondaryZoneId"] = request.SecondaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateZoneMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateZoneMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateZoneMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateZoneMappingResponse
        /// </returns>
        public async Task<CreateZoneMappingResponse> CreateZoneMappingWithOptionsAsync(CreateZoneMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryZoneId))
            {
                body["PrimaryZoneId"] = request.PrimaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryZoneId))
            {
                body["SecondaryZoneId"] = request.SecondaryZoneId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateZoneMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateZoneMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateZoneMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateZoneMappingResponse
        /// </returns>
        public CreateZoneMappingResponse CreateZoneMapping(CreateZoneMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CreateZoneMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateZoneMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateZoneMappingResponse
        /// </returns>
        public async Task<CreateZoneMappingResponse> CreateZoneMappingAsync(CreateZoneMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CreateZoneMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDrSitePairResponse
        /// </returns>
        public DeleteDrSitePairResponse DeleteDrSitePairWithOptions(DeleteDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDrSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDrSitePairResponse
        /// </returns>
        public async Task<DeleteDrSitePairResponse> DeleteDrSitePairWithOptionsAsync(DeleteDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDrSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDrSitePairResponse
        /// </returns>
        public DeleteDrSitePairResponse DeleteDrSitePair(DeleteDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteDrSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDrSitePairResponse
        /// </returns>
        public async Task<DeleteDrSitePairResponse> DeleteDrSitePairAsync(DeleteDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteDrSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteNetworkMappingResponse
        /// </returns>
        public DeleteNetworkMappingResponse DeleteNetworkMappingWithOptions(DeleteNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteNetworkMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteNetworkMappingResponse
        /// </returns>
        public async Task<DeleteNetworkMappingResponse> DeleteNetworkMappingWithOptionsAsync(DeleteNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteNetworkMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteNetworkMappingResponse
        /// </returns>
        public DeleteNetworkMappingResponse DeleteNetworkMapping(DeleteNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteNetworkMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteNetworkMappingResponse
        /// </returns>
        public async Task<DeleteNetworkMappingResponse> DeleteNetworkMappingAsync(DeleteNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteNetworkMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProtectionGroupResponse
        /// </returns>
        public DeleteProtectionGroupResponse DeleteProtectionGroupWithOptions(DeleteProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProtectionGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProtectionGroupResponse
        /// </returns>
        public async Task<DeleteProtectionGroupResponse> DeleteProtectionGroupWithOptionsAsync(DeleteProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProtectionGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProtectionGroupResponse
        /// </returns>
        public DeleteProtectionGroupResponse DeleteProtectionGroup(DeleteProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteProtectionGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProtectionGroupResponse
        /// </returns>
        public async Task<DeleteProtectionGroupResponse> DeleteProtectionGroupAsync(DeleteProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteProtectionGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified recovery plan based on the recovery plan ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRecoveryPlanResponse
        /// </returns>
        public DeleteRecoveryPlanResponse DeleteRecoveryPlanWithOptions(DeleteRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRecoveryPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified recovery plan based on the recovery plan ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRecoveryPlanResponse
        /// </returns>
        public async Task<DeleteRecoveryPlanResponse> DeleteRecoveryPlanWithOptionsAsync(DeleteRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRecoveryPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified recovery plan based on the recovery plan ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRecoveryPlanResponse
        /// </returns>
        public DeleteRecoveryPlanResponse DeleteRecoveryPlan(DeleteRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteRecoveryPlanWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified recovery plan based on the recovery plan ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRecoveryPlanResponse
        /// </returns>
        public async Task<DeleteRecoveryPlanResponse> DeleteRecoveryPlanAsync(DeleteRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteRecoveryPlanWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSecurityGroupMappingResponse
        /// </returns>
        public DeleteSecurityGroupMappingResponse DeleteSecurityGroupMappingWithOptions(DeleteSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSecurityGroupMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSecurityGroupMappingResponse
        /// </returns>
        public async Task<DeleteSecurityGroupMappingResponse> DeleteSecurityGroupMappingWithOptionsAsync(DeleteSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSecurityGroupMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSecurityGroupMappingResponse
        /// </returns>
        public DeleteSecurityGroupMappingResponse DeleteSecurityGroupMapping(DeleteSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSecurityGroupMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSecurityGroupMappingResponse
        /// </returns>
        public async Task<DeleteSecurityGroupMappingResponse> DeleteSecurityGroupMappingAsync(DeleteSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSecurityGroupMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSitePairResponse
        /// </returns>
        public DeleteSitePairResponse DeleteSitePairWithOptions(DeleteSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSitePairResponse
        /// </returns>
        public async Task<DeleteSitePairResponse> DeleteSitePairWithOptionsAsync(DeleteSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSitePairResponse
        /// </returns>
        public DeleteSitePairResponse DeleteSitePair(DeleteSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSitePairResponse
        /// </returns>
        public async Task<DeleteSitePairResponse> DeleteSitePairAsync(DeleteSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteZoneMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteZoneMappingResponse
        /// </returns>
        public DeleteZoneMappingResponse DeleteZoneMappingWithOptions(DeleteZoneMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteZoneMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteZoneMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteZoneMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteZoneMappingResponse
        /// </returns>
        public async Task<DeleteZoneMappingResponse> DeleteZoneMappingWithOptionsAsync(DeleteZoneMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteZoneMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteZoneMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteZoneMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteZoneMappingResponse
        /// </returns>
        public DeleteZoneMappingResponse DeleteZoneMapping(DeleteZoneMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DeleteZoneMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a zone mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteZoneMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteZoneMappingResponse
        /// </returns>
        public async Task<DeleteZoneMappingResponse> DeleteZoneMappingAsync(DeleteZoneMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DeleteZoneMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available instance types for scenarios such as disaster recovery drills, failover, and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAvailableInstanceTypesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAvailableInstanceTypesResponse
        /// </returns>
        public DescribeAvailableInstanceTypesResponse DescribeAvailableInstanceTypesWithOptions(DescribeAvailableInstanceTypesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["ChargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskType))
            {
                query["DiskType"] = request.DiskType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                query["Filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IoOptimized))
            {
                query["IoOptimized"] = request.IoOptimized;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Order))
            {
                query["Order"] = request.Order;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["Region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserClient))
            {
                query["UserClient"] = request.UserClient;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                query["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeAvailableInstanceTypes",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAvailableInstanceTypesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available instance types for scenarios such as disaster recovery drills, failover, and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAvailableInstanceTypesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeAvailableInstanceTypesResponse
        /// </returns>
        public async Task<DescribeAvailableInstanceTypesResponse> DescribeAvailableInstanceTypesWithOptionsAsync(DescribeAvailableInstanceTypesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["ChargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DiskType))
            {
                query["DiskType"] = request.DiskType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                query["Filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IoOptimized))
            {
                query["IoOptimized"] = request.IoOptimized;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Network))
            {
                query["Network"] = request.Network;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Order))
            {
                query["Order"] = request.Order;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["Region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["SortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserClient))
            {
                query["UserClient"] = request.UserClient;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneId))
            {
                query["ZoneId"] = request.ZoneId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeAvailableInstanceTypes",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeAvailableInstanceTypesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available instance types for scenarios such as disaster recovery drills, failover, and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAvailableInstanceTypesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAvailableInstanceTypesResponse
        /// </returns>
        public DescribeAvailableInstanceTypesResponse DescribeAvailableInstanceTypes(DescribeAvailableInstanceTypesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeAvailableInstanceTypesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the available instance types for scenarios such as disaster recovery drills, failover, and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeAvailableInstanceTypesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeAvailableInstanceTypesResponse
        /// </returns>
        public async Task<DescribeAvailableInstanceTypesResponse> DescribeAvailableInstanceTypesAsync(DescribeAvailableInstanceTypesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeAvailableInstanceTypesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery site pairs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDrSitePairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDrSitePairsResponse
        /// </returns>
        public DescribeDrSitePairsResponse DescribeDrSitePairsWithOptions(DescribeDrSitePairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairIds))
            {
                body["SitePairIds"] = request.SitePairIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                body["SitePairType"] = request.SitePairType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statistics))
            {
                body["Statistics"] = request.Statistics;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDrSitePairs",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDrSitePairsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery site pairs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDrSitePairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeDrSitePairsResponse
        /// </returns>
        public async Task<DescribeDrSitePairsResponse> DescribeDrSitePairsWithOptionsAsync(DescribeDrSitePairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairIds))
            {
                body["SitePairIds"] = request.SitePairIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                body["SitePairType"] = request.SitePairType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statistics))
            {
                body["Statistics"] = request.Statistics;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeDrSitePairs",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeDrSitePairsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery site pairs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDrSitePairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDrSitePairsResponse
        /// </returns>
        public DescribeDrSitePairsResponse DescribeDrSitePairs(DescribeDrSitePairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeDrSitePairsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the disaster recovery site pairs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeDrSitePairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeDrSitePairsResponse
        /// </returns>
        public async Task<DescribeDrSitePairsResponse> DescribeDrSitePairsAsync(DescribeDrSitePairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeDrSitePairsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site infrastructure information. Hybrid Disaster Recovery supports IDC-to-cloud disaster recovery, cross-region disaster recovery, and cross-zone disaster recovery. The infrastructure used by sites varies across scenarios. For example, the source site for IDC-to-cloud disaster recovery may use physical servers or vCenter as the infrastructure, whereas cross-region and cross-zone disaster recovery primarily use Alibaba Cloud as the infrastructure.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeInfrastructuresRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeInfrastructuresResponse
        /// </returns>
        public DescribeInfrastructuresResponse DescribeInfrastructuresWithOptions(DescribeInfrastructuresRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteId))
            {
                query["SiteId"] = request.SiteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeInfrastructures",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeInfrastructuresResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site infrastructure information. Hybrid Disaster Recovery supports IDC-to-cloud disaster recovery, cross-region disaster recovery, and cross-zone disaster recovery. The infrastructure used by sites varies across scenarios. For example, the source site for IDC-to-cloud disaster recovery may use physical servers or vCenter as the infrastructure, whereas cross-region and cross-zone disaster recovery primarily use Alibaba Cloud as the infrastructure.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeInfrastructuresRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeInfrastructuresResponse
        /// </returns>
        public async Task<DescribeInfrastructuresResponse> DescribeInfrastructuresWithOptionsAsync(DescribeInfrastructuresRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteId))
            {
                query["SiteId"] = request.SiteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeInfrastructures",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeInfrastructuresResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site infrastructure information. Hybrid Disaster Recovery supports IDC-to-cloud disaster recovery, cross-region disaster recovery, and cross-zone disaster recovery. The infrastructure used by sites varies across scenarios. For example, the source site for IDC-to-cloud disaster recovery may use physical servers or vCenter as the infrastructure, whereas cross-region and cross-zone disaster recovery primarily use Alibaba Cloud as the infrastructure.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeInfrastructuresRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeInfrastructuresResponse
        /// </returns>
        public DescribeInfrastructuresResponse DescribeInfrastructures(DescribeInfrastructuresRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeInfrastructuresWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site infrastructure information. Hybrid Disaster Recovery supports IDC-to-cloud disaster recovery, cross-region disaster recovery, and cross-zone disaster recovery. The infrastructure used by sites varies across scenarios. For example, the source site for IDC-to-cloud disaster recovery may use physical servers or vCenter as the infrastructure, whereas cross-region and cross-zone disaster recovery primarily use Alibaba Cloud as the infrastructure.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeInfrastructuresRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeInfrastructuresResponse
        /// </returns>
        public async Task<DescribeInfrastructuresResponse> DescribeInfrastructuresAsync(DescribeInfrastructuresRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeInfrastructuresWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the network mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeNetworkMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeNetworkMappingsResponse
        /// </returns>
        public DescribeNetworkMappingsResponse DescribeNetworkMappingsWithOptions(DescribeNetworkMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeNetworkMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeNetworkMappingsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the network mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeNetworkMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeNetworkMappingsResponse
        /// </returns>
        public async Task<DescribeNetworkMappingsResponse> DescribeNetworkMappingsWithOptionsAsync(DescribeNetworkMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeNetworkMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeNetworkMappingsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the network mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeNetworkMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeNetworkMappingsResponse
        /// </returns>
        public DescribeNetworkMappingsResponse DescribeNetworkMappings(DescribeNetworkMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeNetworkMappingsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the network mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeNetworkMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeNetworkMappingsResponse
        /// </returns>
        public async Task<DescribeNetworkMappingsResponse> DescribeNetworkMappingsAsync(DescribeNetworkMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeNetworkMappingsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protected instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionEntitiesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionEntitiesResponse
        /// </returns>
        [Obsolete("OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.")]
        // Deprecated
        public DescribeProtectionEntitiesResponse DescribeProtectionEntitiesWithOptions(DescribeProtectionEntitiesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                body["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProtectionInstanceId))
            {
                body["ProtectionInstanceId"] = request.ProtectionInstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statuses))
            {
                body["Statuses"] = request.Statuses;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeProtectionEntities",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeProtectionEntitiesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protected instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionEntitiesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionEntitiesResponse
        /// </returns>
        [Obsolete("OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.")]
        // Deprecated
        public async Task<DescribeProtectionEntitiesResponse> DescribeProtectionEntitiesWithOptionsAsync(DescribeProtectionEntitiesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["InstanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceName))
            {
                body["InstanceName"] = request.InstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProtectionInstanceId))
            {
                body["ProtectionInstanceId"] = request.ProtectionInstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statuses))
            {
                body["Statuses"] = request.Statuses;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeProtectionEntities",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeProtectionEntitiesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protected instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionEntitiesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionEntitiesResponse
        /// </returns>
        [Obsolete("OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.")]
        // Deprecated
        public DescribeProtectionEntitiesResponse DescribeProtectionEntities(DescribeProtectionEntitiesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeProtectionEntitiesWithOptions(request, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protected instances.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionEntitiesRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionEntitiesResponse
        /// </returns>
        [Obsolete("OpenAPI DescribeProtectionEntities is deprecated, please use hdr::2017-09-25::DescribeProtectionInstances instead.")]
        // Deprecated
        public async Task<DescribeProtectionEntitiesResponse> DescribeProtectionEntitiesAsync(DescribeProtectionEntitiesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeProtectionEntitiesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protection groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionGroupsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionGroupsResponse
        /// </returns>
        public DescribeProtectionGroupsResponse DescribeProtectionGroupsWithOptions(DescribeProtectionGroupsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Directions))
            {
                body["Directions"] = request.Directions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteCloudId))
            {
                body["RemoteCloudId"] = request.RemoteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationTypes))
            {
                body["ReplicationTypes"] = request.ReplicationTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairTypes))
            {
                body["SitePairTypes"] = request.SitePairTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statuses))
            {
                body["Statuses"] = request.Statuses;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeProtectionGroups",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeProtectionGroupsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protection groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionGroupsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionGroupsResponse
        /// </returns>
        public async Task<DescribeProtectionGroupsResponse> DescribeProtectionGroupsWithOptionsAsync(DescribeProtectionGroupsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Directions))
            {
                body["Directions"] = request.Directions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["PageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RemoteCloudId))
            {
                body["RemoteCloudId"] = request.RemoteCloudId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationTypes))
            {
                body["ReplicationTypes"] = request.ReplicationTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairTypes))
            {
                body["SitePairTypes"] = request.SitePairTypes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Statuses))
            {
                body["Statuses"] = request.Statuses;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeProtectionGroups",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeProtectionGroupsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protection groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionGroupsResponse
        /// </returns>
        public DescribeProtectionGroupsResponse DescribeProtectionGroups(DescribeProtectionGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeProtectionGroupsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of protection groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeProtectionGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeProtectionGroupsResponse
        /// </returns>
        public async Task<DescribeProtectionGroupsResponse> DescribeProtectionGroupsAsync(DescribeProtectionGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeProtectionGroupsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlanResponse
        /// </returns>
        public DescribeRecoveryPlanResponse DescribeRecoveryPlanWithOptions(DescribeRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlanResponse
        /// </returns>
        public async Task<DescribeRecoveryPlanResponse> DescribeRecoveryPlanWithOptionsAsync(DescribeRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlanResponse
        /// </returns>
        public DescribeRecoveryPlanResponse DescribeRecoveryPlan(DescribeRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeRecoveryPlanWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlanResponse
        /// </returns>
        public async Task<DescribeRecoveryPlanResponse> DescribeRecoveryPlanAsync(DescribeRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeRecoveryPlanWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recovery plans in a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlansRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlansResponse
        /// </returns>
        public DescribeRecoveryPlansResponse DescribeRecoveryPlansWithOptions(DescribeRecoveryPlansRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRecoveryPlans",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPlansResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recovery plans in a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlansRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlansResponse
        /// </returns>
        public async Task<DescribeRecoveryPlansResponse> DescribeRecoveryPlansWithOptionsAsync(DescribeRecoveryPlansRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeRecoveryPlans",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPlansResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recovery plans in a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlansResponse
        /// </returns>
        public DescribeRecoveryPlansResponse DescribeRecoveryPlans(DescribeRecoveryPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeRecoveryPlansWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the recovery plans in a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPlansResponse
        /// </returns>
        public async Task<DescribeRecoveryPlansResponse> DescribeRecoveryPlansAsync(DescribeRecoveryPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeRecoveryPlansWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available recovery points.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPointsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPointsResponse
        /// </returns>
        public DescribeRecoveryPointsResponse DescribeRecoveryPointsWithOptions(DescribeRecoveryPointsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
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
                Action = "DescribeRecoveryPoints",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPointsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available recovery points.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPointsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPointsResponse
        /// </returns>
        public async Task<DescribeRecoveryPointsResponse> DescribeRecoveryPointsWithOptionsAsync(DescribeRecoveryPointsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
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
                Action = "DescribeRecoveryPoints",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeRecoveryPointsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available recovery points.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPointsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPointsResponse
        /// </returns>
        public DescribeRecoveryPointsResponse DescribeRecoveryPoints(DescribeRecoveryPointsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeRecoveryPointsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries available recovery points.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeRecoveryPointsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeRecoveryPointsResponse
        /// </returns>
        public async Task<DescribeRecoveryPointsResponse> DescribeRecoveryPointsAsync(DescribeRecoveryPointsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeRecoveryPointsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeServerResponse
        /// </returns>
        public DescribeServerResponse DescribeServerWithOptions(DescribeServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeServerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeServerResponse
        /// </returns>
        public async Task<DescribeServerResponse> DescribeServerWithOptionsAsync(DescribeServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeServerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServerRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeServerResponse
        /// </returns>
        public DescribeServerResponse DescribeServer(DescribeServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeServerWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServerRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeServerResponse
        /// </returns>
        public async Task<DescribeServerResponse> DescribeServerAsync(DescribeServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeServerWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeServersResponse
        /// </returns>
        public DescribeServersResponse DescribeServersWithOptions(DescribeServersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerIds))
            {
                query["ServerIds"] = request.ServerIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeServers",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeServersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeServersResponse
        /// </returns>
        public async Task<DescribeServersResponse> DescribeServersWithOptionsAsync(DescribeServersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerIds))
            {
                query["ServerIds"] = request.ServerIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeServers",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeServersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeServersResponse
        /// </returns>
        public DescribeServersResponse DescribeServers(DescribeServersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeServersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries protected servers.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeServersRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeServersResponse
        /// </returns>
        public async Task<DescribeServersResponse> DescribeServersAsync(DescribeServersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeServersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSiteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSiteResponse
        /// </returns>
        public DescribeSiteResponse DescribeSiteWithOptions(DescribeSiteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteId))
            {
                query["SiteId"] = request.SiteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSite",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSiteResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSiteRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSiteResponse
        /// </returns>
        public async Task<DescribeSiteResponse> DescribeSiteWithOptionsAsync(DescribeSiteRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteId))
            {
                query["SiteId"] = request.SiteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSite",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSiteResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSiteRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSiteResponse
        /// </returns>
        public DescribeSiteResponse DescribeSite(DescribeSiteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSiteWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the site information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSiteRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSiteResponse
        /// </returns>
        public async Task<DescribeSiteResponse> DescribeSiteAsync(DescribeSiteRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSiteWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairResponse
        /// </returns>
        public DescribeSitePairResponse DescribeSitePairWithOptions(DescribeSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairResponse
        /// </returns>
        public async Task<DescribeSitePairResponse> DescribeSitePairWithOptionsAsync(DescribeSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairResponse
        /// </returns>
        public DescribeSitePairResponse DescribeSitePair(DescribeSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairResponse
        /// </returns>
        public async Task<DescribeSitePairResponse> DescribeSitePairAsync(DescribeSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the security group mappings of a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairSecurityGroupMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairSecurityGroupMappingsResponse
        /// </returns>
        public DescribeSitePairSecurityGroupMappingsResponse DescribeSitePairSecurityGroupMappingsWithOptions(DescribeSitePairSecurityGroupMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairSecurityGroupMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairSecurityGroupMappingsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the security group mappings of a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairSecurityGroupMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairSecurityGroupMappingsResponse
        /// </returns>
        public async Task<DescribeSitePairSecurityGroupMappingsResponse> DescribeSitePairSecurityGroupMappingsWithOptionsAsync(DescribeSitePairSecurityGroupMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairSecurityGroupMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairSecurityGroupMappingsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the security group mappings of a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairSecurityGroupMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairSecurityGroupMappingsResponse
        /// </returns>
        public DescribeSitePairSecurityGroupMappingsResponse DescribeSitePairSecurityGroupMappings(DescribeSitePairSecurityGroupMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSitePairSecurityGroupMappingsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the security group mappings of a site pair.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairSecurityGroupMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairSecurityGroupMappingsResponse
        /// </returns>
        public async Task<DescribeSitePairSecurityGroupMappingsResponse> DescribeSitePairSecurityGroupMappingsAsync(DescribeSitePairSecurityGroupMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSitePairSecurityGroupMappingsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query performance statistics for a site.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairStatisticsResponse
        /// </returns>
        public DescribeSitePairStatisticsResponse DescribeSitePairStatisticsWithOptions(DescribeSitePairStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairStatistics",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairStatisticsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query performance statistics for a site.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairStatisticsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairStatisticsResponse
        /// </returns>
        public async Task<DescribeSitePairStatisticsResponse> DescribeSitePairStatisticsWithOptionsAsync(DescribeSitePairStatisticsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairStatistics",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairStatisticsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query performance statistics for a site.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairStatisticsResponse
        /// </returns>
        public DescribeSitePairStatisticsResponse DescribeSitePairStatistics(DescribeSitePairStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSitePairStatisticsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query performance statistics for a site.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairStatisticsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairStatisticsResponse
        /// </returns>
        public async Task<DescribeSitePairStatisticsResponse> DescribeSitePairStatisticsAsync(DescribeSitePairStatisticsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSitePairStatisticsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairsResponse
        /// </returns>
        public DescribeSitePairsResponse DescribeSitePairsWithOptions(DescribeSitePairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                query["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairs",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairsResponse
        /// </returns>
        public async Task<DescribeSitePairsResponse> DescribeSitePairsWithOptionsAsync(DescribeSitePairsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairType))
            {
                query["SitePairType"] = request.SitePairType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSitePairs",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSitePairsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairsResponse
        /// </returns>
        public DescribeSitePairsResponse DescribeSitePairs(DescribeSitePairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSitePairsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Query site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSitePairsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSitePairsResponse
        /// </returns>
        public async Task<DescribeSitePairsResponse> DescribeSitePairsAsync(DescribeSitePairsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSitePairsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the overview information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSummaryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSummaryResponse
        /// </returns>
        public DescribeSummaryResponse DescribeSummaryWithOptions(DescribeSummaryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSummary",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSummaryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the overview information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSummaryRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeSummaryResponse
        /// </returns>
        public async Task<DescribeSummaryResponse> DescribeSummaryWithOptionsAsync(DescribeSummaryRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeSummary",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeSummaryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the overview information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSummaryResponse
        /// </returns>
        public DescribeSummaryResponse DescribeSummary(DescribeSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeSummaryWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the overview information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeSummaryResponse
        /// </returns>
        public async Task<DescribeSummaryResponse> DescribeSummaryAsync(DescribeSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeSummaryWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task by task ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTaskResponse
        /// </returns>
        public DescribeTaskResponse DescribeTaskWithOptions(DescribeTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "DescribeTask",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task by task ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTaskRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTaskResponse
        /// </returns>
        public async Task<DescribeTaskResponse> DescribeTaskWithOptionsAsync(DescribeTaskRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
                Action = "DescribeTask",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task by task ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTaskResponse
        /// </returns>
        public DescribeTaskResponse DescribeTask(DescribeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeTaskWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified task by task ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTaskResponse
        /// </returns>
        public async Task<DescribeTaskResponse> DescribeTaskAsync(DescribeTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeTaskWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public DescribeTasksResponse DescribeTasksWithOptions(DescribeTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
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
                Action = "DescribeTasks",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public async Task<DescribeTasksResponse> DescribeTasksWithOptionsAsync(DescribeTasksRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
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
                Action = "DescribeTasks",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public DescribeTasksResponse DescribeTasks(DescribeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeTasksWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeTasksResponse
        /// </returns>
        public async Task<DescribeTasksResponse> DescribeTasksAsync(DescribeTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeTasksWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of zone mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeZoneMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeZoneMappingsResponse
        /// </returns>
        public DescribeZoneMappingsResponse DescribeZoneMappingsWithOptions(DescribeZoneMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeZoneMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeZoneMappingsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of zone mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeZoneMappingsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DescribeZoneMappingsResponse
        /// </returns>
        public async Task<DescribeZoneMappingsResponse> DescribeZoneMappingsWithOptionsAsync(DescribeZoneMappingsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMappingId))
            {
                body["ZoneMappingId"] = request.ZoneMappingId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DescribeZoneMappings",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DescribeZoneMappingsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of zone mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeZoneMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeZoneMappingsResponse
        /// </returns>
        public DescribeZoneMappingsResponse DescribeZoneMappings(DescribeZoneMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DescribeZoneMappingsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of zone mappings.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DescribeZoneMappingsRequest
        /// </param>
        /// 
        /// <returns>
        /// DescribeZoneMappingsResponse
        /// </returns>
        public async Task<DescribeZoneMappingsResponse> DescribeZoneMappingsAsync(DescribeZoneMappingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DescribeZoneMappingsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stop replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableReplicationResponse
        /// </returns>
        public DisableReplicationResponse DisableReplicationWithOptions(DisableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableReplicationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stop replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableReplicationResponse
        /// </returns>
        public async Task<DisableReplicationResponse> DisableReplicationWithOptionsAsync(DisableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableReplicationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stop replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableReplicationResponse
        /// </returns>
        public DisableReplicationResponse DisableReplication(DisableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return DisableReplicationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stop replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableReplicationResponse
        /// </returns>
        public async Task<DisableReplicationResponse> DisableReplicationAsync(DisableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await DisableReplicationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableReplicationResponse
        /// </returns>
        public EnableReplicationResponse EnableReplicationWithOptions(EnableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrashConsistentPointPolicy))
            {
                query["CrashConsistentPointPolicy"] = request.CrashConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetwork))
            {
                query["ReplicationNetwork"] = request.ReplicationNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseEssd))
            {
                query["ReplicationUseEssd"] = request.ReplicationUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseSsd))
            {
                query["ReplicationUseSsd"] = request.ReplicationUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableReplicationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableReplicationResponse
        /// </returns>
        public async Task<EnableReplicationResponse> EnableReplicationWithOptionsAsync(EnableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrashConsistentPointPolicy))
            {
                query["CrashConsistentPointPolicy"] = request.CrashConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetwork))
            {
                query["ReplicationNetwork"] = request.ReplicationNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseEssd))
            {
                query["ReplicationUseEssd"] = request.ReplicationUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseSsd))
            {
                query["ReplicationUseSsd"] = request.ReplicationUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableReplicationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableReplicationResponse
        /// </returns>
        public EnableReplicationResponse EnableReplication(EnableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return EnableReplicationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableReplicationResponse
        /// </returns>
        public async Task<EnableReplicationResponse> EnableReplicationAsync(EnableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await EnableReplicationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FailbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailbackResponse
        /// </returns>
        public FailbackResponse FailbackWithOptions(FailbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInfrastructureId))
            {
                query["RecoveryInfrastructureId"] = request.RecoveryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Failback",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailbackResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FailbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FailbackResponse
        /// </returns>
        public async Task<FailbackResponse> FailbackWithOptionsAsync(FailbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInfrastructureId))
            {
                query["RecoveryInfrastructureId"] = request.RecoveryInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Failback",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<FailbackResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FailbackRequest
        /// </param>
        /// 
        /// <returns>
        /// FailbackResponse
        /// </returns>
        public FailbackResponse Failback(FailbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return FailbackWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FailbackRequest
        /// </param>
        /// 
        /// <returns>
        /// FailbackResponse
        /// </returns>
        public async Task<FailbackResponse> FailbackAsync(FailbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await FailbackWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a forced failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ForcedFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ForcedFailoverResponse
        /// </returns>
        public ForcedFailoverResponse ForcedFailoverWithOptions(ForcedFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ForcedFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ForcedFailoverResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a forced failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ForcedFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ForcedFailoverResponse
        /// </returns>
        public async Task<ForcedFailoverResponse> ForcedFailoverWithOptionsAsync(ForcedFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ForcedFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ForcedFailoverResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a forced failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ForcedFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// ForcedFailoverResponse
        /// </returns>
        public ForcedFailoverResponse ForcedFailover(ForcedFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ForcedFailoverWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a forced failover.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ForcedFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// ForcedFailoverResponse
        /// </returns>
        public async Task<ForcedFailoverResponse> ForcedFailoverAsync(ForcedFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ForcedFailoverWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Add servers to protection.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RegisterServersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterServersResponse
        /// </returns>
        public RegisterServersResponse RegisterServersWithOptions(RegisterServersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentPort))
            {
                query["AgentPort"] = request.AgentPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerInstancesInfo))
            {
                query["ServerInstancesInfo"] = request.ServerInstancesInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterServers",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterServersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Add servers to protection.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RegisterServersRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterServersResponse
        /// </returns>
        public async Task<RegisterServersResponse> RegisterServersWithOptionsAsync(RegisterServersRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentPort))
            {
                query["AgentPort"] = request.AgentPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerInstancesInfo))
            {
                query["ServerInstancesInfo"] = request.ServerInstancesInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                query["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterServers",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterServersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Add servers to protection.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RegisterServersRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterServersResponse
        /// </returns>
        public RegisterServersResponse RegisterServers(RegisterServersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RegisterServersWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Add servers to protection.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RegisterServersRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterServersResponse
        /// </returns>
        public async Task<RegisterServersResponse> RegisterServersAsync(RegisterServersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RegisterServersWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes protected instances from a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveProtectionEntitiesFromGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveProtectionEntitiesFromGroupResponse
        /// </returns>
        public RemoveProtectionEntitiesFromGroupResponse RemoveProtectionEntitiesFromGroupWithOptions(RemoveProtectionEntitiesFromGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletionProtection))
            {
                body["DeletionProtection"] = request.DeletionProtection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityIds))
            {
                body["EntityIds"] = request.EntityIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveProtectionEntitiesFromGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveProtectionEntitiesFromGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes protected instances from a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveProtectionEntitiesFromGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveProtectionEntitiesFromGroupResponse
        /// </returns>
        public async Task<RemoveProtectionEntitiesFromGroupResponse> RemoveProtectionEntitiesFromGroupWithOptionsAsync(RemoveProtectionEntitiesFromGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeletionProtection))
            {
                body["DeletionProtection"] = request.DeletionProtection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EntityIds))
            {
                body["EntityIds"] = request.EntityIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveProtectionEntitiesFromGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveProtectionEntitiesFromGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes protected instances from a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveProtectionEntitiesFromGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveProtectionEntitiesFromGroupResponse
        /// </returns>
        public RemoveProtectionEntitiesFromGroupResponse RemoveProtectionEntitiesFromGroup(RemoveProtectionEntitiesFromGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RemoveProtectionEntitiesFromGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes protected instances from a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveProtectionEntitiesFromGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveProtectionEntitiesFromGroupResponse
        /// </returns>
        public async Task<RemoveProtectionEntitiesFromGroupResponse> RemoveProtectionEntitiesFromGroupAsync(RemoveProtectionEntitiesFromGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RemoveProtectionEntitiesFromGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedDisableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedDisableReplicationResponse
        /// </returns>
        public ReversedDisableReplicationResponse ReversedDisableReplicationWithOptions(ReversedDisableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedDisableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedDisableReplicationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedDisableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedDisableReplicationResponse
        /// </returns>
        public async Task<ReversedDisableReplicationResponse> ReversedDisableReplicationWithOptionsAsync(ReversedDisableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedDisableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedDisableReplicationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedDisableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedDisableReplicationResponse
        /// </returns>
        public ReversedDisableReplicationResponse ReversedDisableReplication(ReversedDisableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReversedDisableReplicationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedDisableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedDisableReplicationResponse
        /// </returns>
        public async Task<ReversedDisableReplicationResponse> ReversedDisableReplicationAsync(ReversedDisableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReversedDisableReplicationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Start reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedEnableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedEnableReplicationResponse
        /// </returns>
        public ReversedEnableReplicationResponse ReversedEnableReplicationWithOptions(ReversedEnableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppConsistentPointPolicy))
            {
                query["AppConsistentPointPolicy"] = request.AppConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrashConsistentPointPolicy))
            {
                query["CrashConsistentPointPolicy"] = request.CrashConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationComputeResource))
            {
                query["ReplicationComputeResource"] = request.ReplicationComputeResource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationDatastore))
            {
                query["ReplicationDatastore"] = request.ReplicationDatastore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationDns))
            {
                query["ReplicationDns"] = request.ReplicationDns;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationGateway))
            {
                query["ReplicationGateway"] = request.ReplicationGateway;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationInfrastructureId))
            {
                query["ReplicationInfrastructureId"] = request.ReplicationInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationIpAddress))
            {
                query["ReplicationIpAddress"] = request.ReplicationIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationLocation))
            {
                query["ReplicationLocation"] = request.ReplicationLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetMask))
            {
                query["ReplicationNetMask"] = request.ReplicationNetMask;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetwork))
            {
                query["ReplicationNetwork"] = request.ReplicationNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseDhcp))
            {
                query["ReplicationUseDhcp"] = request.ReplicationUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseOriginalInstance))
            {
                query["ReplicationUseOriginalInstance"] = request.ReplicationUseOriginalInstance;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShadowInstanceType))
            {
                query["ShadowInstanceType"] = request.ShadowInstanceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedEnableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedEnableReplicationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Start reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedEnableReplicationRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedEnableReplicationResponse
        /// </returns>
        public async Task<ReversedEnableReplicationResponse> ReversedEnableReplicationWithOptionsAsync(ReversedEnableReplicationRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppConsistentPointPolicy))
            {
                query["AppConsistentPointPolicy"] = request.AppConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CrashConsistentPointPolicy))
            {
                query["CrashConsistentPointPolicy"] = request.CrashConsistentPointPolicy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationComputeResource))
            {
                query["ReplicationComputeResource"] = request.ReplicationComputeResource;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationDatastore))
            {
                query["ReplicationDatastore"] = request.ReplicationDatastore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationDns))
            {
                query["ReplicationDns"] = request.ReplicationDns;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationGateway))
            {
                query["ReplicationGateway"] = request.ReplicationGateway;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationInfrastructureId))
            {
                query["ReplicationInfrastructureId"] = request.ReplicationInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationIpAddress))
            {
                query["ReplicationIpAddress"] = request.ReplicationIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationLocation))
            {
                query["ReplicationLocation"] = request.ReplicationLocation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetMask))
            {
                query["ReplicationNetMask"] = request.ReplicationNetMask;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationNetwork))
            {
                query["ReplicationNetwork"] = request.ReplicationNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseDhcp))
            {
                query["ReplicationUseDhcp"] = request.ReplicationUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicationUseOriginalInstance))
            {
                query["ReplicationUseOriginalInstance"] = request.ReplicationUseOriginalInstance;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ShadowInstanceType))
            {
                query["ShadowInstanceType"] = request.ShadowInstanceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedEnableReplication",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedEnableReplicationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Start reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedEnableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedEnableReplicationResponse
        /// </returns>
        public ReversedEnableReplicationResponse ReversedEnableReplication(ReversedEnableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReversedEnableReplicationWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Start reverse replication.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedEnableReplicationRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedEnableReplicationResponse
        /// </returns>
        public async Task<ReversedEnableReplicationResponse> ReversedEnableReplicationAsync(ReversedEnableReplicationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReversedEnableReplicationWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse-registers a protected instance. This operation registers a protected instance that has completed a failover from the destination site back to the source site to prepare for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedRegisterServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedRegisterServerResponse
        /// </returns>
        public ReversedRegisterServerResponse ReversedRegisterServerWithOptions(ReversedRegisterServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentVersion))
            {
                query["AgentVersion"] = request.AgentVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BootMode))
            {
                query["BootMode"] = request.BootMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Cpu))
            {
                query["Cpu"] = request.Cpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Disks))
            {
                query["Disks"] = request.Disks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Hostname))
            {
                query["Hostname"] = request.Hostname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IpAddress))
            {
                query["IpAddress"] = request.IpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memory))
            {
                query["Memory"] = request.Memory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OsDetail))
            {
                query["OsDetail"] = request.OsDetail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OsType))
            {
                query["OsType"] = request.OsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserUid))
            {
                query["UserUid"] = request.UserUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Volumes))
            {
                query["Volumes"] = request.Volumes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedRegisterServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedRegisterServerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse-registers a protected instance. This operation registers a protected instance that has completed a failover from the destination site back to the source site to prepare for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedRegisterServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReversedRegisterServerResponse
        /// </returns>
        public async Task<ReversedRegisterServerResponse> ReversedRegisterServerWithOptionsAsync(ReversedRegisterServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentVersion))
            {
                query["AgentVersion"] = request.AgentVersion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BootMode))
            {
                query["BootMode"] = request.BootMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Cpu))
            {
                query["Cpu"] = request.Cpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Disks))
            {
                query["Disks"] = request.Disks;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GatewayId))
            {
                query["GatewayId"] = request.GatewayId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Hostname))
            {
                query["Hostname"] = request.Hostname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IpAddress))
            {
                query["IpAddress"] = request.IpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Memory))
            {
                query["Memory"] = request.Memory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OsDetail))
            {
                query["OsDetail"] = request.OsDetail;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OsType))
            {
                query["OsType"] = request.OsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserUid))
            {
                query["UserUid"] = request.UserUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Volumes))
            {
                query["Volumes"] = request.Volumes;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReversedRegisterServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ReversedRegisterServerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse-registers a protected instance. This operation registers a protected instance that has completed a failover from the destination site back to the source site to prepare for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedRegisterServerRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedRegisterServerResponse
        /// </returns>
        public ReversedRegisterServerResponse ReversedRegisterServer(ReversedRegisterServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ReversedRegisterServerWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse-registers a protected instance. This operation registers a protected instance that has completed a failover from the destination site back to the source site to prepare for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ReversedRegisterServerRequest
        /// </param>
        /// 
        /// <returns>
        /// ReversedRegisterServerResponse
        /// </returns>
        public async Task<ReversedRegisterServerResponse> ReversedRegisterServerAsync(ReversedRegisterServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ReversedRegisterServerWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up the disaster recovery drills environment.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestCleanupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TestCleanupResponse
        /// </returns>
        public TestCleanupResponse TestCleanupWithOptions(TestCleanupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TestCleanup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TestCleanupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up the disaster recovery drills environment.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestCleanupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TestCleanupResponse
        /// </returns>
        public async Task<TestCleanupResponse> TestCleanupWithOptionsAsync(TestCleanupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TestCleanup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TestCleanupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up the disaster recovery drills environment.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestCleanupRequest
        /// </param>
        /// 
        /// <returns>
        /// TestCleanupResponse
        /// </returns>
        public TestCleanupResponse TestCleanup(TestCleanupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return TestCleanupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Cleans up the disaster recovery drills environment.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestCleanupRequest
        /// </param>
        /// 
        /// <returns>
        /// TestCleanupResponse
        /// </returns>
        public async Task<TestCleanupResponse> TestCleanupAsync(TestCleanupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await TestCleanupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a disaster recovery drill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TestFailoverResponse
        /// </returns>
        public TestFailoverResponse TestFailoverWithOptions(TestFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TestFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TestFailoverResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a disaster recovery drill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestFailoverRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TestFailoverResponse
        /// </returns>
        public async Task<TestFailoverResponse> TestFailoverWithOptionsAsync(TestFailoverRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EipAddressId))
            {
                query["EipAddressId"] = request.EipAddressId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryCpu))
            {
                query["RecoveryCpu"] = request.RecoveryCpu;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryEssdPerformanceLevel))
            {
                query["RecoveryEssdPerformanceLevel"] = request.RecoveryEssdPerformanceLevel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceName))
            {
                query["RecoveryInstanceName"] = request.RecoveryInstanceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryInstanceType))
            {
                query["RecoveryInstanceType"] = request.RecoveryInstanceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryIpAddress))
            {
                query["RecoveryIpAddress"] = request.RecoveryIpAddress;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryMemory))
            {
                query["RecoveryMemory"] = request.RecoveryMemory;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryNetwork))
            {
                query["RecoveryNetwork"] = request.RecoveryNetwork;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointId))
            {
                query["RecoveryPointId"] = request.RecoveryPointId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPointTime))
            {
                query["RecoveryPointTime"] = request.RecoveryPointTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptContent))
            {
                query["RecoveryPostScriptContent"] = request.RecoveryPostScriptContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPostScriptType))
            {
                query["RecoveryPostScriptType"] = request.RecoveryPostScriptType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryReserveIp))
            {
                query["RecoveryReserveIp"] = request.RecoveryReserveIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseDhcp))
            {
                query["RecoveryUseDhcp"] = request.RecoveryUseDhcp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseEssd))
            {
                query["RecoveryUseEssd"] = request.RecoveryUseEssd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryUseSsd))
            {
                query["RecoveryUseSsd"] = request.RecoveryUseSsd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TestFailover",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TestFailoverResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a disaster recovery drill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// TestFailoverResponse
        /// </returns>
        public TestFailoverResponse TestFailover(TestFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return TestFailoverWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a disaster recovery drill.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TestFailoverRequest
        /// </param>
        /// 
        /// <returns>
        /// TestFailoverResponse
        /// </returns>
        public async Task<TestFailoverResponse> TestFailoverAsync(TestFailoverRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await TestFailoverWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse register the instance that completed failover. This operation registers the instance from the destination site back to the source site to prepare the system for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerReversedRegisterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerReversedRegisterResponse
        /// </returns>
        public TriggerReversedRegisterResponse TriggerReversedRegisterWithOptions(TriggerReversedRegisterRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerReversedRegister",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerReversedRegisterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse register the instance that completed failover. This operation registers the instance from the destination site back to the source site to prepare the system for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerReversedRegisterRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerReversedRegisterResponse
        /// </returns>
        public async Task<TriggerReversedRegisterResponse> TriggerReversedRegisterWithOptionsAsync(TriggerReversedRegisterRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerReversedRegister",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerReversedRegisterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse register the instance that completed failover. This operation registers the instance from the destination site back to the source site to prepare the system for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerReversedRegisterRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerReversedRegisterResponse
        /// </returns>
        public TriggerReversedRegisterResponse TriggerReversedRegister(TriggerReversedRegisterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return TriggerReversedRegisterWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Reverse register the instance that completed failover. This operation registers the instance from the destination site back to the source site to prepare the system for reverse replication and failback.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// TriggerReversedRegisterRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerReversedRegisterResponse
        /// </returns>
        public async Task<TriggerReversedRegisterResponse> TriggerReversedRegisterAsync(TriggerReversedRegisterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await TriggerReversedRegisterWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a protected server from the backup service.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnregisterServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnregisterServerResponse
        /// </returns>
        public UnregisterServerResponse UnregisterServerWithOptions(UnregisterServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UnregisterServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnregisterServerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a protected server from the backup service.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnregisterServerRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnregisterServerResponse
        /// </returns>
        public async Task<UnregisterServerResponse> UnregisterServerWithOptionsAsync(UnregisterServerRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityToken))
            {
                query["SecurityToken"] = request.SecurityToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServerId))
            {
                query["ServerId"] = request.ServerId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UnregisterServer",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnregisterServerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a protected server from the backup service.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnregisterServerRequest
        /// </param>
        /// 
        /// <returns>
        /// UnregisterServerResponse
        /// </returns>
        public UnregisterServerResponse UnregisterServer(UnregisterServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UnregisterServerWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes a protected server from the backup service.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UnregisterServerRequest
        /// </param>
        /// 
        /// <returns>
        /// UnregisterServerResponse
        /// </returns>
        public async Task<UnregisterServerResponse> UnregisterServerAsync(UnregisterServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UnregisterServerWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDrSitePairResponse
        /// </returns>
        public UpdateDrSitePairResponse UpdateDrSitePairWithOptions(UpdateDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                body["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                body["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDrSitePairResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDrSitePairRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDrSitePairResponse
        /// </returns>
        public async Task<UpdateDrSitePairResponse> UpdateDrSitePairWithOptionsAsync(UpdateDrSitePairRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySiteName))
            {
                body["PrimarySiteName"] = request.PrimarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySiteName))
            {
                body["SecondarySiteName"] = request.SecondarySiteName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDrSitePair",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDrSitePairResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDrSitePairResponse
        /// </returns>
        public UpdateDrSitePairResponse UpdateDrSitePair(UpdateDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateDrSitePairWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the site pair information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDrSitePairRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDrSitePairResponse
        /// </returns>
        public async Task<UpdateDrSitePairResponse> UpdateDrSitePairAsync(UpdateDrSitePairRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateDrSitePairWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateNetworkMappingResponse
        /// </returns>
        public UpdateNetworkMappingResponse UpdateNetworkMappingWithOptions(UpdateNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrInfrastructureId))
            {
                body["DrInfrastructureId"] = request.DrInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryNetworkId))
            {
                body["PrimaryNetworkId"] = request.PrimaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductInfrastructureId))
            {
                body["ProductInfrastructureId"] = request.ProductInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryNetworkId))
            {
                body["SecondaryNetworkId"] = request.SecondaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateNetworkMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateNetworkMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateNetworkMappingResponse
        /// </returns>
        public async Task<UpdateNetworkMappingResponse> UpdateNetworkMappingWithOptionsAsync(UpdateNetworkMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrInfrastructureId))
            {
                body["DrInfrastructureId"] = request.DrInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NetworkMappingId))
            {
                body["NetworkMappingId"] = request.NetworkMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryNetworkId))
            {
                body["PrimaryNetworkId"] = request.PrimaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductInfrastructureId))
            {
                body["ProductInfrastructureId"] = request.ProductInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondaryNetworkId))
            {
                body["SecondaryNetworkId"] = request.SecondaryNetworkId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateNetworkMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateNetworkMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateNetworkMappingResponse
        /// </returns>
        public UpdateNetworkMappingResponse UpdateNetworkMapping(UpdateNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateNetworkMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a network mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateNetworkMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateNetworkMappingResponse
        /// </returns>
        public async Task<UpdateNetworkMappingResponse> UpdateNetworkMappingAsync(UpdateNetworkMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateNetworkMappingWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProtectionGroupResponse
        /// </returns>
        public UpdateProtectionGroupResponse UpdateProtectionGroupWithOptions(UpdateProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrStorageSetId))
            {
                body["DrStorageSetId"] = request.DrStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductStorageSetId))
            {
                body["ProductStorageSetId"] = request.ProductStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaBandwidth))
            {
                body["ReplicaBandwidth"] = request.ReplicaBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Rpo))
            {
                body["Rpo"] = request.Rpo;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProtectionGroupResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProtectionGroupRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProtectionGroupResponse
        /// </returns>
        public async Task<UpdateProtectionGroupResponse> UpdateProtectionGroupWithOptionsAsync(UpdateProtectionGroupRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrStorageSetId))
            {
                body["DrStorageSetId"] = request.DrStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductStorageSetId))
            {
                body["ProductStorageSetId"] = request.ProductStorageSetId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReplicaBandwidth))
            {
                body["ReplicaBandwidth"] = request.ReplicaBandwidth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Rpo))
            {
                body["Rpo"] = request.Rpo;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProtectionGroup",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProtectionGroupResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProtectionGroupResponse
        /// </returns>
        public UpdateProtectionGroupResponse UpdateProtectionGroup(UpdateProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateProtectionGroupWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a protection group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProtectionGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProtectionGroupResponse
        /// </returns>
        public async Task<UpdateProtectionGroupResponse> UpdateProtectionGroupAsync(UpdateProtectionGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateProtectionGroupWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the content of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateRecoveryPlanResponse
        /// </returns>
        public UpdateRecoveryPlanResponse UpdateRecoveryPlanWithOptions(UpdateRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateRecoveryPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the content of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateRecoveryPlanRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateRecoveryPlanResponse
        /// </returns>
        public async Task<UpdateRecoveryPlanResponse> UpdateRecoveryPlanWithOptionsAsync(UpdateRecoveryPlanRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Content))
            {
                query["Content"] = request.Content;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecoveryPlanId))
            {
                query["RecoveryPlanId"] = request.RecoveryPlanId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateRecoveryPlan",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateRecoveryPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the content of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateRecoveryPlanResponse
        /// </returns>
        public UpdateRecoveryPlanResponse UpdateRecoveryPlan(UpdateRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateRecoveryPlanWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the content of a recovery plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateRecoveryPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateRecoveryPlanResponse
        /// </returns>
        public async Task<UpdateRecoveryPlanResponse> UpdateRecoveryPlanAsync(UpdateRecoveryPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateRecoveryPlanWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSecurityGroupMappingResponse
        /// </returns>
        public UpdateSecurityGroupMappingResponse UpdateSecurityGroupMappingWithOptions(UpdateSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateSecurityGroup))
            {
                body["AutoCreateSecurityGroup"] = request.AutoCreateSecurityGroup;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoSyncRule))
            {
                body["AutoSyncRule"] = request.AutoSyncRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateSecurityGroupName))
            {
                body["CreateSecurityGroupName"] = request.CreateSecurityGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrInfrastructureId))
            {
                body["DrInfrastructureId"] = request.DrInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySecurityGroupId))
            {
                body["PrimarySecurityGroupId"] = request.PrimarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductInfrastructureId))
            {
                body["ProductInfrastructureId"] = request.ProductInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySecurityGroupId))
            {
                body["SecondarySecurityGroupId"] = request.SecondarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSecurityGroupMappingResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSecurityGroupMappingRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSecurityGroupMappingResponse
        /// </returns>
        public async Task<UpdateSecurityGroupMappingResponse> UpdateSecurityGroupMappingWithOptionsAsync(UpdateSecurityGroupMappingRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoCreateSecurityGroup))
            {
                body["AutoCreateSecurityGroup"] = request.AutoCreateSecurityGroup;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AutoSyncRule))
            {
                body["AutoSyncRule"] = request.AutoSyncRule;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreateSecurityGroupName))
            {
                body["CreateSecurityGroupName"] = request.CreateSecurityGroupName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DrInfrastructureId))
            {
                body["DrInfrastructureId"] = request.DrInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimarySecurityGroupId))
            {
                body["PrimarySecurityGroupId"] = request.PrimarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductInfrastructureId))
            {
                body["ProductInfrastructureId"] = request.ProductInfrastructureId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecondarySecurityGroupId))
            {
                body["SecondarySecurityGroupId"] = request.SecondarySecurityGroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SecurityGroupMappingId))
            {
                body["SecurityGroupMappingId"] = request.SecurityGroupMappingId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SitePairId))
            {
                body["SitePairId"] = request.SitePairId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SiteScopeType))
            {
                body["SiteScopeType"] = request.SiteScopeType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSecurityGroupMapping",
                Version = "2017-09-25",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSecurityGroupMappingResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSecurityGroupMappingResponse
        /// </returns>
        public UpdateSecurityGroupMappingResponse UpdateSecurityGroupMapping(UpdateSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UpdateSecurityGroupMappingWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the security group mapping.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSecurityGroupMappingRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSecurityGroupMappingResponse
        /// </returns>
        public async Task<UpdateSecurityGroupMappingResponse> UpdateSecurityGroupMappingAsync(UpdateSecurityGroupMappingRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UpdateSecurityGroupMappingWithOptionsAsync(request, runtime);
        }

    }
}
