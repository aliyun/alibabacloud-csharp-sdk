// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.ModelStudio20260210.Models;

namespace AlibabaCloud.SDK.ModelStudio20260210
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            string uaInitialEndpoint_ = this._endpoint;
            this._productId = "ModelStudio";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("modelstudio", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Creates an account and directly adds a member.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddOrganizationMemberResponse
        /// </returns>
        public AddOrganizationMemberResponse AddOrganizationMemberWithOptions(AddOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountName))
            {
                query["AccountName"] = request.AccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrgRoleCode))
            {
                query["OrgRoleCode"] = request.OrgRoleCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecType))
            {
                query["SpecType"] = request.SpecType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-additions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddOrganizationMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account and directly adds a member.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddOrganizationMemberResponse
        /// </returns>
        public async Task<AddOrganizationMemberResponse> AddOrganizationMemberWithOptionsAsync(AddOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountName))
            {
                query["AccountName"] = request.AccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrgRoleCode))
            {
                query["OrgRoleCode"] = request.OrgRoleCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecType))
            {
                query["SpecType"] = request.SpecType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-additions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<AddOrganizationMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account and directly adds a member.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// AddOrganizationMemberResponse
        /// </returns>
        public AddOrganizationMemberResponse AddOrganizationMember(AddOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return AddOrganizationMemberWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account and directly adds a member.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// AddOrganizationMemberResponse
        /// </returns>
        public async Task<AddOrganizationMemberResponse> AddOrganizationMemberAsync(AddOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await AddOrganizationMemberWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Assigns seats to member accounts in batches.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchAssignSeatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchAssignSeatsResponse
        /// </returns>
        public BatchAssignSeatsResponse BatchAssignSeatsWithOptions(BatchAssignSeatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatType))
            {
                query["SeatType"] = request.SeatType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchAssignSeats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-assignments",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchAssignSeatsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Assigns seats to member accounts in batches.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchAssignSeatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchAssignSeatsResponse
        /// </returns>
        public async Task<BatchAssignSeatsResponse> BatchAssignSeatsWithOptionsAsync(BatchAssignSeatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatType))
            {
                query["SeatType"] = request.SeatType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchAssignSeats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-assignments",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchAssignSeatsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Assigns seats to member accounts in batches.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchAssignSeatsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchAssignSeatsResponse
        /// </returns>
        public BatchAssignSeatsResponse BatchAssignSeats(BatchAssignSeatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return BatchAssignSeatsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Assigns seats to member accounts in batches.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchAssignSeatsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchAssignSeatsResponse
        /// </returns>
        public async Task<BatchAssignSeatsResponse> BatchAssignSeatsAsync(BatchAssignSeatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await BatchAssignSeatsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes member-level seats in bulk.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// BatchRevokeSeatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchRevokeSeatsResponse
        /// </returns>
        public BatchRevokeSeatsResponse BatchRevokeSeatsWithOptions(BatchRevokeSeatsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            BatchRevokeSeatsShrinkRequest request = new BatchRevokeSeatsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Items))
            {
                request.ItemsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Items, "Items", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ItemsShrink))
            {
                query["Items"] = request.ItemsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchRevokeSeats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-revocations",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchRevokeSeatsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes member-level seats in bulk.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// BatchRevokeSeatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BatchRevokeSeatsResponse
        /// </returns>
        public async Task<BatchRevokeSeatsResponse> BatchRevokeSeatsWithOptionsAsync(BatchRevokeSeatsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            BatchRevokeSeatsShrinkRequest request = new BatchRevokeSeatsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Items))
            {
                request.ItemsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Items, "Items", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ItemsShrink))
            {
                query["Items"] = request.ItemsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BatchRevokeSeats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-revocations",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<BatchRevokeSeatsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes member-level seats in bulk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchRevokeSeatsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchRevokeSeatsResponse
        /// </returns>
        public BatchRevokeSeatsResponse BatchRevokeSeats(BatchRevokeSeatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return BatchRevokeSeatsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes member-level seats in bulk.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// BatchRevokeSeatsRequest
        /// </param>
        /// 
        /// <returns>
        /// BatchRevokeSeatsResponse
        /// </returns>
        public async Task<BatchRevokeSeatsResponse> BatchRevokeSeatsAsync(BatchRevokeSeatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await BatchRevokeSeatsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key as an authentication credential before you use large models or applications in Alibaba Cloud Model Studio.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateApiKeyResponse
        /// </returns>
        public CreateApiKeyResponse CreateApiKeyWithOptions(CreateApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Auth))
            {
                body["auth"] = request.Auth;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key as an authentication credential before you use large models or applications in Alibaba Cloud Model Studio.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateApiKeyResponse
        /// </returns>
        public async Task<CreateApiKeyResponse> CreateApiKeyWithOptionsAsync(CreateApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Auth))
            {
                body["auth"] = request.Auth;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key as an authentication credential before you use large models or applications in Alibaba Cloud Model Studio.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateApiKeyResponse
        /// </returns>
        public CreateApiKeyResponse CreateApiKey(CreateApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateApiKeyWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an API key as an authentication credential before you use large models or applications in Alibaba Cloud Model Studio.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateApiKeyResponse
        /// </returns>
        public async Task<CreateApiKeyResponse> CreateApiKeyAsync(CreateApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateApiKeyWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A user can have only one valid invitation link.
        /// If the user already has a valid invitation link, this operation returns the existing link.
        /// To create a new link, call the RevokeTokenPlanInviteLink operation to invalidate the current link.
        /// This operation returns only the generated token. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanInviteLinkResponse
        /// </returns>
        public CreateTokenPlanInviteLinkResponse CreateTokenPlanInviteLinkWithOptions(CreateTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireType))
            {
                query["ExpireType"] = request.ExpireType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SsoSource))
            {
                query["SsoSource"] = request.SsoSource;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTokenPlanInviteLinkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A user can have only one valid invitation link.
        /// If the user already has a valid invitation link, this operation returns the existing link.
        /// To create a new link, call the RevokeTokenPlanInviteLink operation to invalidate the current link.
        /// This operation returns only the generated token. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<CreateTokenPlanInviteLinkResponse> CreateTokenPlanInviteLinkWithOptionsAsync(CreateTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpireType))
            {
                query["ExpireType"] = request.ExpireType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SsoSource))
            {
                query["SsoSource"] = request.SsoSource;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/create",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTokenPlanInviteLinkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A user can have only one valid invitation link.
        /// If the user already has a valid invitation link, this operation returns the existing link.
        /// To create a new link, call the RevokeTokenPlanInviteLink operation to invalidate the current link.
        /// This operation returns only the generated token. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanInviteLinkResponse
        /// </returns>
        public CreateTokenPlanInviteLinkResponse CreateTokenPlanInviteLink(CreateTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateTokenPlanInviteLinkWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>A user can have only one valid invitation link.
        /// If the user already has a valid invitation link, this operation returns the existing link.
        /// To create a new link, call the RevokeTokenPlanInviteLink operation to invalidate the current link.
        /// This operation returns only the generated token. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<CreateTokenPlanInviteLinkResponse> CreateTokenPlanInviteLinkAsync(CreateTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateTokenPlanInviteLinkWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a UAC API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateTokenPlanKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanKeyResponse
        /// </returns>
        public CreateTokenPlanKeyResponse CreateTokenPlanKeyWithOptions(CreateTokenPlanKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountId))
            {
                query["AccountId"] = request.AccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTokenPlanKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/api-keys",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTokenPlanKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a UAC API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateTokenPlanKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanKeyResponse
        /// </returns>
        public async Task<CreateTokenPlanKeyResponse> CreateTokenPlanKeyWithOptionsAsync(CreateTokenPlanKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountId))
            {
                query["AccountId"] = request.AccountId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateTokenPlanKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/api-keys",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateTokenPlanKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a UAC API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateTokenPlanKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanKeyResponse
        /// </returns>
        public CreateTokenPlanKeyResponse CreateTokenPlanKey(CreateTokenPlanKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateTokenPlanKeyWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a UAC API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateTokenPlanKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateTokenPlanKeyResponse
        /// </returns>
        public async Task<CreateTokenPlanKeyResponse> CreateTokenPlanKeyAsync(CreateTokenPlanKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateTokenPlanKeyWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public CreateWorkspaceResponse CreateWorkspaceWithOptions(CreateWorkspaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceSite))
            {
                query["serviceSite"] = request.ServiceSite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceName))
            {
                query["workspaceName"] = request.WorkspaceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWorkspaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateWorkspaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateWorkspaceResponse
        /// </returns>
        public async Task<CreateWorkspaceResponse> CreateWorkspaceWithOptionsAsync(CreateWorkspaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceSite))
            {
                query["serviceSite"] = request.ServiceSite;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceName))
            {
                query["workspaceName"] = request.WorkspaceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateWorkspace",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateWorkspaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a workspace.</para>
        /// </summary>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateWorkspaceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a workspace.</para>
        /// </summary>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateWorkspaceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an authentication API key.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteApiKeyResponse
        /// </returns>
        public DeleteApiKeyResponse DeleteApiKeyWithOptions(string apiKeyId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an authentication API key.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteApiKeyResponse
        /// </returns>
        public async Task<DeleteApiKeyResponse> DeleteApiKeyWithOptionsAsync(string apiKeyId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an authentication API key.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteApiKeyResponse
        /// </returns>
        public DeleteApiKeyResponse DeleteApiKey(string apiKeyId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteApiKeyWithOptions(apiKeyId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an authentication API key.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteApiKeyResponse
        /// </returns>
        public async Task<DeleteApiKeyResponse> DeleteApiKeyAsync(string apiKeyId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteApiKeyWithOptionsAsync(apiKeyId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can delete a workspace only if it meets the following conditional requirements:</para>
        /// <ol>
        /// <item><description>The workspace is not the default workspace.</description></item>
        /// <item><description>The workspace is not used to purchase other services, such as AMB.</description></item>
        /// <item><description>The workspace is not granted to Resource Access Management (RAM) users or RAM roles in permission management.</description></item>
        /// <item><description>No resources exist in the workspace, such as API keys, model deployments, or knowledge bases.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteWorkspaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteWorkspaceResponse
        /// </returns>
        public DeleteWorkspaceResponse DeleteWorkspaceWithOptions(string workspaceId, DeleteWorkspaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteWorkspace",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(workspaceId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteWorkspaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can delete a workspace only if it meets the following conditional requirements:</para>
        /// <ol>
        /// <item><description>The workspace is not the default workspace.</description></item>
        /// <item><description>The workspace is not used to purchase other services, such as AMB.</description></item>
        /// <item><description>The workspace is not granted to Resource Access Management (RAM) users or RAM roles in permission management.</description></item>
        /// <item><description>No resources exist in the workspace, such as API keys, model deployments, or knowledge bases.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteWorkspaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteWorkspaceResponse
        /// </returns>
        public async Task<DeleteWorkspaceResponse> DeleteWorkspaceWithOptionsAsync(string workspaceId, DeleteWorkspaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteWorkspace",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(workspaceId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteWorkspaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can delete a workspace only if it meets the following conditional requirements:</para>
        /// <ol>
        /// <item><description>The workspace is not the default workspace.</description></item>
        /// <item><description>The workspace is not used to purchase other services, such as AMB.</description></item>
        /// <item><description>The workspace is not granted to Resource Access Management (RAM) users or RAM roles in permission management.</description></item>
        /// <item><description>No resources exist in the workspace, such as API keys, model deployments, or knowledge bases.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteWorkspaceResponse
        /// </returns>
        public DeleteWorkspaceResponse DeleteWorkspace(string workspaceId, DeleteWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteWorkspaceWithOptions(workspaceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can delete a workspace only if it meets the following conditional requirements:</para>
        /// <ol>
        /// <item><description>The workspace is not the default workspace.</description></item>
        /// <item><description>The workspace is not used to purchase other services, such as AMB.</description></item>
        /// <item><description>The workspace is not granted to Resource Access Management (RAM) users or RAM roles in permission management.</description></item>
        /// <item><description>No resources exist in the workspace, such as API keys, model deployments, or knowledge bases.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteWorkspaceRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteWorkspaceResponse
        /// </returns>
        public async Task<DeleteWorkspaceResponse> DeleteWorkspaceAsync(string workspaceId, DeleteWorkspaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteWorkspaceWithOptionsAsync(workspaceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot disable an API key repeatedly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableApiKeyResponse
        /// </returns>
        public DisableApiKeyResponse DisableApiKeyWithOptions(string apiKeyId, DisableApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/disable",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot disable an API key repeatedly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableApiKeyResponse
        /// </returns>
        public async Task<DisableApiKeyResponse> DisableApiKeyWithOptionsAsync(string apiKeyId, DisableApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/disable",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot disable an API key repeatedly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableApiKeyResponse
        /// </returns>
        public DisableApiKeyResponse DisableApiKey(string apiKeyId, DisableApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DisableApiKeyWithOptions(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot disable an API key repeatedly.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableApiKeyResponse
        /// </returns>
        public async Task<DisableApiKeyResponse> DisableApiKeyAsync(string apiKeyId, DisableApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DisableApiKeyWithOptionsAsync(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// <h3>Before you begin</h3>
        /// <para>The identity used to invoke the operation must have access permissions to the target workspace. Before the shutdown of audit logs, you must first perform a shutdown of inference logs for the same workspace.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, only <c>resourceType=model</c> and <c>resourceId=all</c> are supported.</description></item>
        /// <item><description>If both audit logs and inference logs are enabled, invoke this operation with <c>telemetryType=InferenceLog</c> first, and then invoke it with <c>telemetryType=AuditLog</c>.</description></item>
        /// <item><description>Repeated invocations with the same configuration after shutdown do not update the configuration again. However, concurrent changes may still return a fault indicating that status changes are too frequent.</description></item>
        /// <item><description>This operation performs a shutdown of the log delivery configuration. The retention of historical logs is managed by the data retention policy in Simple Log Service.</description></item>
        /// <item><description>After a successful invocation, you can query the configuration by using <c>GetTelemetrySettings</c>. To re-enable the configuration, invoke <c>EnableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableTelemetryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableTelemetryResponse
        /// </returns>
        public DisableTelemetryResponse DisableTelemetryWithOptions(DisableTelemetryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableTelemetry",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings/disable",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableTelemetryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// <h3>Before you begin</h3>
        /// <para>The identity used to invoke the operation must have access permissions to the target workspace. Before the shutdown of audit logs, you must first perform a shutdown of inference logs for the same workspace.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, only <c>resourceType=model</c> and <c>resourceId=all</c> are supported.</description></item>
        /// <item><description>If both audit logs and inference logs are enabled, invoke this operation with <c>telemetryType=InferenceLog</c> first, and then invoke it with <c>telemetryType=AuditLog</c>.</description></item>
        /// <item><description>Repeated invocations with the same configuration after shutdown do not update the configuration again. However, concurrent changes may still return a fault indicating that status changes are too frequent.</description></item>
        /// <item><description>This operation performs a shutdown of the log delivery configuration. The retention of historical logs is managed by the data retention policy in Simple Log Service.</description></item>
        /// <item><description>After a successful invocation, you can query the configuration by using <c>GetTelemetrySettings</c>. To re-enable the configuration, invoke <c>EnableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableTelemetryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableTelemetryResponse
        /// </returns>
        public async Task<DisableTelemetryResponse> DisableTelemetryWithOptionsAsync(DisableTelemetryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableTelemetry",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings/disable",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DisableTelemetryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// <h3>Before you begin</h3>
        /// <para>The identity used to invoke the operation must have access permissions to the target workspace. Before the shutdown of audit logs, you must first perform a shutdown of inference logs for the same workspace.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, only <c>resourceType=model</c> and <c>resourceId=all</c> are supported.</description></item>
        /// <item><description>If both audit logs and inference logs are enabled, invoke this operation with <c>telemetryType=InferenceLog</c> first, and then invoke it with <c>telemetryType=AuditLog</c>.</description></item>
        /// <item><description>Repeated invocations with the same configuration after shutdown do not update the configuration again. However, concurrent changes may still return a fault indicating that status changes are too frequent.</description></item>
        /// <item><description>This operation performs a shutdown of the log delivery configuration. The retention of historical logs is managed by the data retention policy in Simple Log Service.</description></item>
        /// <item><description>After a successful invocation, you can query the configuration by using <c>GetTelemetrySettings</c>. To re-enable the configuration, invoke <c>EnableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableTelemetryRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableTelemetryResponse
        /// </returns>
        public DisableTelemetryResponse DisableTelemetry(DisableTelemetryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DisableTelemetryWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation performs a shutdown of log delivery of audit logs or inference logs for all models in a specified workspace.</para>
        /// <h3>Before you begin</h3>
        /// <para>The identity used to invoke the operation must have access permissions to the target workspace. Before the shutdown of audit logs, you must first perform a shutdown of inference logs for the same workspace.</para>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, only <c>resourceType=model</c> and <c>resourceId=all</c> are supported.</description></item>
        /// <item><description>If both audit logs and inference logs are enabled, invoke this operation with <c>telemetryType=InferenceLog</c> first, and then invoke it with <c>telemetryType=AuditLog</c>.</description></item>
        /// <item><description>Repeated invocations with the same configuration after shutdown do not update the configuration again. However, concurrent changes may still return a fault indicating that status changes are too frequent.</description></item>
        /// <item><description>This operation performs a shutdown of the log delivery configuration. The retention of historical logs is managed by the data retention policy in Simple Log Service.</description></item>
        /// <item><description>After a successful invocation, you can query the configuration by using <c>GetTelemetrySettings</c>. To re-enable the configuration, invoke <c>EnableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// DisableTelemetryRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableTelemetryResponse
        /// </returns>
        public async Task<DisableTelemetryResponse> DisableTelemetryAsync(DisableTelemetryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DisableTelemetryWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot enable an API key multiple times.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableApiKeyResponse
        /// </returns>
        public EnableApiKeyResponse EnableApiKeyWithOptions(string apiKeyId, EnableApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/enable",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot enable an API key multiple times.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableApiKeyResponse
        /// </returns>
        public async Task<EnableApiKeyResponse> EnableApiKeyWithOptionsAsync(string apiKeyId, EnableApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/enable",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot enable an API key multiple times.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableApiKeyResponse
        /// </returns>
        public EnableApiKeyResponse EnableApiKey(string apiKeyId, EnableApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return EnableApiKeyWithOptions(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You cannot enable an API key multiple times.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableApiKeyResponse
        /// </returns>
        public async Task<EnableApiKeyResponse> EnableApiKeyAsync(string apiKeyId, EnableApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await EnableApiKeyWithOptionsAsync(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables audit or inference log delivery for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service before you invoke this operation.</em>*
        /// This operation enables model log telemetry for a specified workspace and configures log delivery to a log storage instance after initialization.
        /// The following telemetry types are supported:</para>
        /// <list type="bullet">
        /// <item><description><b>Model audit logs</b>: Records information such as the request identity, model name, duration, invocation status, and usage of model invocations.</description></item>
        /// <item><description><b>Model inference logs</b>: Records the input and output information of model invocations.</description></item>
        /// </list>
        /// <h3>Before you begin</h3>
        /// <ol>
        /// <item><description>Simple Log Service is activated, and the service-linked role for Simple Log Service is authorized.</description></item>
        /// <item><description>The caller has access permissions to the target workspace.</description></item>
        /// <item><description>You have called <c>InitTelemetryStoreInstance</c> to initialize the storage instance for the corresponding log type, and confirmed that <c>instanceStatus</c> is <c>Ready</c> by calling <c>GetTelemetryStoreInstance</c>.</description></item>
        /// <item><description>Before enabling inference logs, you must first enable audit logs for the same workspace.
        /// The mapping between the log types of this operation and the storage instance operations is as follows:<table>
        /// <thead>
        /// <tr>
        /// <th><c>telemetryType</c> of this operation</th>
        /// <th><c>serviceType</c> of the storage instance operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>AuditLog</c></td>
        /// <td><c>ModelAuditLog</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>InferenceLog</c></td>
        /// <td><c>ModelInferenceLog</c></td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </ol>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, log delivery can only be enabled for all models in the target workspace. <c>resourceType</c> must be set to <c>model</c>, and <c>resourceId</c> must be set to <c>all</c>.</description></item>
        /// <item><description>You must call this operation separately to enable audit logs and inference logs.</description></item>
        /// <item><description>Repeated calls with the same configuration that is already enabled do not update the configuration again. Concurrent changes may still return an error indicating that the status changes too frequently.</description></item>
        /// <item><description>After a successful call, you can query the telemetry settings by calling <c>GetTelemetrySettings</c> and disable log delivery by calling <c>DisableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableTelemetryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableTelemetryResponse
        /// </returns>
        public EnableTelemetryResponse EnableTelemetryWithOptions(EnableTelemetryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableTelemetry",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings/enable",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableTelemetryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables audit or inference log delivery for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service before you invoke this operation.</em>*
        /// This operation enables model log telemetry for a specified workspace and configures log delivery to a log storage instance after initialization.
        /// The following telemetry types are supported:</para>
        /// <list type="bullet">
        /// <item><description><b>Model audit logs</b>: Records information such as the request identity, model name, duration, invocation status, and usage of model invocations.</description></item>
        /// <item><description><b>Model inference logs</b>: Records the input and output information of model invocations.</description></item>
        /// </list>
        /// <h3>Before you begin</h3>
        /// <ol>
        /// <item><description>Simple Log Service is activated, and the service-linked role for Simple Log Service is authorized.</description></item>
        /// <item><description>The caller has access permissions to the target workspace.</description></item>
        /// <item><description>You have called <c>InitTelemetryStoreInstance</c> to initialize the storage instance for the corresponding log type, and confirmed that <c>instanceStatus</c> is <c>Ready</c> by calling <c>GetTelemetryStoreInstance</c>.</description></item>
        /// <item><description>Before enabling inference logs, you must first enable audit logs for the same workspace.
        /// The mapping between the log types of this operation and the storage instance operations is as follows:<table>
        /// <thead>
        /// <tr>
        /// <th><c>telemetryType</c> of this operation</th>
        /// <th><c>serviceType</c> of the storage instance operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>AuditLog</c></td>
        /// <td><c>ModelAuditLog</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>InferenceLog</c></td>
        /// <td><c>ModelInferenceLog</c></td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </ol>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, log delivery can only be enabled for all models in the target workspace. <c>resourceType</c> must be set to <c>model</c>, and <c>resourceId</c> must be set to <c>all</c>.</description></item>
        /// <item><description>You must call this operation separately to enable audit logs and inference logs.</description></item>
        /// <item><description>Repeated calls with the same configuration that is already enabled do not update the configuration again. Concurrent changes may still return an error indicating that the status changes too frequently.</description></item>
        /// <item><description>After a successful call, you can query the telemetry settings by calling <c>GetTelemetrySettings</c> and disable log delivery by calling <c>DisableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableTelemetryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableTelemetryResponse
        /// </returns>
        public async Task<EnableTelemetryResponse> EnableTelemetryWithOptionsAsync(EnableTelemetryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableTelemetry",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings/enable",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<EnableTelemetryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables audit or inference log delivery for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service before you invoke this operation.</em>*
        /// This operation enables model log telemetry for a specified workspace and configures log delivery to a log storage instance after initialization.
        /// The following telemetry types are supported:</para>
        /// <list type="bullet">
        /// <item><description><b>Model audit logs</b>: Records information such as the request identity, model name, duration, invocation status, and usage of model invocations.</description></item>
        /// <item><description><b>Model inference logs</b>: Records the input and output information of model invocations.</description></item>
        /// </list>
        /// <h3>Before you begin</h3>
        /// <ol>
        /// <item><description>Simple Log Service is activated, and the service-linked role for Simple Log Service is authorized.</description></item>
        /// <item><description>The caller has access permissions to the target workspace.</description></item>
        /// <item><description>You have called <c>InitTelemetryStoreInstance</c> to initialize the storage instance for the corresponding log type, and confirmed that <c>instanceStatus</c> is <c>Ready</c> by calling <c>GetTelemetryStoreInstance</c>.</description></item>
        /// <item><description>Before enabling inference logs, you must first enable audit logs for the same workspace.
        /// The mapping between the log types of this operation and the storage instance operations is as follows:<table>
        /// <thead>
        /// <tr>
        /// <th><c>telemetryType</c> of this operation</th>
        /// <th><c>serviceType</c> of the storage instance operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>AuditLog</c></td>
        /// <td><c>ModelAuditLog</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>InferenceLog</c></td>
        /// <td><c>ModelInferenceLog</c></td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </ol>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, log delivery can only be enabled for all models in the target workspace. <c>resourceType</c> must be set to <c>model</c>, and <c>resourceId</c> must be set to <c>all</c>.</description></item>
        /// <item><description>You must call this operation separately to enable audit logs and inference logs.</description></item>
        /// <item><description>Repeated calls with the same configuration that is already enabled do not update the configuration again. Concurrent changes may still return an error indicating that the status changes too frequently.</description></item>
        /// <item><description>After a successful call, you can query the telemetry settings by calling <c>GetTelemetrySettings</c> and disable log delivery by calling <c>DisableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableTelemetryRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableTelemetryResponse
        /// </returns>
        public EnableTelemetryResponse EnableTelemetry(EnableTelemetryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return EnableTelemetryWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables audit or inference log delivery for all models in a specified workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service before you invoke this operation.</em>*
        /// This operation enables model log telemetry for a specified workspace and configures log delivery to a log storage instance after initialization.
        /// The following telemetry types are supported:</para>
        /// <list type="bullet">
        /// <item><description><b>Model audit logs</b>: Records information such as the request identity, model name, duration, invocation status, and usage of model invocations.</description></item>
        /// <item><description><b>Model inference logs</b>: Records the input and output information of model invocations.</description></item>
        /// </list>
        /// <h3>Before you begin</h3>
        /// <ol>
        /// <item><description>Simple Log Service is activated, and the service-linked role for Simple Log Service is authorized.</description></item>
        /// <item><description>The caller has access permissions to the target workspace.</description></item>
        /// <item><description>You have called <c>InitTelemetryStoreInstance</c> to initialize the storage instance for the corresponding log type, and confirmed that <c>instanceStatus</c> is <c>Ready</c> by calling <c>GetTelemetryStoreInstance</c>.</description></item>
        /// <item><description>Before enabling inference logs, you must first enable audit logs for the same workspace.
        /// The mapping between the log types of this operation and the storage instance operations is as follows:<table>
        /// <thead>
        /// <tr>
        /// <th><c>telemetryType</c> of this operation</th>
        /// <th><c>serviceType</c> of the storage instance operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>AuditLog</c></td>
        /// <td><c>ModelAuditLog</c></td>
        /// </tr>
        /// <tr>
        /// <td><c>InferenceLog</c></td>
        /// <td><c>ModelInferenceLog</c></td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </ol>
        /// <h3>Usage notes</h3>
        /// <list type="bullet">
        /// <item><description>Currently, log delivery can only be enabled for all models in the target workspace. <c>resourceType</c> must be set to <c>model</c>, and <c>resourceId</c> must be set to <c>all</c>.</description></item>
        /// <item><description>You must call this operation separately to enable audit logs and inference logs.</description></item>
        /// <item><description>Repeated calls with the same configuration that is already enabled do not update the configuration again. Concurrent changes may still return an error indicating that the status changes too frequently.</description></item>
        /// <item><description>After a successful call, you can query the telemetry settings by calling <c>GetTelemetrySettings</c> and disable log delivery by calling <c>DisableTelemetry</c>.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// EnableTelemetryRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableTelemetryResponse
        /// </returns>
        public async Task<EnableTelemetryResponse> EnableTelemetryAsync(EnableTelemetryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await EnableTelemetryWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a specified API key.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApiKeyResponse
        /// </returns>
        public GetApiKeyResponse GetApiKeyWithOptions(string apiKeyId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a specified API key.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApiKeyResponse
        /// </returns>
        public async Task<GetApiKeyResponse> GetApiKeyWithOptionsAsync(string apiKeyId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a specified API key.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetApiKeyResponse
        /// </returns>
        public GetApiKeyResponse GetApiKey(string apiKeyId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetApiKeyWithOptions(apiKeyId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a specified API key.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetApiKeyResponse
        /// </returns>
        public async Task<GetApiKeyResponse> GetApiKeyAsync(string apiKeyId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetApiKeyWithOptionsAsync(apiKeyId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the billing overview.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetBillingOverviewRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillingOverviewResponse
        /// </returns>
        public GetBillingOverviewResponse GetBillingOverviewWithOptions(GetBillingOverviewRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetBillingOverviewShrinkRequest request = new GetBillingOverviewShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filter))
            {
                request.FilterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filter, "filter", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupBy))
            {
                request.GroupByShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupBy, "groupBy", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TimePeriod))
            {
                request.TimePeriodShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TimePeriod, "timePeriod", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["billMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterShrink))
            {
                query["filter"] = request.FilterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByShrink))
            {
                query["groupBy"] = request.GroupByShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimePeriodShrink))
            {
                query["timePeriod"] = request.TimePeriodShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopNum))
            {
                query["topNum"] = request.TopNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZeroFilter))
            {
                query["zeroFilter"] = request.ZeroFilter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillingOverview",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/billing/overview",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillingOverviewResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the billing overview.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetBillingOverviewRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillingOverviewResponse
        /// </returns>
        public async Task<GetBillingOverviewResponse> GetBillingOverviewWithOptionsAsync(GetBillingOverviewRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetBillingOverviewShrinkRequest request = new GetBillingOverviewShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filter))
            {
                request.FilterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filter, "filter", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupBy))
            {
                request.GroupByShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupBy, "groupBy", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TimePeriod))
            {
                request.TimePeriodShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TimePeriod, "timePeriod", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["billMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterShrink))
            {
                query["filter"] = request.FilterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByShrink))
            {
                query["groupBy"] = request.GroupByShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimePeriodShrink))
            {
                query["timePeriod"] = request.TimePeriodShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopNum))
            {
                query["topNum"] = request.TopNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZeroFilter))
            {
                query["zeroFilter"] = request.ZeroFilter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillingOverview",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/billing/overview",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillingOverviewResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the billing overview.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetBillingOverviewRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillingOverviewResponse
        /// </returns>
        public GetBillingOverviewResponse GetBillingOverview(GetBillingOverviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetBillingOverviewWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the billing overview.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetBillingOverviewRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillingOverviewResponse
        /// </returns>
        public async Task<GetBillingOverviewResponse> GetBillingOverviewAsync(GetBillingOverviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetBillingOverviewWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries billing trends.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetBillingTrendRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillingTrendResponse
        /// </returns>
        public GetBillingTrendResponse GetBillingTrendWithOptions(GetBillingTrendRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetBillingTrendShrinkRequest request = new GetBillingTrendShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filter))
            {
                request.FilterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filter, "filter", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupBy))
            {
                request.GroupByShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupBy, "groupBy", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TimePeriod))
            {
                request.TimePeriodShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TimePeriod, "timePeriod", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterShrink))
            {
                query["filter"] = request.FilterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByShrink))
            {
                query["groupBy"] = request.GroupByShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeHistoryPeriod))
            {
                query["includeHistoryPeriod"] = request.IncludeHistoryPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimePeriodShrink))
            {
                query["timePeriod"] = request.TimePeriodShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopNum))
            {
                query["topNum"] = request.TopNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZeroFilter))
            {
                query["zeroFilter"] = request.ZeroFilter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillingTrend",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/billing/trend",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillingTrendResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries billing trends.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetBillingTrendRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillingTrendResponse
        /// </returns>
        public async Task<GetBillingTrendResponse> GetBillingTrendWithOptionsAsync(GetBillingTrendRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetBillingTrendShrinkRequest request = new GetBillingTrendShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Filter))
            {
                request.FilterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Filter, "filter", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GroupBy))
            {
                request.GroupByShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GroupBy, "groupBy", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.TimePeriod))
            {
                request.TimePeriodShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.TimePeriod, "timePeriod", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FilterShrink))
            {
                query["filter"] = request.FilterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["granularity"] = request.Granularity;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupByShrink))
            {
                query["groupBy"] = request.GroupByShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeHistoryPeriod))
            {
                query["includeHistoryPeriod"] = request.IncludeHistoryPeriod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimePeriodShrink))
            {
                query["timePeriod"] = request.TimePeriodShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopNum))
            {
                query["topNum"] = request.TopNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZeroFilter))
            {
                query["zeroFilter"] = request.ZeroFilter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillingTrend",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/billing/trend",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillingTrendResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries billing trends.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetBillingTrendRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillingTrendResponse
        /// </returns>
        public GetBillingTrendResponse GetBillingTrend(GetBillingTrendRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetBillingTrendWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries billing trends.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetBillingTrendRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillingTrendResponse
        /// </returns>
        public async Task<GetBillingTrendResponse> GetBillingTrendAsync(GetBillingTrendRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetBillingTrendWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified organization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified organization by using the organization ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOrganizationRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationResponse
        /// </returns>
        public GetOrganizationResponse GetOrganizationWithOptions(GetOrganizationRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganization",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified organization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified organization by using the organization ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOrganizationRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationResponse
        /// </returns>
        public async Task<GetOrganizationResponse> GetOrganizationWithOptionsAsync(GetOrganizationRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganization",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified organization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified organization by using the organization ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOrganizationRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationResponse
        /// </returns>
        public GetOrganizationResponse GetOrganization(GetOrganizationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetOrganizationWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specified organization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified organization by using the organization ID.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetOrganizationRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationResponse
        /// </returns>
        public async Task<GetOrganizationResponse> GetOrganizationAsync(GetOrganizationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetOrganizationWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics information of organization members, including the total number of members, the number of administrators, the number of regular members, the number of members with allocated seats, and the number of members without allocated seats.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationMemberSeatStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationMemberSeatStatsResponse
        /// </returns>
        public GetOrganizationMemberSeatStatsResponse GetOrganizationMemberSeatStatsWithOptions(GetOrganizationMemberSeatStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationMemberSeatStats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-seat-stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationMemberSeatStatsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics information of organization members, including the total number of members, the number of administrators, the number of regular members, the number of members with allocated seats, and the number of members without allocated seats.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationMemberSeatStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationMemberSeatStatsResponse
        /// </returns>
        public async Task<GetOrganizationMemberSeatStatsResponse> GetOrganizationMemberSeatStatsWithOptionsAsync(GetOrganizationMemberSeatStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationMemberSeatStats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-seat-stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationMemberSeatStatsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics information of organization members, including the total number of members, the number of administrators, the number of regular members, the number of members with allocated seats, and the number of members without allocated seats.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationMemberSeatStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationMemberSeatStatsResponse
        /// </returns>
        public GetOrganizationMemberSeatStatsResponse GetOrganizationMemberSeatStats(GetOrganizationMemberSeatStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetOrganizationMemberSeatStatsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics information of organization members, including the total number of members, the number of administrators, the number of regular members, the number of members with allocated seats, and the number of members without allocated seats.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationMemberSeatStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationMemberSeatStatsResponse
        /// </returns>
        public async Task<GetOrganizationMemberSeatStatsResponse> GetOrganizationMemberSeatStatsAsync(GetOrganizationMemberSeatStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetOrganizationMemberSeatStatsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on seat details with paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionSeatDetailsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionSeatDetailsResponse
        /// </returns>
        public GetSubscriptionSeatDetailsResponse GetSubscriptionSeatDetailsWithOptions(GetSubscriptionSeatDetailsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceCode))
            {
                query["InstanceCode"] = request.InstanceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryAssigned))
            {
                query["QueryAssigned"] = request.QueryAssigned;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatId))
            {
                query["SeatId"] = request.SeatId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatType))
            {
                query["SeatType"] = request.SeatType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                query["StatusList"] = request.StatusList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubscriptionSeatDetails",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-detail",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubscriptionSeatDetailsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on seat details with paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionSeatDetailsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionSeatDetailsResponse
        /// </returns>
        public async Task<GetSubscriptionSeatDetailsResponse> GetSubscriptionSeatDetailsWithOptionsAsync(GetSubscriptionSeatDetailsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceCode))
            {
                query["InstanceCode"] = request.InstanceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryAssigned))
            {
                query["QueryAssigned"] = request.QueryAssigned;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatId))
            {
                query["SeatId"] = request.SeatId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatType))
            {
                query["SeatType"] = request.SeatType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                query["StatusList"] = request.StatusList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubscriptionSeatDetails",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/seat-detail",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubscriptionSeatDetailsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on seat details with paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionSeatDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionSeatDetailsResponse
        /// </returns>
        public GetSubscriptionSeatDetailsResponse GetSubscriptionSeatDetails(GetSubscriptionSeatDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetSubscriptionSeatDetailsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on seat details with paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionSeatDetailsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionSeatDetailsResponse
        /// </returns>
        public async Task<GetSubscriptionSeatDetailsResponse> GetSubscriptionSeatDetailsAsync(GetSubscriptionSeatDetailsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetSubscriptionSeatDetailsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the member and seat count information for member management.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionStatsResponse
        /// </returns>
        public GetSubscriptionStatsResponse GetSubscriptionStatsWithOptions(GetSubscriptionStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubscriptionStats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubscriptionStatsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the member and seat count information for member management.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionStatsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionStatsResponse
        /// </returns>
        public async Task<GetSubscriptionStatsResponse> GetSubscriptionStatsWithOptionsAsync(GetSubscriptionStatsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubscriptionStats",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/stats",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubscriptionStatsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the member and seat count information for member management.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionStatsResponse
        /// </returns>
        public GetSubscriptionStatsResponse GetSubscriptionStats(GetSubscriptionStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetSubscriptionStatsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the member and seat count information for member management.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubscriptionStatsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubscriptionStatsResponse
        /// </returns>
        public async Task<GetSubscriptionStatsResponse> GetSubscriptionStatsAsync(GetSubscriptionStatsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetSubscriptionStatsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the observability settings for model audit logs or inference logs of the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the observability configurations for model audit logs or inference logs of the current account.</para>
        /// <h3>Query scope</h3>
        /// <list type="bullet">
        /// <item><description>resourceType currently supports only <c>model</c>. resourceIds currently supports only <c>[&quot;all&quot;]</c>.</description></item>
        /// <item><description>If a sub-workspace ID is used, only the configurations of that workspace are returned.</description></item>
        /// <item><description>If a main workspace ID is used, configurations of multiple workspaces under the account may be returned. Refer to the workspaceId in each record.</description></item>
        /// <item><description>Use telemetryType=AuditLog to query audit logs and telemetryType=InferenceLog to query inference logs.</description></item>
        /// </list>
        /// <h3>Result description</h3>
        /// <para>This operation returns the saved observability settings. It does not perform storage initialization or toggle operations, nor does it check the actual delivery status of Simple Log Service (SLS) or CloudMonitor (CMS) in real time. If no matching configuration is found, data: [] is returned. An empty array is not equivalent to returning a <c>disable</c> record.
        /// telemetryStatus=<c>enable</c> indicates that the configuration is enabled, and <c>disable</c> indicates that the configuration is disabled. To verify the storage readiness, call GetTelemetryStoreInstance.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTelemetrySettingsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetrySettingsResponse
        /// </returns>
        public GetTelemetrySettingsResponse GetTelemetrySettingsWithOptions(GetTelemetrySettingsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTelemetrySettingsShrinkRequest request = new GetTelemetrySettingsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceIds))
            {
                request.ResourceIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceIds, "resourceIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdsShrink))
            {
                query["resourceIds"] = request.ResourceIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTelemetrySettings",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTelemetrySettingsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the observability settings for model audit logs or inference logs of the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the observability configurations for model audit logs or inference logs of the current account.</para>
        /// <h3>Query scope</h3>
        /// <list type="bullet">
        /// <item><description>resourceType currently supports only <c>model</c>. resourceIds currently supports only <c>[&quot;all&quot;]</c>.</description></item>
        /// <item><description>If a sub-workspace ID is used, only the configurations of that workspace are returned.</description></item>
        /// <item><description>If a main workspace ID is used, configurations of multiple workspaces under the account may be returned. Refer to the workspaceId in each record.</description></item>
        /// <item><description>Use telemetryType=AuditLog to query audit logs and telemetryType=InferenceLog to query inference logs.</description></item>
        /// </list>
        /// <h3>Result description</h3>
        /// <para>This operation returns the saved observability settings. It does not perform storage initialization or toggle operations, nor does it check the actual delivery status of Simple Log Service (SLS) or CloudMonitor (CMS) in real time. If no matching configuration is found, data: [] is returned. An empty array is not equivalent to returning a <c>disable</c> record.
        /// telemetryStatus=<c>enable</c> indicates that the configuration is enabled, and <c>disable</c> indicates that the configuration is disabled. To verify the storage readiness, call GetTelemetryStoreInstance.</para>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// GetTelemetrySettingsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetrySettingsResponse
        /// </returns>
        public async Task<GetTelemetrySettingsResponse> GetTelemetrySettingsWithOptionsAsync(GetTelemetrySettingsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetTelemetrySettingsShrinkRequest request = new GetTelemetrySettingsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.ResourceIds))
            {
                request.ResourceIdsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.ResourceIds, "resourceIds", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceIdsShrink))
            {
                query["resourceIds"] = request.ResourceIdsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TelemetryType))
            {
                query["telemetryType"] = request.TelemetryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTelemetrySettings",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-settings",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTelemetrySettingsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the observability settings for model audit logs or inference logs of the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the observability configurations for model audit logs or inference logs of the current account.</para>
        /// <h3>Query scope</h3>
        /// <list type="bullet">
        /// <item><description>resourceType currently supports only <c>model</c>. resourceIds currently supports only <c>[&quot;all&quot;]</c>.</description></item>
        /// <item><description>If a sub-workspace ID is used, only the configurations of that workspace are returned.</description></item>
        /// <item><description>If a main workspace ID is used, configurations of multiple workspaces under the account may be returned. Refer to the workspaceId in each record.</description></item>
        /// <item><description>Use telemetryType=AuditLog to query audit logs and telemetryType=InferenceLog to query inference logs.</description></item>
        /// </list>
        /// <h3>Result description</h3>
        /// <para>This operation returns the saved observability settings. It does not perform storage initialization or toggle operations, nor does it check the actual delivery status of Simple Log Service (SLS) or CloudMonitor (CMS) in real time. If no matching configuration is found, data: [] is returned. An empty array is not equivalent to returning a <c>disable</c> record.
        /// telemetryStatus=<c>enable</c> indicates that the configuration is enabled, and <c>disable</c> indicates that the configuration is disabled. To verify the storage readiness, call GetTelemetryStoreInstance.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetrySettingsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetrySettingsResponse
        /// </returns>
        public GetTelemetrySettingsResponse GetTelemetrySettings(GetTelemetrySettingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTelemetrySettingsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the observability settings for model audit logs or inference logs of the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the observability configurations for model audit logs or inference logs of the current account.</para>
        /// <h3>Query scope</h3>
        /// <list type="bullet">
        /// <item><description>resourceType currently supports only <c>model</c>. resourceIds currently supports only <c>[&quot;all&quot;]</c>.</description></item>
        /// <item><description>If a sub-workspace ID is used, only the configurations of that workspace are returned.</description></item>
        /// <item><description>If a main workspace ID is used, configurations of multiple workspaces under the account may be returned. Refer to the workspaceId in each record.</description></item>
        /// <item><description>Use telemetryType=AuditLog to query audit logs and telemetryType=InferenceLog to query inference logs.</description></item>
        /// </list>
        /// <h3>Result description</h3>
        /// <para>This operation returns the saved observability settings. It does not perform storage initialization or toggle operations, nor does it check the actual delivery status of Simple Log Service (SLS) or CloudMonitor (CMS) in real time. If no matching configuration is found, data: [] is returned. An empty array is not equivalent to returning a <c>disable</c> record.
        /// telemetryStatus=<c>enable</c> indicates that the configuration is enabled, and <c>disable</c> indicates that the configuration is disabled. To verify the storage readiness, call GetTelemetryStoreInstance.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetrySettingsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetrySettingsResponse
        /// </returns>
        public async Task<GetTelemetrySettingsResponse> GetTelemetrySettingsAsync(GetTelemetrySettingsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTelemetrySettingsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the service activation status and observability storage instance status for the log type associated with the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the activation status of Simple Log Service and the observability storage instance status for the log type associated with the current account. This operation does not create a new observability storage instance or enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs.</description></item>
        /// </list>
        /// <h3>Response status</h3>
        /// <para>If Simple Log Service is not activated, the operation can still return <c>success=true</c> and <c>serviceOpenStatus=false</c>. In this case, the instance status and instance information may be empty. Activate Simple Log Service first.
        /// If Simple Log Service is activated, determine the instance status based on <c>instanceStatus</c>:</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended action</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Call <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is being initialized or is temporarily unavailable for queries.</td>
        /// <td>Retry the query later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Call <c>EnableTelemetry</c> to enable log delivery.</td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> only indicates that the current query is successful. It does not mean that the instance is ready or that log delivery is enabled. To check the log delivery switch, call <c>GetTelemetrySettings</c>.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetryStoreInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetryStoreInstanceResponse
        /// </returns>
        public GetTelemetryStoreInstanceResponse GetTelemetryStoreInstanceWithOptions(GetTelemetryStoreInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceType))
            {
                query["serviceType"] = request.ServiceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTelemetryStoreInstance",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-store-instances",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTelemetryStoreInstanceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the service activation status and observability storage instance status for the log type associated with the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the activation status of Simple Log Service and the observability storage instance status for the log type associated with the current account. This operation does not create a new observability storage instance or enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs.</description></item>
        /// </list>
        /// <h3>Response status</h3>
        /// <para>If Simple Log Service is not activated, the operation can still return <c>success=true</c> and <c>serviceOpenStatus=false</c>. In this case, the instance status and instance information may be empty. Activate Simple Log Service first.
        /// If Simple Log Service is activated, determine the instance status based on <c>instanceStatus</c>:</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended action</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Call <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is being initialized or is temporarily unavailable for queries.</td>
        /// <td>Retry the query later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Call <c>EnableTelemetry</c> to enable log delivery.</td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> only indicates that the current query is successful. It does not mean that the instance is ready or that log delivery is enabled. To check the log delivery switch, call <c>GetTelemetrySettings</c>.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetryStoreInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetryStoreInstanceResponse
        /// </returns>
        public async Task<GetTelemetryStoreInstanceResponse> GetTelemetryStoreInstanceWithOptionsAsync(GetTelemetryStoreInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceType))
            {
                query["serviceType"] = request.ServiceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTelemetryStoreInstance",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-store-instances",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTelemetryStoreInstanceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the service activation status and observability storage instance status for the log type associated with the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the activation status of Simple Log Service and the observability storage instance status for the log type associated with the current account. This operation does not create a new observability storage instance or enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs.</description></item>
        /// </list>
        /// <h3>Response status</h3>
        /// <para>If Simple Log Service is not activated, the operation can still return <c>success=true</c> and <c>serviceOpenStatus=false</c>. In this case, the instance status and instance information may be empty. Activate Simple Log Service first.
        /// If Simple Log Service is activated, determine the instance status based on <c>instanceStatus</c>:</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended action</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Call <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is being initialized or is temporarily unavailable for queries.</td>
        /// <td>Retry the query later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Call <c>EnableTelemetry</c> to enable log delivery.</td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> only indicates that the current query is successful. It does not mean that the instance is ready or that log delivery is enabled. To check the log delivery switch, call <c>GetTelemetrySettings</c>.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetryStoreInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetryStoreInstanceResponse
        /// </returns>
        public GetTelemetryStoreInstanceResponse GetTelemetryStoreInstance(GetTelemetryStoreInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTelemetryStoreInstanceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the service activation status and observability storage instance status for the log type associated with the current account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the activation status of Simple Log Service and the observability storage instance status for the log type associated with the current account. This operation does not create a new observability storage instance or enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs.</description></item>
        /// </list>
        /// <h3>Response status</h3>
        /// <para>If Simple Log Service is not activated, the operation can still return <c>success=true</c> and <c>serviceOpenStatus=false</c>. In this case, the instance status and instance information may be empty. Activate Simple Log Service first.
        /// If Simple Log Service is activated, determine the instance status based on <c>instanceStatus</c>:</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended action</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Call <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is being initialized or is temporarily unavailable for queries.</td>
        /// <td>Retry the query later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Call <c>EnableTelemetry</c> to enable log delivery.</td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> only indicates that the current query is successful. It does not mean that the instance is ready or that log delivery is enabled. To check the log delivery switch, call <c>GetTelemetrySettings</c>.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTelemetryStoreInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTelemetryStoreInstanceResponse
        /// </returns>
        public async Task<GetTelemetryStoreInstanceResponse> GetTelemetryStoreInstanceAsync(GetTelemetryStoreInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTelemetryStoreInstanceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details and organization information of a TokenPlan account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the account information from the TokenPlan management platform when logged on.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanAccountDetailRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanAccountDetailResponse
        /// </returns>
        public GetTokenPlanAccountDetailResponse GetTokenPlanAccountDetailWithOptions(GetTokenPlanAccountDetailRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanAccountDetail",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/account",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanAccountDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details and organization information of a TokenPlan account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the account information from the TokenPlan management platform when logged on.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanAccountDetailRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanAccountDetailResponse
        /// </returns>
        public async Task<GetTokenPlanAccountDetailResponse> GetTokenPlanAccountDetailWithOptionsAsync(GetTokenPlanAccountDetailRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanAccountDetail",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/account",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanAccountDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details and organization information of a TokenPlan account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the account information from the TokenPlan management platform when logged on.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanAccountDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanAccountDetailResponse
        /// </returns>
        public GetTokenPlanAccountDetailResponse GetTokenPlanAccountDetail(GetTokenPlanAccountDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTokenPlanAccountDetailWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details and organization information of a TokenPlan account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the account information from the TokenPlan management platform when logged on.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanAccountDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanAccountDetailResponse
        /// </returns>
        public async Task<GetTokenPlanAccountDetailResponse> GetTokenPlanAccountDetailAsync(GetTokenPlanAccountDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTokenPlanAccountDetailWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation returns only the generated token and expiration time. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanInviteLinkResponse
        /// </returns>
        public GetTokenPlanInviteLinkResponse GetTokenPlanInviteLinkWithOptions(GetTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/get",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanInviteLinkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation returns only the generated token and expiration time. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<GetTokenPlanInviteLinkResponse> GetTokenPlanInviteLinkWithOptionsAsync(GetTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/get",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanInviteLinkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation returns only the generated token and expiration time. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanInviteLinkResponse
        /// </returns>
        public GetTokenPlanInviteLinkResponse GetTokenPlanInviteLink(GetTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTokenPlanInviteLinkWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the invitation link for a TokenPlan member.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation returns only the generated token and expiration time. The invitation link is concatenated in the following format: <c>https://{host}/accept-invite?token=[token]&amp;orgId=[orgId]</c>.</para>
        /// <list type="bullet">
        /// <item><description>For the China site, the host is tokenplan-enterprise.bailian.aliyunportal.com.</description></item>
        /// <item><description>For the international site, the host is tokenplan-enterprise.modelstudio.aliyunportal.com.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<GetTokenPlanInviteLinkResponse> GetTokenPlanInviteLinkAsync(GetTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTokenPlanInviteLinkWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the TokenPlan member invitation configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public GetTokenPlanOrgInviteConfigResponse GetTokenPlanOrgInviteConfigWithOptions(GetTokenPlanOrgInviteConfigRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanOrgInviteConfig",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/config/get",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanOrgInviteConfigResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the TokenPlan member invitation configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public async Task<GetTokenPlanOrgInviteConfigResponse> GetTokenPlanOrgInviteConfigWithOptionsAsync(GetTokenPlanOrgInviteConfigRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTokenPlanOrgInviteConfig",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/config/get",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTokenPlanOrgInviteConfigResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the TokenPlan member invitation configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public GetTokenPlanOrgInviteConfigResponse GetTokenPlanOrgInviteConfig(GetTokenPlanOrgInviteConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTokenPlanOrgInviteConfigWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the TokenPlan member invitation configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public async Task<GetTokenPlanOrgInviteConfigResponse> GetTokenPlanOrgInviteConfigAsync(GetTokenPlanOrgInviteConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTokenPlanOrgInviteConfigWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initializes the observability storage instance for the specified log type of the current account and returns the service activation status and instance status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you invoke this operation, make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service (SLS).</em>*
        /// Initializes the observability storage instance for the specified log type of the current account. If the instance is ready, the current instance status is returned. If initialization is required, the corresponding storage resources are created or prepared. After initialization, you must invoke <c>EnableTelemetry</c> to enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Activate Simple Log Service first. This operation does not activate Simple Log Service on your behalf.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs. The two log types must be initialized separately.</description></item>
        /// </list>
        /// <h3>Status and What to do next</h3>
        /// <para>If Simple Log Service is not activated, the operation can return a Normal response with <c>success=true</c> and <c>serviceOpenStatus=false</c>. The instance status and instance information may be empty. Activate Simple Log Service first.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Invoke <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is in initialization or is temporarily unqueryable.</td>
        /// <td>Query again later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Invoke <c>EnableTelemetry</c> to enable delivery.</td>
        /// </tr>
        /// <tr>
        /// <td>Initialization may not be completed within a single invoke. If <c>NotReady</c> is returned, invoke <c>GetTelemetryStoreInstance</c> later to query the status, and then invoke <c>EnableTelemetry</c> after the status becomes <c>Ready</c>. If a ready instance already exists, repeated invokes return the existing instance status.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> indicates that the current request is processed successfully. It does not indicate that the instance is ready or that log delivery for the workspace is enabled.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// InitTelemetryStoreInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// InitTelemetryStoreInstanceResponse
        /// </returns>
        public InitTelemetryStoreInstanceResponse InitTelemetryStoreInstanceWithOptions(InitTelemetryStoreInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceType))
            {
                query["serviceType"] = request.ServiceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "InitTelemetryStoreInstance",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-store-instances",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<InitTelemetryStoreInstanceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initializes the observability storage instance for the specified log type of the current account and returns the service activation status and instance status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you invoke this operation, make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service (SLS).</em>*
        /// Initializes the observability storage instance for the specified log type of the current account. If the instance is ready, the current instance status is returned. If initialization is required, the corresponding storage resources are created or prepared. After initialization, you must invoke <c>EnableTelemetry</c> to enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Activate Simple Log Service first. This operation does not activate Simple Log Service on your behalf.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs. The two log types must be initialized separately.</description></item>
        /// </list>
        /// <h3>Status and What to do next</h3>
        /// <para>If Simple Log Service is not activated, the operation can return a Normal response with <c>success=true</c> and <c>serviceOpenStatus=false</c>. The instance status and instance information may be empty. Activate Simple Log Service first.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Invoke <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is in initialization or is temporarily unqueryable.</td>
        /// <td>Query again later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Invoke <c>EnableTelemetry</c> to enable delivery.</td>
        /// </tr>
        /// <tr>
        /// <td>Initialization may not be completed within a single invoke. If <c>NotReady</c> is returned, invoke <c>GetTelemetryStoreInstance</c> later to query the status, and then invoke <c>EnableTelemetry</c> after the status becomes <c>Ready</c>. If a ready instance already exists, repeated invokes return the existing instance status.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> indicates that the current request is processed successfully. It does not indicate that the instance is ready or that log delivery for the workspace is enabled.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// InitTelemetryStoreInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// InitTelemetryStoreInstanceResponse
        /// </returns>
        public async Task<InitTelemetryStoreInstanceResponse> InitTelemetryStoreInstanceWithOptionsAsync(InitTelemetryStoreInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["locale"] = request.Locale;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ServiceType))
            {
                query["serviceType"] = request.ServiceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "InitTelemetryStoreInstance",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/telemetry-store-instances",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<InitTelemetryStoreInstanceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initializes the observability storage instance for the specified log type of the current account and returns the service activation status and instance status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you invoke this operation, make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service (SLS).</em>*
        /// Initializes the observability storage instance for the specified log type of the current account. If the instance is ready, the current instance status is returned. If initialization is required, the corresponding storage resources are created or prepared. After initialization, you must invoke <c>EnableTelemetry</c> to enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Activate Simple Log Service first. This operation does not activate Simple Log Service on your behalf.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs. The two log types must be initialized separately.</description></item>
        /// </list>
        /// <h3>Status and What to do next</h3>
        /// <para>If Simple Log Service is not activated, the operation can return a Normal response with <c>success=true</c> and <c>serviceOpenStatus=false</c>. The instance status and instance information may be empty. Activate Simple Log Service first.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Invoke <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is in initialization or is temporarily unqueryable.</td>
        /// <td>Query again later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Invoke <c>EnableTelemetry</c> to enable delivery.</td>
        /// </tr>
        /// <tr>
        /// <td>Initialization may not be completed within a single invoke. If <c>NotReady</c> is returned, invoke <c>GetTelemetryStoreInstance</c> later to query the status, and then invoke <c>EnableTelemetry</c> after the status becomes <c>Ready</c>. If a ready instance already exists, repeated invokes return the existing instance status.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> indicates that the current request is processed successfully. It does not indicate that the instance is ready or that log delivery for the workspace is enabled.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// InitTelemetryStoreInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// InitTelemetryStoreInstanceResponse
        /// </returns>
        public InitTelemetryStoreInstanceResponse InitTelemetryStoreInstance(InitTelemetryStoreInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return InitTelemetryStoreInstanceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initializes the observability storage instance for the specified log type of the current account and returns the service activation status and instance status.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you invoke this operation, make sure that you fully understand the <a href="https://www.alibabacloud.com/help/en/sls/billing-overview/">Billable methods and pricing</a> of Simple Log Service (SLS).</em>*
        /// Initializes the observability storage instance for the specified log type of the current account. If the instance is ready, the current instance status is returned. If initialization is required, the corresponding storage resources are created or prepared. After initialization, you must invoke <c>EnableTelemetry</c> to enable log delivery for the workspace.</para>
        /// <h3>Prerequisites and sharing scope</h3>
        /// <list type="bullet">
        /// <item><description>The caller has workspace access permissions and has completed the authorization of the service-linked role for Simple Log Service.</description></item>
        /// <item><description>Activate Simple Log Service first. This operation does not activate Simple Log Service on your behalf.</description></item>
        /// <item><description>Model log storage instances are shared by account, current service region, and log type. The <c>workspaceId</c> is used for authentication and call context, and does not mean that each workspace has an independent storage instance.</description></item>
        /// <item><description><c>serviceType=ModelAuditLog</c> corresponds to model audit logs. <c>ModelInferenceLog</c> corresponds to model inference logs. The two log types must be initialized separately.</description></item>
        /// </list>
        /// <h3>Status and What to do next</h3>
        /// <para>If Simple Log Service is not activated, the operation can return a Normal response with <c>success=true</c> and <c>serviceOpenStatus=false</c>. The instance status and instance information may be empty. Activate Simple Log Service first.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>instanceStatus</th>
        /// <th>Meaning</th>
        /// <th>Recommended operation</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>NotExist</c></td>
        /// <td>No storage instance is found.</td>
        /// <td>Invoke <c>InitTelemetryStoreInstance</c> to initialize the instance.</td>
        /// </tr>
        /// <tr>
        /// <td><c>NotReady</c></td>
        /// <td>The instance is in initialization or is temporarily unqueryable.</td>
        /// <td>Query again later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>Ready</c></td>
        /// <td>The storage instance is ready.</td>
        /// <td>Invoke <c>EnableTelemetry</c> to enable delivery.</td>
        /// </tr>
        /// <tr>
        /// <td>Initialization may not be completed within a single invoke. If <c>NotReady</c> is returned, invoke <c>GetTelemetryStoreInstance</c> later to query the status, and then invoke <c>EnableTelemetry</c> after the status becomes <c>Ready</c>. If a ready instance already exists, repeated invokes return the existing instance status.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// <tr>
        /// <td><c>success=true</c> indicates that the current request is processed successfully. It does not indicate that the instance is ready or that log delivery for the workspace is enabled.</td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// InitTelemetryStoreInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// InitTelemetryStoreInstanceResponse
        /// </returns>
        public async Task<InitTelemetryStoreInstanceResponse> InitTelemetryStoreInstanceAsync(InitTelemetryStoreInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await InitTelemetryStoreInstanceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API Key authentication credentials.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApiKeysRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListApiKeysResponse
        /// </returns>
        public ListApiKeysResponse ListApiKeysWithOptions(ListApiKeysRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApiKeyId))
            {
                query["apiKeyId"] = request.ApiKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Order))
            {
                query["order"] = request.Order;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["orderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListApiKeys",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListApiKeysResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API Key authentication credentials.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApiKeysRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListApiKeysResponse
        /// </returns>
        public async Task<ListApiKeysResponse> ListApiKeysWithOptionsAsync(ListApiKeysRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApiKeyId))
            {
                query["apiKeyId"] = request.ApiKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Order))
            {
                query["order"] = request.Order;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderBy))
            {
                query["orderBy"] = request.OrderBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListApiKeys",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListApiKeysResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API Key authentication credentials.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApiKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// ListApiKeysResponse
        /// </returns>
        public ListApiKeysResponse ListApiKeys(ListApiKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListApiKeysWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of API Key authentication credentials.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListApiKeysRequest
        /// </param>
        /// 
        /// <returns>
        /// ListApiKeysResponse
        /// </returns>
        public async Task<ListApiKeysResponse> ListApiKeysAsync(ListApiKeysRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListApiKeysWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model throttling configurations for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelLimitsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelLimitsResponse
        /// </returns>
        public ListModelLimitsResponse ListModelLimitsWithOptions(ListModelLimitsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModelLimits",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/limits",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelLimitsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model throttling configurations for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelLimitsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelLimitsResponse
        /// </returns>
        public async Task<ListModelLimitsResponse> ListModelLimitsWithOptionsAsync(ListModelLimitsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModelLimits",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/limits",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelLimitsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model throttling configurations for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelLimitsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelLimitsResponse
        /// </returns>
        public ListModelLimitsResponse ListModelLimits(ListModelLimitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListModelLimitsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the model throttling configurations for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelLimitsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelLimitsResponse
        /// </returns>
        public async Task<ListModelLimitsResponse> ListModelLimitsAsync(ListModelLimitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListModelLimitsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries model authorizations in a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Specify the workspace to query by using <c>workspaceId</c> (required and cannot be empty).</description></item>
        /// <item><description>Uses token-based pagination: <c>nextToken</c> is a string offset and is not required for the first page. The default value of <c>maxResults</c> is 20. If the value exceeds the upper limit, the <c>InvalidParameter.maxResults</c> error is returned.</description></item>
        /// <item><description><c>authorizationScope</c> controls the query dimension: <c>AUTHORIZED</c> specifies models that are authorized for the specified action, and <c>AUTHORIZABLE</c> specifies all authorizable directories.</description></item>
        /// <item><description><c>modelAction</c> specifies the authorization action dimension. Currently, only <c>INFERENCE</c> is supported. If this parameter is left empty, the default value <c>INFERENCE</c> is used.</description></item>
        /// <item><description><c>filter</c> supports filtering by <c>name</c> (fuzzy match for model and name) or <c>model</c> (exact match for a single model).</description></item>
        /// <item><description>Returns <c>TokenBasedPage</c>, which contains the authorization status (inference, fine-tuning, and deployment) and throttling information for each model.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelPermissionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelPermissionsResponse
        /// </returns>
        public ListModelPermissionsResponse ListModelPermissionsWithOptions(ListModelPermissionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationScope))
            {
                query["authorizationScope"] = request.AuthorizationScope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                query["filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelAction))
            {
                query["modelAction"] = request.ModelAction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModelPermissions",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/permissions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelPermissionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries model authorizations in a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Specify the workspace to query by using <c>workspaceId</c> (required and cannot be empty).</description></item>
        /// <item><description>Uses token-based pagination: <c>nextToken</c> is a string offset and is not required for the first page. The default value of <c>maxResults</c> is 20. If the value exceeds the upper limit, the <c>InvalidParameter.maxResults</c> error is returned.</description></item>
        /// <item><description><c>authorizationScope</c> controls the query dimension: <c>AUTHORIZED</c> specifies models that are authorized for the specified action, and <c>AUTHORIZABLE</c> specifies all authorizable directories.</description></item>
        /// <item><description><c>modelAction</c> specifies the authorization action dimension. Currently, only <c>INFERENCE</c> is supported. If this parameter is left empty, the default value <c>INFERENCE</c> is used.</description></item>
        /// <item><description><c>filter</c> supports filtering by <c>name</c> (fuzzy match for model and name) or <c>model</c> (exact match for a single model).</description></item>
        /// <item><description>Returns <c>TokenBasedPage</c>, which contains the authorization status (inference, fine-tuning, and deployment) and throttling information for each model.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelPermissionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelPermissionsResponse
        /// </returns>
        public async Task<ListModelPermissionsResponse> ListModelPermissionsWithOptionsAsync(ListModelPermissionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthorizationScope))
            {
                query["authorizationScope"] = request.AuthorizationScope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Filter))
            {
                query["filter"] = request.Filter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ModelAction))
            {
                query["modelAction"] = request.ModelAction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModelPermissions",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/permissions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelPermissionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries model authorizations in a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Specify the workspace to query by using <c>workspaceId</c> (required and cannot be empty).</description></item>
        /// <item><description>Uses token-based pagination: <c>nextToken</c> is a string offset and is not required for the first page. The default value of <c>maxResults</c> is 20. If the value exceeds the upper limit, the <c>InvalidParameter.maxResults</c> error is returned.</description></item>
        /// <item><description><c>authorizationScope</c> controls the query dimension: <c>AUTHORIZED</c> specifies models that are authorized for the specified action, and <c>AUTHORIZABLE</c> specifies all authorizable directories.</description></item>
        /// <item><description><c>modelAction</c> specifies the authorization action dimension. Currently, only <c>INFERENCE</c> is supported. If this parameter is left empty, the default value <c>INFERENCE</c> is used.</description></item>
        /// <item><description><c>filter</c> supports filtering by <c>name</c> (fuzzy match for model and name) or <c>model</c> (exact match for a single model).</description></item>
        /// <item><description>Returns <c>TokenBasedPage</c>, which contains the authorization status (inference, fine-tuning, and deployment) and throttling information for each model.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelPermissionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelPermissionsResponse
        /// </returns>
        public ListModelPermissionsResponse ListModelPermissions(ListModelPermissionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListModelPermissionsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries model authorizations in a workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>Specify the workspace to query by using <c>workspaceId</c> (required and cannot be empty).</description></item>
        /// <item><description>Uses token-based pagination: <c>nextToken</c> is a string offset and is not required for the first page. The default value of <c>maxResults</c> is 20. If the value exceeds the upper limit, the <c>InvalidParameter.maxResults</c> error is returned.</description></item>
        /// <item><description><c>authorizationScope</c> controls the query dimension: <c>AUTHORIZED</c> specifies models that are authorized for the specified action, and <c>AUTHORIZABLE</c> specifies all authorizable directories.</description></item>
        /// <item><description><c>modelAction</c> specifies the authorization action dimension. Currently, only <c>INFERENCE</c> is supported. If this parameter is left empty, the default value <c>INFERENCE</c> is used.</description></item>
        /// <item><description><c>filter</c> supports filtering by <c>name</c> (fuzzy match for model and name) or <c>model</c> (exact match for a single model).</description></item>
        /// <item><description>Returns <c>TokenBasedPage</c>, which contains the authorization status (inference, fine-tuning, and deployment) and throttling information for each model.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListModelPermissionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelPermissionsResponse
        /// </returns>
        public async Task<ListModelPermissionsResponse> ListModelPermissionsAsync(ListModelPermissionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListModelPermissionsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of models.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListModelsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public ListModelsResponse ListModelsWithOptions(ListModelsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListModelsShrinkRequest request = new ListModelsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Capabilities))
            {
                request.CapabilitiesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Capabilities, "capabilities", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Features))
            {
                request.FeaturesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Features, "features", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Providers))
            {
                request.ProvidersShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Providers, "providers", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapabilitiesShrink))
            {
                query["capabilities"] = request.CapabilitiesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextWindow))
            {
                query["contextWindow"] = request.ContextWindow;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeaturesShrink))
            {
                query["features"] = request.FeaturesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProvidersShrink))
            {
                query["providers"] = request.ProvidersShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModels",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of models.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListModelsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public async Task<ListModelsResponse> ListModelsWithOptionsAsync(ListModelsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListModelsShrinkRequest request = new ListModelsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Capabilities))
            {
                request.CapabilitiesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Capabilities, "capabilities", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Features))
            {
                request.FeaturesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Features, "features", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Providers))
            {
                request.ProvidersShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Providers, "providers", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CapabilitiesShrink))
            {
                query["capabilities"] = request.CapabilitiesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContextWindow))
            {
                query["contextWindow"] = request.ContextWindow;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeaturesShrink))
            {
                query["features"] = request.FeaturesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Model))
            {
                query["model"] = request.Model;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProvidersShrink))
            {
                query["providers"] = request.ProvidersShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListModels",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListModelsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of models.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public ListModelsResponse ListModels(ListModelsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListModelsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of models.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListModelsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListModelsResponse
        /// </returns>
        public async Task<ListModelsResponse> ListModelsAsync(ListModelsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListModelsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of organization members, including seat information. Supports filtering by name, status, and seat allocation status, and supports pagination.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationMembersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationMembersResponse
        /// </returns>
        public ListOrganizationMembersResponse ListOrganizationMembersWithOptions(ListOrganizationMembersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasSeat))
            {
                query["HasSeat"] = request.HasSeat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationMembers",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/members",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationMembersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of organization members, including seat information. Supports filtering by name, status, and seat allocation status, and supports pagination.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationMembersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationMembersResponse
        /// </returns>
        public async Task<ListOrganizationMembersResponse> ListOrganizationMembersWithOptionsAsync(ListOrganizationMembersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasSeat))
            {
                query["HasSeat"] = request.HasSeat;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["Status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationMembers",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/members",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationMembersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of organization members, including seat information. Supports filtering by name, status, and seat allocation status, and supports pagination.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationMembersResponse
        /// </returns>
        public ListOrganizationMembersResponse ListOrganizationMembers(ListOrganizationMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListOrganizationMembersWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of organization members, including seat information. Supports filtering by name, status, and seat allocation status, and supports pagination.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationMembersResponse
        /// </returns>
        public async Task<ListOrganizationMembersResponse> ListOrganizationMembersAsync(ListOrganizationMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListOrganizationMembersWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of shared packages by paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListSubscriptionSharedPackagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSubscriptionSharedPackagesResponse
        /// </returns>
        public ListSubscriptionSharedPackagesResponse ListSubscriptionSharedPackagesWithOptions(ListSubscriptionSharedPackagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                query["StatusList"] = request.StatusList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSubscriptionSharedPackages",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/shared-packages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSubscriptionSharedPackagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of shared packages by paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListSubscriptionSharedPackagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSubscriptionSharedPackagesResponse
        /// </returns>
        public async Task<ListSubscriptionSharedPackagesResponse> ListSubscriptionSharedPackagesWithOptionsAsync(ListSubscriptionSharedPackagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                query["StatusList"] = request.StatusList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSubscriptionSharedPackages",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/subscription/shared-packages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSubscriptionSharedPackagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of shared packages by paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListSubscriptionSharedPackagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSubscriptionSharedPackagesResponse
        /// </returns>
        public ListSubscriptionSharedPackagesResponse ListSubscriptionSharedPackages(ListSubscriptionSharedPackagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListSubscriptionSharedPackagesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of shared packages by paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListSubscriptionSharedPackagesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSubscriptionSharedPackagesResponse
        /// </returns>
        public async Task<ListSubscriptionSharedPackagesResponse> ListSubscriptionSharedPackagesAsync(ListSubscriptionSharedPackagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListSubscriptionSharedPackagesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of workspaces.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public ListWorkspacesResponse ListWorkspacesWithOptions(ListWorkspacesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceName))
            {
                query["workspaceName"] = request.WorkspaceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspacesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of workspaces.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListWorkspacesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListWorkspacesResponse
        /// </returns>
        public async Task<ListWorkspacesResponse> ListWorkspacesWithOptionsAsync(ListWorkspacesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceName))
            {
                query["workspaceName"] = request.WorkspaceName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListWorkspaces",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/workspaces",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListWorkspacesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of workspaces.</para>
        /// </summary>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListWorkspacesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of workspaces.</para>
        /// </summary>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListWorkspacesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries budget details.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// QueryPayAsYouGoQuotaRuleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPayAsYouGoQuotaRuleResponse
        /// </returns>
        public QueryPayAsYouGoQuotaRuleResponse QueryPayAsYouGoQuotaRuleWithOptions(QueryPayAsYouGoQuotaRuleRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QueryPayAsYouGoQuotaRuleShrinkRequest request = new QueryPayAsYouGoQuotaRuleShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AccSubObjValues))
            {
                request.AccSubObjValuesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AccSubObjValues, "accSubObjValues", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjType))
            {
                query["accSubObjType"] = request.AccSubObjType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjValuesShrink))
            {
                query["accSubObjValues"] = request.AccSubObjValuesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillTime))
            {
                query["billTime"] = request.BillTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPayAsYouGoQuotaRule",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/budget/queryPayAsYouGoQuotaRule",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPayAsYouGoQuotaRuleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries budget details.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// QueryPayAsYouGoQuotaRuleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPayAsYouGoQuotaRuleResponse
        /// </returns>
        public async Task<QueryPayAsYouGoQuotaRuleResponse> QueryPayAsYouGoQuotaRuleWithOptionsAsync(QueryPayAsYouGoQuotaRuleRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            QueryPayAsYouGoQuotaRuleShrinkRequest request = new QueryPayAsYouGoQuotaRuleShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AccSubObjValues))
            {
                request.AccSubObjValuesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AccSubObjValues, "accSubObjValues", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjType))
            {
                query["accSubObjType"] = request.AccSubObjType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjValuesShrink))
            {
                query["accSubObjValues"] = request.AccSubObjValuesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillTime))
            {
                query["billTime"] = request.BillTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPayAsYouGoQuotaRule",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/budget/queryPayAsYouGoQuotaRule",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPayAsYouGoQuotaRuleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries budget details.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPayAsYouGoQuotaRuleRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPayAsYouGoQuotaRuleResponse
        /// </returns>
        public QueryPayAsYouGoQuotaRuleResponse QueryPayAsYouGoQuotaRule(QueryPayAsYouGoQuotaRuleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryPayAsYouGoQuotaRuleWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries budget details.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryPayAsYouGoQuotaRuleRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPayAsYouGoQuotaRuleResponse
        /// </returns>
        public async Task<QueryPayAsYouGoQuotaRuleResponse> QueryPayAsYouGoQuotaRuleAsync(QueryPayAsYouGoQuotaRuleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryPayAsYouGoQuotaRuleWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes organization members. Before removal, checks whether the member holds a seat. If the member holds a seat, the removal is rejected.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveOrganizationMemberResponse
        /// </returns>
        public RemoveOrganizationMemberResponse RemoveOrganizationMemberWithOptions(RemoveOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-removals",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveOrganizationMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes organization members. Before removal, checks whether the member holds a seat. If the member holds a seat, the removal is rejected.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveOrganizationMemberResponse
        /// </returns>
        public async Task<RemoveOrganizationMemberResponse> RemoveOrganizationMemberWithOptionsAsync(RemoveOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Locale))
            {
                query["Locale"] = request.Locale;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/member-removals",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveOrganizationMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes organization members. Before removal, checks whether the member holds a seat. If the member holds a seat, the removal is rejected.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveOrganizationMemberResponse
        /// </returns>
        public RemoveOrganizationMemberResponse RemoveOrganizationMember(RemoveOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RemoveOrganizationMemberWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes organization members. Before removal, checks whether the member holds a seat. If the member holds a seat, the removal is rejected.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveOrganizationMemberResponse
        /// </returns>
        public async Task<RemoveOrganizationMemberResponse> RemoveOrganizationMemberAsync(RemoveOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RemoveOrganizationMemberWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ResetApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResetApiKeyResponse
        /// </returns>
        public ResetApiKeyResponse ResetApiKeyWithOptions(string apiKeyId, ResetApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ResetApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/reset",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResetApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ResetApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ResetApiKeyResponse
        /// </returns>
        public async Task<ResetApiKeyResponse> ResetApiKeyWithOptionsAsync(string apiKeyId, ResetApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ResetApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId) + "/reset",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ResetApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ResetApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// ResetApiKeyResponse
        /// </returns>
        public ResetApiKeyResponse ResetApiKey(string apiKeyId, ResetApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ResetApiKeyWithOptions(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets an API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ResetApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// ResetApiKeyResponse
        /// </returns>
        public async Task<ResetApiKeyResponse> ResetApiKeyAsync(string apiKeyId, ResetApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ResetApiKeyWithOptionsAsync(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes the TokenPlan member invitation link.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenPlanInviteLinkResponse
        /// </returns>
        public RevokeTokenPlanInviteLinkResponse RevokeTokenPlanInviteLinkWithOptions(RevokeTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/revoke",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RevokeTokenPlanInviteLinkResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes the TokenPlan member invitation link.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenPlanInviteLinkRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<RevokeTokenPlanInviteLinkResponse> RevokeTokenPlanInviteLinkWithOptionsAsync(RevokeTokenPlanInviteLinkRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeTokenPlanInviteLink",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/link/revoke",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RevokeTokenPlanInviteLinkResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes the TokenPlan member invitation link.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenPlanInviteLinkResponse
        /// </returns>
        public RevokeTokenPlanInviteLinkResponse RevokeTokenPlanInviteLink(RevokeTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RevokeTokenPlanInviteLinkWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes the TokenPlan member invitation link.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenPlanInviteLinkRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenPlanInviteLinkResponse
        /// </returns>
        public async Task<RevokeTokenPlanInviteLinkResponse> RevokeTokenPlanInviteLinkAsync(RevokeTokenPlanInviteLinkRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RevokeTokenPlanInviteLinkWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the UAC API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RotateTokenPlanKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RotateTokenPlanKeyResponse
        /// </returns>
        public RotateTokenPlanKeyResponse RotateTokenPlanKeyWithOptions(RotateTokenPlanKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApiKeyId))
            {
                query["ApiKeyId"] = request.ApiKeyId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RotateTokenPlanKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/api-key-rotations",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RotateTokenPlanKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the UAC API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RotateTokenPlanKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RotateTokenPlanKeyResponse
        /// </returns>
        public async Task<RotateTokenPlanKeyResponse> RotateTokenPlanKeyWithOptionsAsync(RotateTokenPlanKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApiKeyId))
            {
                query["ApiKeyId"] = request.ApiKeyId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RotateTokenPlanKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/api-key-rotations",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RotateTokenPlanKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the UAC API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RotateTokenPlanKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// RotateTokenPlanKeyResponse
        /// </returns>
        public RotateTokenPlanKeyResponse RotateTokenPlanKey(RotateTokenPlanKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RotateTokenPlanKeyWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Resets the UAC API key.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Only the API key changes. The API key ID remains unchanged.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RotateTokenPlanKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// RotateTokenPlanKeyResponse
        /// </returns>
        public async Task<RotateTokenPlanKeyResponse> RotateTokenPlanKeyAsync(RotateTokenPlanKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RotateTokenPlanKeyWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a budget.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// SetPayAsYouGoQuotaRuleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetPayAsYouGoQuotaRuleResponse
        /// </returns>
        public SetPayAsYouGoQuotaRuleResponse SetPayAsYouGoQuotaRuleWithOptions(SetPayAsYouGoQuotaRuleRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SetPayAsYouGoQuotaRuleShrinkRequest request = new SetPayAsYouGoQuotaRuleShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AccSubObjValues))
            {
                request.AccSubObjValuesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AccSubObjValues, "accSubObjValues", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjType))
            {
                query["accSubObjType"] = request.AccSubObjType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjValuesShrink))
            {
                query["accSubObjValues"] = request.AccSubObjValuesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlertStatus))
            {
                query["alertStatus"] = request.AlertStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlertThresholdAmount))
            {
                query["alertThresholdAmount"] = request.AlertThresholdAmount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThresholdAmount))
            {
                query["thresholdAmount"] = request.ThresholdAmount;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetPayAsYouGoQuotaRule",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/budget/setPayAsYouGoQuotaRule",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetPayAsYouGoQuotaRuleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a budget.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// SetPayAsYouGoQuotaRuleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetPayAsYouGoQuotaRuleResponse
        /// </returns>
        public async Task<SetPayAsYouGoQuotaRuleResponse> SetPayAsYouGoQuotaRuleWithOptionsAsync(SetPayAsYouGoQuotaRuleRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            SetPayAsYouGoQuotaRuleShrinkRequest request = new SetPayAsYouGoQuotaRuleShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.AccSubObjValues))
            {
                request.AccSubObjValuesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.AccSubObjValues, "accSubObjValues", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjType))
            {
                query["accSubObjType"] = request.AccSubObjType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccSubObjValuesShrink))
            {
                query["accSubObjValues"] = request.AccSubObjValuesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlertStatus))
            {
                query["alertStatus"] = request.AlertStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AlertThresholdAmount))
            {
                query["alertThresholdAmount"] = request.AlertThresholdAmount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ThresholdAmount))
            {
                query["thresholdAmount"] = request.ThresholdAmount;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetPayAsYouGoQuotaRule",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/budget/setPayAsYouGoQuotaRule",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetPayAsYouGoQuotaRuleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a budget.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetPayAsYouGoQuotaRuleRequest
        /// </param>
        /// 
        /// <returns>
        /// SetPayAsYouGoQuotaRuleResponse
        /// </returns>
        public SetPayAsYouGoQuotaRuleResponse SetPayAsYouGoQuotaRule(SetPayAsYouGoQuotaRuleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SetPayAsYouGoQuotaRuleWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a budget.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetPayAsYouGoQuotaRuleRequest
        /// </param>
        /// 
        /// <returns>
        /// SetPayAsYouGoQuotaRuleResponse
        /// </returns>
        public async Task<SetPayAsYouGoQuotaRuleResponse> SetPayAsYouGoQuotaRuleAsync(SetPayAsYouGoQuotaRuleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SetPayAsYouGoQuotaRuleWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the member invitation settings for a TokenPlan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public SetTokenPlanOrgInviteConfigResponse SetTokenPlanOrgInviteConfigWithOptions(SetTokenPlanOrgInviteConfigRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DefaultRoleId))
            {
                query["DefaultRoleId"] = request.DefaultRoleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatAssignStrategy))
            {
                query["SeatAssignStrategy"] = request.SeatAssignStrategy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetTokenPlanOrgInviteConfig",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/config/set",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetTokenPlanOrgInviteConfigResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the member invitation settings for a TokenPlan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public async Task<SetTokenPlanOrgInviteConfigResponse> SetTokenPlanOrgInviteConfigWithOptionsAsync(SetTokenPlanOrgInviteConfigRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DefaultRoleId))
            {
                query["DefaultRoleId"] = request.DefaultRoleId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SeatAssignStrategy))
            {
                query["SeatAssignStrategy"] = request.SeatAssignStrategy;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetTokenPlanOrgInviteConfig",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/invite/config/set",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SetTokenPlanOrgInviteConfigResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the member invitation settings for a TokenPlan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// SetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public SetTokenPlanOrgInviteConfigResponse SetTokenPlanOrgInviteConfig(SetTokenPlanOrgInviteConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SetTokenPlanOrgInviteConfigWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Configures the member invitation settings for a TokenPlan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetTokenPlanOrgInviteConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// SetTokenPlanOrgInviteConfigResponse
        /// </returns>
        public async Task<SetTokenPlanOrgInviteConfigResponse> SetTokenPlanOrgInviteConfigAsync(SetTokenPlanOrgInviteConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SetTokenPlanOrgInviteConfigWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateApiKeyResponse
        /// </returns>
        public UpdateApiKeyResponse UpdateApiKeyWithOptions(string apiKeyId, UpdateApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Auth))
            {
                body["auth"] = request.Auth;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateApiKeyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateApiKeyRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateApiKeyResponse
        /// </returns>
        public async Task<UpdateApiKeyResponse> UpdateApiKeyWithOptionsAsync(string apiKeyId, UpdateApiKeyRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["description"] = request.Description;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Auth))
            {
                body["auth"] = request.Auth;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateApiKey",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/apikeys/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(apiKeyId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateApiKeyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateApiKeyResponse
        /// </returns>
        public UpdateApiKeyResponse UpdateApiKey(string apiKeyId, UpdateApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateApiKeyWithOptions(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the information of an API key.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateApiKeyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateApiKeyResponse
        /// </returns>
        public async Task<UpdateApiKeyResponse> UpdateApiKeyAsync(string apiKeyId, UpdateApiKeyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateApiKeyWithOptionsAsync(apiKeyId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model throttling settings for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UpdateModelLimitsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelLimitsResponse
        /// </returns>
        public UpdateModelLimitsResponse UpdateModelLimitsWithOptions(UpdateModelLimitsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateModelLimitsShrinkRequest request = new UpdateModelLimitsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.WorkspaceLimits))
            {
                request.WorkspaceLimitsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.WorkspaceLimits, "workspaceLimits", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                body["workspaceId"] = request.WorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceLimitsShrink))
            {
                body["workspaceLimits"] = request.WorkspaceLimitsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateModelLimits",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/limits",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateModelLimitsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model throttling settings for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// UpdateModelLimitsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelLimitsResponse
        /// </returns>
        public async Task<UpdateModelLimitsResponse> UpdateModelLimitsWithOptionsAsync(UpdateModelLimitsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            UpdateModelLimitsShrinkRequest request = new UpdateModelLimitsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.WorkspaceLimits))
            {
                request.WorkspaceLimitsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.WorkspaceLimits, "workspaceLimits", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                body["workspaceId"] = request.WorkspaceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceLimitsShrink))
            {
                body["workspaceLimits"] = request.WorkspaceLimitsShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateModelLimits",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/limits",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateModelLimitsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model throttling settings for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelLimitsRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelLimitsResponse
        /// </returns>
        public UpdateModelLimitsResponse UpdateModelLimits(UpdateModelLimitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateModelLimitsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model throttling settings for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelLimitsRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelLimitsResponse
        /// </returns>
        public async Task<UpdateModelLimitsResponse> UpdateModelLimitsAsync(UpdateModelLimitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateModelLimitsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model authorization for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelPermissionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelPermissionsResponse
        /// </returns>
        public UpdateModelPermissionsResponse UpdateModelPermissionsWithOptions(UpdateModelPermissionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessAllEntities))
            {
                body["accessAllEntities"] = request.AccessAllEntities;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Models))
            {
                body["models"] = request.Models;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                body["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateModelPermissions",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/permissions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateModelPermissionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model authorization for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelPermissionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelPermissionsResponse
        /// </returns>
        public async Task<UpdateModelPermissionsResponse> UpdateModelPermissionsWithOptionsAsync(UpdateModelPermissionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccessAllEntities))
            {
                body["accessAllEntities"] = request.AccessAllEntities;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Models))
            {
                body["models"] = request.Models;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                body["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateModelPermissions",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/modelstudio/models/permissions",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateModelPermissionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model authorization for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelPermissionsRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelPermissionsResponse
        /// </returns>
        public UpdateModelPermissionsResponse UpdateModelPermissions(UpdateModelPermissionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateModelPermissionsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the model authorization for a workspace.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateModelPermissionsRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateModelPermissionsResponse
        /// </returns>
        public async Task<UpdateModelPermissionsResponse> UpdateModelPermissionsAsync(UpdateModelPermissionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateModelPermissionsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the organization information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationResponse
        /// </returns>
        public UpdateOrganizationResponse UpdateOrganizationWithOptions(UpdateOrganizationRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOrganization",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOrganizationResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the organization information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationResponse
        /// </returns>
        public async Task<UpdateOrganizationResponse> UpdateOrganizationWithOptionsAsync(UpdateOrganizationRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                query["Description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["Name"] = request.Name;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOrganization",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOrganizationResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the organization information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationResponse
        /// </returns>
        public UpdateOrganizationResponse UpdateOrganization(UpdateOrganizationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateOrganizationWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the organization information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationResponse
        /// </returns>
        public async Task<UpdateOrganizationResponse> UpdateOrganizationAsync(UpdateOrganizationRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateOrganizationWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the roles of organization members.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationMemberResponse
        /// </returns>
        public UpdateOrganizationMemberResponse UpdateOrganizationMemberWithOptions(UpdateOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewRoleCode))
            {
                query["NewRoleCode"] = request.NewRoleCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/members/update",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOrganizationMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the roles of organization members.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationMemberRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationMemberResponse
        /// </returns>
        public async Task<UpdateOrganizationMemberResponse> UpdateOrganizationMemberWithOptionsAsync(UpdateOrganizationMemberRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountIds))
            {
                query["AccountIds"] = request.AccountIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NewRoleCode))
            {
                query["NewRoleCode"] = request.NewRoleCode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateOrganizationMember",
                Version = "2026-02-10",
                Protocol = "HTTPS",
                Pathname = "/tokenplan/organization/members/update",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateOrganizationMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the roles of organization members.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationMemberResponse
        /// </returns>
        public UpdateOrganizationMemberResponse UpdateOrganizationMember(UpdateOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateOrganizationMemberWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the roles of organization members.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateOrganizationMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateOrganizationMemberResponse
        /// </returns>
        public async Task<UpdateOrganizationMemberResponse> UpdateOrganizationMemberAsync(UpdateOrganizationMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateOrganizationMemberWithOptionsAsync(request, headers, runtime);
        }

    }
}
