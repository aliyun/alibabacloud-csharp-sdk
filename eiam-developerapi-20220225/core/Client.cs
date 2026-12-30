// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Eiam_developerapi20220225.Models;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            string uaInitialEndpoint_ = this._endpoint;
            this._productId = "Eiam-developerapi";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("eiam-developerapi", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Adds an EIAM account to multiple EIAM organizations as subordinate organizations. If the account already belongs to the specified organizations, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUserToOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// AddUserToOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddUserToOrganizationalUnitsResponse
        /// </returns>
        public AddUserToOrganizationalUnitsResponse AddUserToOrganizationalUnitsWithOptions(string instanceId, string applicationId, string userId, AddUserToOrganizationalUnitsRequest request, AddUserToOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitIds))
            {
                body["organizationalUnitIds"] = request.OrganizationalUnitIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddUserToOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/addUserToOrganizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddUserToOrganizationalUnitsResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an EIAM account to multiple EIAM organizations as subordinate organizations. If the account already belongs to the specified organizations, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUserToOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// AddUserToOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddUserToOrganizationalUnitsResponse
        /// </returns>
        public async Task<AddUserToOrganizationalUnitsResponse> AddUserToOrganizationalUnitsWithOptionsAsync(string instanceId, string applicationId, string userId, AddUserToOrganizationalUnitsRequest request, AddUserToOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitIds))
            {
                body["organizationalUnitIds"] = request.OrganizationalUnitIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddUserToOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/addUserToOrganizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddUserToOrganizationalUnitsResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an EIAM account to multiple EIAM organizations as subordinate organizations. If the account already belongs to the specified organizations, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUserToOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// AddUserToOrganizationalUnitsResponse
        /// </returns>
        public AddUserToOrganizationalUnitsResponse AddUserToOrganizationalUnits(string instanceId, string applicationId, string userId, AddUserToOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AddUserToOrganizationalUnitsHeaders headers = new AddUserToOrganizationalUnitsHeaders();
            return AddUserToOrganizationalUnitsWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds an EIAM account to multiple EIAM organizations as subordinate organizations. If the account already belongs to the specified organizations, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUserToOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// AddUserToOrganizationalUnitsResponse
        /// </returns>
        public async Task<AddUserToOrganizationalUnitsResponse> AddUserToOrganizationalUnitsAsync(string instanceId, string applicationId, string userId, AddUserToOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AddUserToOrganizationalUnitsHeaders headers = new AddUserToOrganizationalUnitsHeaders();
            return await AddUserToOrganizationalUnitsWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds multiple EIAM accounts to an EIAM group. If an account already belongs to the group, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUsersToGroupRequest
        /// </param>
        /// <param name="headers">
        /// AddUsersToGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddUsersToGroupResponse
        /// </returns>
        public AddUsersToGroupResponse AddUsersToGroupWithOptions(string instanceId, string applicationId, string groupId, AddUsersToGroupRequest request, AddUsersToGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserIds))
            {
                body["userIds"] = request.UserIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddUsersToGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/addUsersToGroup",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddUsersToGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds multiple EIAM accounts to an EIAM group. If an account already belongs to the group, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUsersToGroupRequest
        /// </param>
        /// <param name="headers">
        /// AddUsersToGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// AddUsersToGroupResponse
        /// </returns>
        public async Task<AddUsersToGroupResponse> AddUsersToGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, AddUsersToGroupRequest request, AddUsersToGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserIds))
            {
                body["userIds"] = request.UserIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "AddUsersToGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/addUsersToGroup",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<AddUsersToGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds multiple EIAM accounts to an EIAM group. If an account already belongs to the group, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUsersToGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// AddUsersToGroupResponse
        /// </returns>
        public AddUsersToGroupResponse AddUsersToGroup(string instanceId, string applicationId, string groupId, AddUsersToGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AddUsersToGroupHeaders headers = new AddUsersToGroupHeaders();
            return AddUsersToGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds multiple EIAM accounts to an EIAM group. If an account already belongs to the group, no update is performed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// AddUsersToGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// AddUsersToGroupResponse
        /// </returns>
        public async Task<AddUsersToGroupResponse> AddUsersToGroupAsync(string instanceId, string applicationId, string groupId, AddUsersToGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AddUsersToGroupHeaders headers = new AddUsersToGroupHeaders();
            return await AddUsersToGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGroupRequest
        /// </param>
        /// <param name="headers">
        /// CreateGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGroupResponse
        /// </returns>
        public CreateGroupResponse CreateGroupWithOptions(string instanceId, string applicationId, CreateGroupRequest request, CreateGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupExternalId))
            {
                body["groupExternalId"] = request.GroupExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                body["groupName"] = request.GroupName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGroupRequest
        /// </param>
        /// <param name="headers">
        /// CreateGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateGroupResponse
        /// </returns>
        public async Task<CreateGroupResponse> CreateGroupWithOptionsAsync(string instanceId, string applicationId, CreateGroupRequest request, CreateGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupExternalId))
            {
                body["groupExternalId"] = request.GroupExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                body["groupName"] = request.GroupName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGroupResponse
        /// </returns>
        public CreateGroupResponse CreateGroup(string instanceId, string applicationId, CreateGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateGroupHeaders headers = new CreateGroupHeaders();
            return CreateGroupWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateGroupResponse
        /// </returns>
        public async Task<CreateGroupResponse> CreateGroupAsync(string instanceId, string applicationId, CreateGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateGroupHeaders headers = new CreateGroupHeaders();
            return await CreateGroupWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an organizational unit under a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// CreateOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOrganizationalUnitResponse
        /// </returns>
        public CreateOrganizationalUnitResponse CreateOrganizationalUnitWithOptions(string instanceId, string applicationId, CreateOrganizationalUnitRequest request, CreateOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitExternalId))
            {
                body["organizationalUnitExternalId"] = request.OrganizationalUnitExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitName))
            {
                body["organizationalUnitName"] = request.OrganizationalUnitName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                body["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOrganizationalUnitResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an organizational unit under a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// CreateOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateOrganizationalUnitResponse
        /// </returns>
        public async Task<CreateOrganizationalUnitResponse> CreateOrganizationalUnitWithOptionsAsync(string instanceId, string applicationId, CreateOrganizationalUnitRequest request, CreateOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitExternalId))
            {
                body["organizationalUnitExternalId"] = request.OrganizationalUnitExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitName))
            {
                body["organizationalUnitName"] = request.OrganizationalUnitName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                body["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateOrganizationalUnitResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an organizational unit under a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOrganizationalUnitResponse
        /// </returns>
        public CreateOrganizationalUnitResponse CreateOrganizationalUnit(string instanceId, string applicationId, CreateOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateOrganizationalUnitHeaders headers = new CreateOrganizationalUnitHeaders();
            return CreateOrganizationalUnitWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an organizational unit under a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateOrganizationalUnitResponse
        /// </returns>
        public async Task<CreateOrganizationalUnitResponse> CreateOrganizationalUnitAsync(string instanceId, string applicationId, CreateOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateOrganizationalUnitHeaders headers = new CreateOrganizationalUnitHeaders();
            return await CreateOrganizationalUnitWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an EIAM account in a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateUserRequest
        /// </param>
        /// <param name="headers">
        /// CreateUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUserResponse
        /// </returns>
        public CreateUserResponse CreateUserWithOptions(string instanceId, string applicationId, CreateUserRequest request, CreateUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomFields))
            {
                body["customFields"] = request.CustomFields;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmailVerified))
            {
                body["emailVerified"] = request.EmailVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                body["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PasswordInitializationConfig))
            {
                body["passwordInitializationConfig"] = request.PasswordInitializationConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberVerified))
            {
                body["phoneNumberVerified"] = request.PhoneNumberVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneRegion))
            {
                body["phoneRegion"] = request.PhoneRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryOrganizationalUnitId))
            {
                body["primaryOrganizationalUnitId"] = request.PrimaryOrganizationalUnitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserExternalId))
            {
                body["userExternalId"] = request.UserExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an EIAM account in a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateUserRequest
        /// </param>
        /// <param name="headers">
        /// CreateUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUserResponse
        /// </returns>
        public async Task<CreateUserResponse> CreateUserWithOptionsAsync(string instanceId, string applicationId, CreateUserRequest request, CreateUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomFields))
            {
                body["customFields"] = request.CustomFields;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmailVerified))
            {
                body["emailVerified"] = request.EmailVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                body["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PasswordInitializationConfig))
            {
                body["passwordInitializationConfig"] = request.PasswordInitializationConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberVerified))
            {
                body["phoneNumberVerified"] = request.PhoneNumberVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneRegion))
            {
                body["phoneRegion"] = request.PhoneRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PrimaryOrganizationalUnitId))
            {
                body["primaryOrganizationalUnitId"] = request.PrimaryOrganizationalUnitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserExternalId))
            {
                body["userExternalId"] = request.UserExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an EIAM account in a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateUserRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUserResponse
        /// </returns>
        public CreateUserResponse CreateUser(string instanceId, string applicationId, CreateUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUserHeaders headers = new CreateUserHeaders();
            return CreateUserWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an EIAM account in a specified organization.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateUserRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUserResponse
        /// </returns>
        public async Task<CreateUserResponse> CreateUserAsync(string instanceId, string applicationId, CreateUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUserHeaders headers = new CreateUserHeaders();
            return await CreateUserWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account-specific credential.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the access token has the permission to manage static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:manage</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUserExclusiveCredentialRequest
        /// </param>
        /// <param name="headers">
        /// CreateUserExclusiveCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUserExclusiveCredentialResponse
        /// </returns>
        public CreateUserExclusiveCredentialResponse CreateUserExclusiveCredentialWithOptions(string instanceId, CreateUserExclusiveCredentialRequest request, CreateUserExclusiveCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialContent))
            {
                body["credentialContent"] = request.CredentialContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialExternalId))
            {
                body["credentialExternalId"] = request.CredentialExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialIdentifier))
            {
                body["credentialIdentifier"] = request.CredentialIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialName))
            {
                body["credentialName"] = request.CredentialName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialScenarioLabel))
            {
                body["credentialScenarioLabel"] = request.CredentialScenarioLabel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                body["credentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReturnCiphertext))
            {
                body["returnCiphertext"] = request.ReturnCiphertext;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUserExclusiveCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/credentials/_/actions/createUserExclusive",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUserExclusiveCredentialResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account-specific credential.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the access token has the permission to manage static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:manage</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUserExclusiveCredentialRequest
        /// </param>
        /// <param name="headers">
        /// CreateUserExclusiveCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUserExclusiveCredentialResponse
        /// </returns>
        public async Task<CreateUserExclusiveCredentialResponse> CreateUserExclusiveCredentialWithOptionsAsync(string instanceId, CreateUserExclusiveCredentialRequest request, CreateUserExclusiveCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialContent))
            {
                body["credentialContent"] = request.CredentialContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialExternalId))
            {
                body["credentialExternalId"] = request.CredentialExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialIdentifier))
            {
                body["credentialIdentifier"] = request.CredentialIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialName))
            {
                body["credentialName"] = request.CredentialName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialScenarioLabel))
            {
                body["credentialScenarioLabel"] = request.CredentialScenarioLabel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialType))
            {
                body["credentialType"] = request.CredentialType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReturnCiphertext))
            {
                body["returnCiphertext"] = request.ReturnCiphertext;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUserExclusiveCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/credentials/_/actions/createUserExclusive",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUserExclusiveCredentialResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account-specific credential.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the access token has the permission to manage static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:manage</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUserExclusiveCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUserExclusiveCredentialResponse
        /// </returns>
        public CreateUserExclusiveCredentialResponse CreateUserExclusiveCredential(string instanceId, CreateUserExclusiveCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUserExclusiveCredentialHeaders headers = new CreateUserExclusiveCredentialHeaders();
            return CreateUserExclusiveCredentialWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates an account-specific credential.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the access token has the permission to manage static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:manage</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUserExclusiveCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUserExclusiveCredentialResponse
        /// </returns>
        public async Task<CreateUserExclusiveCredentialResponse> CreateUserExclusiveCredentialAsync(string instanceId, CreateUserExclusiveCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUserExclusiveCredentialHeaders headers = new CreateUserExclusiveCredentialHeaders();
            return await CreateUserExclusiveCredentialWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGroupRequest
        /// </param>
        /// <param name="headers">
        /// DeleteGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGroupResponse
        /// </returns>
        public DeleteGroupResponse DeleteGroupWithOptions(string instanceId, string applicationId, string groupId, DeleteGroupRequest request, DeleteGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGroupRequest
        /// </param>
        /// <param name="headers">
        /// DeleteGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteGroupResponse
        /// </returns>
        public async Task<DeleteGroupResponse> DeleteGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, DeleteGroupRequest request, DeleteGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGroupResponse
        /// </returns>
        public DeleteGroupResponse DeleteGroup(string instanceId, string applicationId, string groupId, DeleteGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteGroupHeaders headers = new DeleteGroupHeaders();
            return DeleteGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteGroupResponse
        /// </returns>
        public async Task<DeleteGroupResponse> DeleteGroupAsync(string instanceId, string applicationId, string groupId, DeleteGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteGroupHeaders headers = new DeleteGroupHeaders();
            return await DeleteGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// DeleteOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOrganizationalUnitResponse
        /// </returns>
        public DeleteOrganizationalUnitResponse DeleteOrganizationalUnitWithOptions(string instanceId, string applicationId, string organizationalUnitId, DeleteOrganizationalUnitRequest request, DeleteOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteOrganizationalUnitResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// DeleteOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteOrganizationalUnitResponse
        /// </returns>
        public async Task<DeleteOrganizationalUnitResponse> DeleteOrganizationalUnitWithOptionsAsync(string instanceId, string applicationId, string organizationalUnitId, DeleteOrganizationalUnitRequest request, DeleteOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteOrganizationalUnitResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOrganizationalUnitResponse
        /// </returns>
        public DeleteOrganizationalUnitResponse DeleteOrganizationalUnit(string instanceId, string applicationId, string organizationalUnitId, DeleteOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteOrganizationalUnitHeaders headers = new DeleteOrganizationalUnitHeaders();
            return DeleteOrganizationalUnitWithOptions(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteOrganizationalUnitResponse
        /// </returns>
        public async Task<DeleteOrganizationalUnitResponse> DeleteOrganizationalUnitAsync(string instanceId, string applicationId, string organizationalUnitId, DeleteOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteOrganizationalUnitHeaders headers = new DeleteOrganizationalUnitHeaders();
            return await DeleteOrganizationalUnitWithOptionsAsync(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteUserRequest
        /// </param>
        /// <param name="headers">
        /// DeleteUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUserResponse
        /// </returns>
        public DeleteUserResponse DeleteUserWithOptions(string instanceId, string applicationId, string userId, DeleteUserRequest request, DeleteUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteUserRequest
        /// </param>
        /// <param name="headers">
        /// DeleteUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUserResponse
        /// </returns>
        public async Task<DeleteUserResponse> DeleteUserWithOptionsAsync(string instanceId, string applicationId, string userId, DeleteUserRequest request, DeleteUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "DELETE",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DeleteUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteUserResponse
        /// </returns>
        public DeleteUserResponse DeleteUser(string instanceId, string applicationId, string userId, DeleteUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUserHeaders headers = new DeleteUserHeaders();
            return DeleteUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteUserResponse
        /// </returns>
        public async Task<DeleteUserResponse> DeleteUserAsync(string instanceId, string applicationId, string userId, DeleteUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUserHeaders headers = new DeleteUserHeaders();
            return await DeleteUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableUserRequest
        /// </param>
        /// <param name="headers">
        /// DisableUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableUserResponse
        /// </returns>
        public DisableUserResponse DisableUserWithOptions(string instanceId, string applicationId, string userId, DisableUserRequest request, DisableUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/disable",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DisableUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableUserRequest
        /// </param>
        /// <param name="headers">
        /// DisableUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DisableUserResponse
        /// </returns>
        public async Task<DisableUserResponse> DisableUserWithOptionsAsync(string instanceId, string applicationId, string userId, DisableUserRequest request, DisableUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DisableUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/disable",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<DisableUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableUserResponse
        /// </returns>
        public DisableUserResponse DisableUser(string instanceId, string applicationId, string userId, DisableUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DisableUserHeaders headers = new DisableUserHeaders();
            return DisableUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Disables an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DisableUserRequest
        /// </param>
        /// 
        /// <returns>
        /// DisableUserResponse
        /// </returns>
        public async Task<DisableUserResponse> DisableUserAsync(string instanceId, string applicationId, string userId, DisableUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DisableUserHeaders headers = new DisableUserHeaders();
            return await DisableUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableUserRequest
        /// </param>
        /// <param name="headers">
        /// EnableUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableUserResponse
        /// </returns>
        public EnableUserResponse EnableUserWithOptions(string instanceId, string applicationId, string userId, EnableUserRequest request, EnableUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/enable",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<EnableUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableUserRequest
        /// </param>
        /// <param name="headers">
        /// EnableUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// EnableUserResponse
        /// </returns>
        public async Task<EnableUserResponse> EnableUserWithOptionsAsync(string instanceId, string applicationId, string userId, EnableUserRequest request, EnableUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "EnableUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/enable",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<EnableUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableUserRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableUserResponse
        /// </returns>
        public EnableUserResponse EnableUser(string instanceId, string applicationId, string userId, EnableUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            EnableUserHeaders headers = new EnableUserHeaders();
            return EnableUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Enables a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// EnableUserRequest
        /// </param>
        /// 
        /// <returns>
        /// EnableUserResponse
        /// </returns>
        public async Task<EnableUserResponse> EnableUserAsync(string instanceId, string applicationId, string userId, EnableUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            EnableUserHeaders headers = new EnableUserHeaders();
            return await EnableUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a valid OAuth authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application in IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchOAuthAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// FetchOAuthAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchOAuthAuthenticationTokenResponse
        /// </returns>
        public FetchOAuthAuthenticationTokenResponse FetchOAuthAuthenticationTokenWithOptions(string instanceId, FetchOAuthAuthenticationTokenRequest request, FetchOAuthAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomParameters))
            {
                body["customParameters"] = request.CustomParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ForceAuthentication))
            {
                body["forceAuthentication"] = request.ForceAuthentication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchOAuthAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/fetchOAuthAccessToken",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchOAuthAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a valid OAuth authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application in IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchOAuthAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// FetchOAuthAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchOAuthAuthenticationTokenResponse
        /// </returns>
        public async Task<FetchOAuthAuthenticationTokenResponse> FetchOAuthAuthenticationTokenWithOptionsAsync(string instanceId, FetchOAuthAuthenticationTokenRequest request, FetchOAuthAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomParameters))
            {
                body["customParameters"] = request.CustomParameters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ForceAuthentication))
            {
                body["forceAuthentication"] = request.ForceAuthentication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchOAuthAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/fetchOAuthAccessToken",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchOAuthAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a valid OAuth authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application in IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchOAuthAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchOAuthAuthenticationTokenResponse
        /// </returns>
        public FetchOAuthAuthenticationTokenResponse FetchOAuthAuthenticationToken(string instanceId, FetchOAuthAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchOAuthAuthenticationTokenHeaders headers = new FetchOAuthAuthenticationTokenHeaders();
            return FetchOAuthAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a valid OAuth authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application in IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchOAuthAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchOAuthAuthenticationTokenResponse
        /// </returns>
        public async Task<FetchOAuthAuthenticationTokenResponse> FetchOAuthAuthenticationTokenAsync(string instanceId, FetchOAuthAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchOAuthAuthenticationTokenHeaders headers = new FetchOAuthAuthenticationTokenHeaders();
            return await FetchOAuthAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a device flow code.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateDeviceCodeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateDeviceCodeResponse
        /// </returns>
        public GenerateDeviceCodeResponse GenerateDeviceCodeWithOptions(string instanceId, string applicationId, GenerateDeviceCodeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateDeviceCode",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/device/code",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateDeviceCodeResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a device flow code.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateDeviceCodeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateDeviceCodeResponse
        /// </returns>
        public async Task<GenerateDeviceCodeResponse> GenerateDeviceCodeWithOptionsAsync(string instanceId, string applicationId, GenerateDeviceCodeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateDeviceCode",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/device/code",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateDeviceCodeResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a device flow code.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateDeviceCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateDeviceCodeResponse
        /// </returns>
        public GenerateDeviceCodeResponse GenerateDeviceCode(string instanceId, string applicationId, GenerateDeviceCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GenerateDeviceCodeWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a device flow code.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateDeviceCodeRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateDeviceCodeResponse
        /// </returns>
        public async Task<GenerateDeviceCodeResponse> GenerateDeviceCodeAsync(string instanceId, string applicationId, GenerateDeviceCodeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GenerateDeviceCodeWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the passed access token has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateJwtAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// GenerateJwtAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateJwtAuthenticationTokenResponse
        /// </returns>
        public GenerateJwtAuthenticationTokenResponse GenerateJwtAuthenticationTokenWithOptions(string instanceId, GenerateJwtAuthenticationTokenRequest request, GenerateJwtAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Audiences))
            {
                body["audiences"] = request.Audiences;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomClaims))
            {
                body["customClaims"] = request.CustomClaims;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expiration))
            {
                body["expiration"] = request.Expiration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeDerivedShortToken))
            {
                body["includeDerivedShortToken"] = request.IncludeDerivedShortToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Issuer))
            {
                body["issuer"] = request.Issuer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Subject))
            {
                body["subject"] = request.Subject;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateJwtAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/generateJwt",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateJwtAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the passed access token has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateJwtAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// GenerateJwtAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateJwtAuthenticationTokenResponse
        /// </returns>
        public async Task<GenerateJwtAuthenticationTokenResponse> GenerateJwtAuthenticationTokenWithOptionsAsync(string instanceId, GenerateJwtAuthenticationTokenRequest request, GenerateJwtAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Audiences))
            {
                body["audiences"] = request.Audiences;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomClaims))
            {
                body["customClaims"] = request.CustomClaims;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expiration))
            {
                body["expiration"] = request.Expiration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludeDerivedShortToken))
            {
                body["includeDerivedShortToken"] = request.IncludeDerivedShortToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Issuer))
            {
                body["issuer"] = request.Issuer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Subject))
            {
                body["subject"] = request.Subject;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateJwtAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/generateJwt",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateJwtAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the passed access token has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateJwtAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateJwtAuthenticationTokenResponse
        /// </returns>
        public GenerateJwtAuthenticationTokenResponse GenerateJwtAuthenticationToken(string instanceId, GenerateJwtAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GenerateJwtAuthenticationTokenHeaders headers = new GenerateJwtAuthenticationTokenHeaders();
            return GenerateJwtAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Make sure that the passed access token has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain authentication tokens.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateJwtAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateJwtAuthenticationTokenResponse
        /// </returns>
        public async Task<GenerateJwtAuthenticationTokenResponse> GenerateJwtAuthenticationTokenAsync(string instanceId, GenerateJwtAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GenerateJwtAuthenticationTokenHeaders headers = new GenerateJwtAuthenticationTokenHeaders();
            return await GenerateJwtAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an access token for an application in a specified IDaaS EIAM instance by using credential information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supported grant types: authorization code, device flow, refresh token, client credentials, and password.</para>
        /// <h3>1. Authorization code grant (Authorization Code)</h3>
        /// <para>Applicable scenario: Standard OAuth 2.0 authorization code flow, suitable for web applications with frontend interaction.
        /// Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code: The authorization code obtained from the authorization endpoint.
        /// ● redirect_uri: Must be the same as the redirect_uri used when obtaining the code.</para>
        /// <h3>1.1 Authorization code grant for public clients</h3>
        /// <para>Applicable scenario: Suitable for applications that cannot securely store secrets, such as SPAs and native applications. In this flow, client_secret is not required, but the PKCE mechanism must be used. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;code_verifier={code_verifier}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code_verifier: The verification key in the PKCE mechanism. It is generated by the client when initiating the authorization request and is used to derive the code_challenge. When exchanging the token, this value must be submitted as is and must match the value used to generate the code_challenge.
        /// Java example for generating code_verifier and code_challenge:</para>
        /// <pre><code class="language-java">String codeVerifier = Base64.getUrlEncoder().withoutPadding().encodeToString(new SecureRandom().generateSeed(43));
        /// String codeChallenge = Base64.getUrlEncoder().withoutPadding().encodeToString(java.security.MessageDigest.getInstance(&quot;SHA-256&quot;).digest(codeVerifier.getBytes()));
        /// </c></pre>
        /// <h3>2. Device flow</h3>
        /// <para>Applicable scenario: Suitable for input-constrained devices such as TVs and IoT devices. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Obtaining the device code: You must first call <c>/oauth2/device/code</c> to obtain the device_code and user_code.</para>
        /// <h3>2.1 Device flow for public clients</h3>
        /// <para>Applicable scenario: Suitable for public clients where interactive logon is inconvenient. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// </c></pre>
        /// <h3>3. Refresh token</h3>
        /// <para>Applicable scenario: Use a refresh_token to obtain a new access_token. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=refresh_token
        /// &amp;refresh_token={refresh_token}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <h3>4. Client credentials grant</h3>
        /// <para>Applicable scenario: Server-to-server authentication without user involvement. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=client_credentials
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// &amp;scope={scope}
        /// </c></pre>
        /// <h3>5. Password grant</h3>
        /// <para>Applicable scenario: Traditional username and password authentication (use with caution). Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=password
        /// &amp;username={username}
        /// &amp;password={password}
        /// &amp;client_id={client_id}
        /// &amp;scope={scope}
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenResponse
        /// </returns>
        public GenerateTokenResponse GenerateTokenWithOptions(string instanceId, string applicationId, GenerateTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Code))
            {
                query["code"] = request.Code;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeVerifier))
            {
                query["code_verifier"] = request.CodeVerifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceCode))
            {
                query["device_code"] = request.DeviceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExclusiveTag))
            {
                query["exclusive_tag"] = request.ExclusiveTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GrantType))
            {
                query["grant_type"] = request.GrantType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RedirectUri))
            {
                query["redirect_uri"] = request.RedirectUri;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshToken))
            {
                query["refresh_token"] = request.RefreshToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/token",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an access token for an application in a specified IDaaS EIAM instance by using credential information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supported grant types: authorization code, device flow, refresh token, client credentials, and password.</para>
        /// <h3>1. Authorization code grant (Authorization Code)</h3>
        /// <para>Applicable scenario: Standard OAuth 2.0 authorization code flow, suitable for web applications with frontend interaction.
        /// Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code: The authorization code obtained from the authorization endpoint.
        /// ● redirect_uri: Must be the same as the redirect_uri used when obtaining the code.</para>
        /// <h3>1.1 Authorization code grant for public clients</h3>
        /// <para>Applicable scenario: Suitable for applications that cannot securely store secrets, such as SPAs and native applications. In this flow, client_secret is not required, but the PKCE mechanism must be used. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;code_verifier={code_verifier}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code_verifier: The verification key in the PKCE mechanism. It is generated by the client when initiating the authorization request and is used to derive the code_challenge. When exchanging the token, this value must be submitted as is and must match the value used to generate the code_challenge.
        /// Java example for generating code_verifier and code_challenge:</para>
        /// <pre><code class="language-java">String codeVerifier = Base64.getUrlEncoder().withoutPadding().encodeToString(new SecureRandom().generateSeed(43));
        /// String codeChallenge = Base64.getUrlEncoder().withoutPadding().encodeToString(java.security.MessageDigest.getInstance(&quot;SHA-256&quot;).digest(codeVerifier.getBytes()));
        /// </c></pre>
        /// <h3>2. Device flow</h3>
        /// <para>Applicable scenario: Suitable for input-constrained devices such as TVs and IoT devices. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Obtaining the device code: You must first call <c>/oauth2/device/code</c> to obtain the device_code and user_code.</para>
        /// <h3>2.1 Device flow for public clients</h3>
        /// <para>Applicable scenario: Suitable for public clients where interactive logon is inconvenient. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// </c></pre>
        /// <h3>3. Refresh token</h3>
        /// <para>Applicable scenario: Use a refresh_token to obtain a new access_token. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=refresh_token
        /// &amp;refresh_token={refresh_token}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <h3>4. Client credentials grant</h3>
        /// <para>Applicable scenario: Server-to-server authentication without user involvement. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=client_credentials
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// &amp;scope={scope}
        /// </c></pre>
        /// <h3>5. Password grant</h3>
        /// <para>Applicable scenario: Traditional username and password authentication (use with caution). Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=password
        /// &amp;username={username}
        /// &amp;password={password}
        /// &amp;client_id={client_id}
        /// &amp;scope={scope}
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenResponse
        /// </returns>
        public async Task<GenerateTokenResponse> GenerateTokenWithOptionsAsync(string instanceId, string applicationId, GenerateTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Code))
            {
                query["code"] = request.Code;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeVerifier))
            {
                query["code_verifier"] = request.CodeVerifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceCode))
            {
                query["device_code"] = request.DeviceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExclusiveTag))
            {
                query["exclusive_tag"] = request.ExclusiveTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GrantType))
            {
                query["grant_type"] = request.GrantType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RedirectUri))
            {
                query["redirect_uri"] = request.RedirectUri;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshToken))
            {
                query["refresh_token"] = request.RefreshToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/token",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an access token for an application in a specified IDaaS EIAM instance by using credential information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supported grant types: authorization code, device flow, refresh token, client credentials, and password.</para>
        /// <h3>1. Authorization code grant (Authorization Code)</h3>
        /// <para>Applicable scenario: Standard OAuth 2.0 authorization code flow, suitable for web applications with frontend interaction.
        /// Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code: The authorization code obtained from the authorization endpoint.
        /// ● redirect_uri: Must be the same as the redirect_uri used when obtaining the code.</para>
        /// <h3>1.1 Authorization code grant for public clients</h3>
        /// <para>Applicable scenario: Suitable for applications that cannot securely store secrets, such as SPAs and native applications. In this flow, client_secret is not required, but the PKCE mechanism must be used. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;code_verifier={code_verifier}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code_verifier: The verification key in the PKCE mechanism. It is generated by the client when initiating the authorization request and is used to derive the code_challenge. When exchanging the token, this value must be submitted as is and must match the value used to generate the code_challenge.
        /// Java example for generating code_verifier and code_challenge:</para>
        /// <pre><code class="language-java">String codeVerifier = Base64.getUrlEncoder().withoutPadding().encodeToString(new SecureRandom().generateSeed(43));
        /// String codeChallenge = Base64.getUrlEncoder().withoutPadding().encodeToString(java.security.MessageDigest.getInstance(&quot;SHA-256&quot;).digest(codeVerifier.getBytes()));
        /// </c></pre>
        /// <h3>2. Device flow</h3>
        /// <para>Applicable scenario: Suitable for input-constrained devices such as TVs and IoT devices. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Obtaining the device code: You must first call <c>/oauth2/device/code</c> to obtain the device_code and user_code.</para>
        /// <h3>2.1 Device flow for public clients</h3>
        /// <para>Applicable scenario: Suitable for public clients where interactive logon is inconvenient. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// </c></pre>
        /// <h3>3. Refresh token</h3>
        /// <para>Applicable scenario: Use a refresh_token to obtain a new access_token. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=refresh_token
        /// &amp;refresh_token={refresh_token}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <h3>4. Client credentials grant</h3>
        /// <para>Applicable scenario: Server-to-server authentication without user involvement. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=client_credentials
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// &amp;scope={scope}
        /// </c></pre>
        /// <h3>5. Password grant</h3>
        /// <para>Applicable scenario: Traditional username and password authentication (use with caution). Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=password
        /// &amp;username={username}
        /// &amp;password={password}
        /// &amp;client_id={client_id}
        /// &amp;scope={scope}
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenResponse
        /// </returns>
        public GenerateTokenResponse GenerateToken(string instanceId, string applicationId, GenerateTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GenerateTokenWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an access token for an application in a specified IDaaS EIAM instance by using credential information.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Supported grant types: authorization code, device flow, refresh token, client credentials, and password.</para>
        /// <h3>1. Authorization code grant (Authorization Code)</h3>
        /// <para>Applicable scenario: Standard OAuth 2.0 authorization code flow, suitable for web applications with frontend interaction.
        /// Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code: The authorization code obtained from the authorization endpoint.
        /// ● redirect_uri: Must be the same as the redirect_uri used when obtaining the code.</para>
        /// <h3>1.1 Authorization code grant for public clients</h3>
        /// <para>Applicable scenario: Suitable for applications that cannot securely store secrets, such as SPAs and native applications. In this flow, client_secret is not required, but the PKCE mechanism must be used. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=authorization_code
        /// &amp;code={authorization_code}
        /// &amp;redirect_uri={redirect_uri}
        /// &amp;client_id={client_id}
        /// &amp;code_verifier={code_verifier}
        /// </c></pre>
        /// <para>Parameter description:
        /// ● code_verifier: The verification key in the PKCE mechanism. It is generated by the client when initiating the authorization request and is used to derive the code_challenge. When exchanging the token, this value must be submitted as is and must match the value used to generate the code_challenge.
        /// Java example for generating code_verifier and code_challenge:</para>
        /// <pre><code class="language-java">String codeVerifier = Base64.getUrlEncoder().withoutPadding().encodeToString(new SecureRandom().generateSeed(43));
        /// String codeChallenge = Base64.getUrlEncoder().withoutPadding().encodeToString(java.security.MessageDigest.getInstance(&quot;SHA-256&quot;).digest(codeVerifier.getBytes()));
        /// </c></pre>
        /// <h3>2. Device flow</h3>
        /// <para>Applicable scenario: Suitable for input-constrained devices such as TVs and IoT devices. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <para>Obtaining the device code: You must first call <c>/oauth2/device/code</c> to obtain the device_code and user_code.</para>
        /// <h3>2.1 Device flow for public clients</h3>
        /// <para>Applicable scenario: Suitable for public clients where interactive logon is inconvenient. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=urn:ietf:params:oauth:grant-type:device_code
        /// &amp;device_code={device_code}
        /// &amp;client_id={client_id}
        /// </c></pre>
        /// <h3>3. Refresh token</h3>
        /// <para>Applicable scenario: Use a refresh_token to obtain a new access_token. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=refresh_token
        /// &amp;refresh_token={refresh_token}
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// </c></pre>
        /// <h3>4. Client credentials grant</h3>
        /// <para>Applicable scenario: Server-to-server authentication without user involvement. Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=client_credentials
        /// &amp;client_id={client_id}
        /// &amp;client_secret={client_secret}
        /// &amp;scope={scope}
        /// </c></pre>
        /// <h3>5. Password grant</h3>
        /// <para>Applicable scenario: Traditional username and password authentication (use with caution). Call example:</para>
        /// <pre><c>POST /v2/{instanceId}/{applicationId}/oauth2/token
        /// Content-Type: application/x-www-form-urlencoded
        /// grant_type=password
        /// &amp;username={username}
        /// &amp;password={password}
        /// &amp;client_id={client_id}
        /// &amp;scope={scope}
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenResponse
        /// </returns>
        public async Task<GenerateTokenResponse> GenerateTokenAsync(string instanceId, string applicationId, GenerateTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GenerateTokenWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an application authentication token from the instance-level authorization server token endpoint.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateTokenByAuthorizationServerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenByAuthorizationServerResponse
        /// </returns>
        public GenerateTokenByAuthorizationServerResponse GenerateTokenByAuthorizationServerWithOptions(string instanceId, string authorizationServerId, GenerateTokenByAuthorizationServerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplicationFederatedCredentialName))
            {
                query["application_federated_credential_name"] = request.ApplicationFederatedCredentialName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientAssertion))
            {
                query["client_assertion"] = request.ClientAssertion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientAssertionType))
            {
                query["client_assertion_type"] = request.ClientAssertionType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientX509))
            {
                query["client_x509"] = request.ClientX509;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientX509Chain))
            {
                query["client_x509_chain"] = request.ClientX509Chain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Code))
            {
                query["code"] = request.Code;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeVerifier))
            {
                query["code_verifier"] = request.CodeVerifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceCode))
            {
                query["device_code"] = request.DeviceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GrantType))
            {
                query["grant_type"] = request.GrantType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RedirectUri))
            {
                query["redirect_uri"] = request.RedirectUri;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshToken))
            {
                query["refresh_token"] = request.RefreshToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateTokenByAuthorizationServer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authorizationServer/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(authorizationServerId) + "/oauth2/token",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateTokenByAuthorizationServerResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an application authentication token from the instance-level authorization server token endpoint.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateTokenByAuthorizationServerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenByAuthorizationServerResponse
        /// </returns>
        public async Task<GenerateTokenByAuthorizationServerResponse> GenerateTokenByAuthorizationServerWithOptionsAsync(string instanceId, string authorizationServerId, GenerateTokenByAuthorizationServerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplicationFederatedCredentialName))
            {
                query["application_federated_credential_name"] = request.ApplicationFederatedCredentialName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientAssertion))
            {
                query["client_assertion"] = request.ClientAssertion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientAssertionType))
            {
                query["client_assertion_type"] = request.ClientAssertionType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientX509))
            {
                query["client_x509"] = request.ClientX509;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientX509Chain))
            {
                query["client_x509_chain"] = request.ClientX509Chain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Code))
            {
                query["code"] = request.Code;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeVerifier))
            {
                query["code_verifier"] = request.CodeVerifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceCode))
            {
                query["device_code"] = request.DeviceCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GrantType))
            {
                query["grant_type"] = request.GrantType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                query["password"] = request.Password;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RedirectUri))
            {
                query["redirect_uri"] = request.RedirectUri;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshToken))
            {
                query["refresh_token"] = request.RefreshToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                query["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                query["username"] = request.Username;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateTokenByAuthorizationServer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authorizationServer/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(authorizationServerId) + "/oauth2/token",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateTokenByAuthorizationServerResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an application authentication token from the instance-level authorization server token endpoint.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateTokenByAuthorizationServerRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenByAuthorizationServerResponse
        /// </returns>
        public GenerateTokenByAuthorizationServerResponse GenerateTokenByAuthorizationServer(string instanceId, string authorizationServerId, GenerateTokenByAuthorizationServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GenerateTokenByAuthorizationServerWithOptions(instanceId, authorizationServerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Generates an application authentication token from the instance-level authorization server token endpoint.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GenerateTokenByAuthorizationServerRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateTokenByAuthorizationServerResponse
        /// </returns>
        public async Task<GenerateTokenByAuthorizationServerResponse> GenerateTokenByAuthorizationServerAsync(string instanceId, string authorizationServerId, GenerateTokenByAuthorizationServerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GenerateTokenByAuthorizationServerWithOptionsAsync(instanceId, authorizationServerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The GetApplicationProvisioningScope operation retrieves the synchronization scope of an application in a specific instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can set the synchronization scope in Application Management in the IDaaS console. After you create an application, you have permission to call this API by default.</description></item>
        /// </list>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetApplicationProvisioningScopeRequest
        /// </param>
        /// <param name="headers">
        /// GetApplicationProvisioningScopeHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApplicationProvisioningScopeResponse
        /// </returns>
        public GetApplicationProvisioningScopeResponse GetApplicationProvisioningScopeWithOptions(string instanceId, string applicationId, GetApplicationProvisioningScopeRequest request, GetApplicationProvisioningScopeHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApplicationProvisioningScope",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/provisioningScope",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApplicationProvisioningScopeResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The GetApplicationProvisioningScope operation retrieves the synchronization scope of an application in a specific instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can set the synchronization scope in Application Management in the IDaaS console. After you create an application, you have permission to call this API by default.</description></item>
        /// </list>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetApplicationProvisioningScopeRequest
        /// </param>
        /// <param name="headers">
        /// GetApplicationProvisioningScopeHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetApplicationProvisioningScopeResponse
        /// </returns>
        public async Task<GetApplicationProvisioningScopeResponse> GetApplicationProvisioningScopeWithOptionsAsync(string instanceId, string applicationId, GetApplicationProvisioningScopeRequest request, GetApplicationProvisioningScopeHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetApplicationProvisioningScope",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/provisioningScope",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetApplicationProvisioningScopeResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The GetApplicationProvisioningScope operation retrieves the synchronization scope of an application in a specific instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can set the synchronization scope in Application Management in the IDaaS console. After you create an application, you have permission to call this API by default.</description></item>
        /// </list>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetApplicationProvisioningScopeRequest
        /// </param>
        /// 
        /// <returns>
        /// GetApplicationProvisioningScopeResponse
        /// </returns>
        public GetApplicationProvisioningScopeResponse GetApplicationProvisioningScope(string instanceId, string applicationId, GetApplicationProvisioningScopeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetApplicationProvisioningScopeHeaders headers = new GetApplicationProvisioningScopeHeaders();
            return GetApplicationProvisioningScopeWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>The GetApplicationProvisioningScope operation retrieves the synchronization scope of an application in a specific instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can set the synchronization scope in Application Management in the IDaaS console. After you create an application, you have permission to call this API by default.</description></item>
        /// </list>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetApplicationProvisioningScopeRequest
        /// </param>
        /// 
        /// <returns>
        /// GetApplicationProvisioningScopeResponse
        /// </returns>
        public async Task<GetApplicationProvisioningScopeResponse> GetApplicationProvisioningScopeAsync(string instanceId, string applicationId, GetApplicationProvisioningScopeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetApplicationProvisioningScopeHeaders headers = new GetApplicationProvisioningScopeHeaders();
            return await GetApplicationProvisioningScopeWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGroupRequest
        /// </param>
        /// <param name="headers">
        /// GetGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGroupResponse
        /// </returns>
        public GetGroupResponse GetGroupWithOptions(string instanceId, string applicationId, string groupId, GetGroupRequest request, GetGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGroupRequest
        /// </param>
        /// <param name="headers">
        /// GetGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGroupResponse
        /// </returns>
        public async Task<GetGroupResponse> GetGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, GetGroupRequest request, GetGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGroupResponse
        /// </returns>
        public GetGroupResponse GetGroup(string instanceId, string applicationId, string groupId, GetGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetGroupHeaders headers = new GetGroupHeaders();
            return GetGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// GetGroupResponse
        /// </returns>
        public async Task<GetGroupResponse> GetGroupAsync(string instanceId, string applicationId, string groupId, GetGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetGroupHeaders headers = new GetGroupHeaders();
            return await GetGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the current status and authorization result of an OAuth authorization session.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOAuthAuthorizationSessionRequest
        /// </param>
        /// <param name="headers">
        /// GetOAuthAuthorizationSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOAuthAuthorizationSessionResponse
        /// </returns>
        public GetOAuthAuthorizationSessionResponse GetOAuthAuthorizationSessionWithOptions(string instanceId, GetOAuthAuthorizationSessionRequest request, GetOAuthAuthorizationSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionUri))
            {
                body["sessionUri"] = request.SessionUri;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOAuthAuthorizationSession",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/oauthAuthorizationSessions/_/actions/get",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOAuthAuthorizationSessionResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the current status and authorization result of an OAuth authorization session.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOAuthAuthorizationSessionRequest
        /// </param>
        /// <param name="headers">
        /// GetOAuthAuthorizationSessionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOAuthAuthorizationSessionResponse
        /// </returns>
        public async Task<GetOAuthAuthorizationSessionResponse> GetOAuthAuthorizationSessionWithOptionsAsync(string instanceId, GetOAuthAuthorizationSessionRequest request, GetOAuthAuthorizationSessionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionUri))
            {
                body["sessionUri"] = request.SessionUri;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOAuthAuthorizationSession",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/oauthAuthorizationSessions/_/actions/get",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOAuthAuthorizationSessionResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the current status and authorization result of an OAuth authorization session.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOAuthAuthorizationSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOAuthAuthorizationSessionResponse
        /// </returns>
        public GetOAuthAuthorizationSessionResponse GetOAuthAuthorizationSession(string instanceId, GetOAuthAuthorizationSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOAuthAuthorizationSessionHeaders headers = new GetOAuthAuthorizationSessionHeaders();
            return GetOAuthAuthorizationSessionWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the current status and authorization result of an OAuth authorization session.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOAuthAuthorizationSessionRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOAuthAuthorizationSessionResponse
        /// </returns>
        public async Task<GetOAuthAuthorizationSessionResponse> GetOAuthAuthorizationSessionAsync(string instanceId, GetOAuthAuthorizationSessionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOAuthAuthorizationSessionHeaders headers = new GetOAuthAuthorizationSessionHeaders();
            return await GetOAuthAuthorizationSessionWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// GetOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitResponse
        /// </returns>
        public GetOrganizationalUnitResponse GetOrganizationalUnitWithOptions(string instanceId, string applicationId, string organizationalUnitId, GetOrganizationalUnitRequest request, GetOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationalUnitResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// GetOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitResponse
        /// </returns>
        public async Task<GetOrganizationalUnitResponse> GetOrganizationalUnitWithOptionsAsync(string instanceId, string applicationId, string organizationalUnitId, GetOrganizationalUnitRequest request, GetOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationalUnitResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitResponse
        /// </returns>
        public GetOrganizationalUnitResponse GetOrganizationalUnit(string instanceId, string applicationId, string organizationalUnitId, GetOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOrganizationalUnitHeaders headers = new GetOrganizationalUnitHeaders();
            return GetOrganizationalUnitWithOptions(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitResponse
        /// </returns>
        public async Task<GetOrganizationalUnitResponse> GetOrganizationalUnitAsync(string instanceId, string applicationId, string organizationalUnitId, GetOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOrganizationalUnitHeaders headers = new GetOrganizationalUnitHeaders();
            return await GetOrganizationalUnitWithOptionsAsync(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ID of an organizational unit based on the external ID</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitIdByExternalIdRequest
        /// </param>
        /// <param name="headers">
        /// GetOrganizationalUnitIdByExternalIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitIdByExternalIdResponse
        /// </returns>
        public GetOrganizationalUnitIdByExternalIdResponse GetOrganizationalUnitIdByExternalIdWithOptions(string instanceId, string applicationId, GetOrganizationalUnitIdByExternalIdRequest request, GetOrganizationalUnitIdByExternalIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitExternalId))
            {
                body["organizationalUnitExternalId"] = request.OrganizationalUnitExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitSourceId))
            {
                body["organizationalUnitSourceId"] = request.OrganizationalUnitSourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitSourceType))
            {
                body["organizationalUnitSourceType"] = request.OrganizationalUnitSourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationalUnitIdByExternalId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/_/actions/getOrganizationalUnitIdByExternalId",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationalUnitIdByExternalIdResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ID of an organizational unit based on the external ID</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitIdByExternalIdRequest
        /// </param>
        /// <param name="headers">
        /// GetOrganizationalUnitIdByExternalIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitIdByExternalIdResponse
        /// </returns>
        public async Task<GetOrganizationalUnitIdByExternalIdResponse> GetOrganizationalUnitIdByExternalIdWithOptionsAsync(string instanceId, string applicationId, GetOrganizationalUnitIdByExternalIdRequest request, GetOrganizationalUnitIdByExternalIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitExternalId))
            {
                body["organizationalUnitExternalId"] = request.OrganizationalUnitExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitSourceId))
            {
                body["organizationalUnitSourceId"] = request.OrganizationalUnitSourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitSourceType))
            {
                body["organizationalUnitSourceType"] = request.OrganizationalUnitSourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetOrganizationalUnitIdByExternalId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/_/actions/getOrganizationalUnitIdByExternalId",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetOrganizationalUnitIdByExternalIdResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ID of an organizational unit based on the external ID</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitIdByExternalIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitIdByExternalIdResponse
        /// </returns>
        public GetOrganizationalUnitIdByExternalIdResponse GetOrganizationalUnitIdByExternalId(string instanceId, string applicationId, GetOrganizationalUnitIdByExternalIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOrganizationalUnitIdByExternalIdHeaders headers = new GetOrganizationalUnitIdByExternalIdHeaders();
            return GetOrganizationalUnitIdByExternalIdWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ID of an organizational unit based on the external ID</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetOrganizationalUnitIdByExternalIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetOrganizationalUnitIdByExternalIdResponse
        /// </returns>
        public async Task<GetOrganizationalUnitIdByExternalIdResponse> GetOrganizationalUnitIdByExternalIdAsync(string instanceId, string applicationId, GetOrganizationalUnitIdByExternalIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetOrganizationalUnitIdByExternalIdHeaders headers = new GetOrganizationalUnitIdByExternalIdHeaders();
            return await GetOrganizationalUnitIdByExternalIdWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserRequest
        /// </param>
        /// <param name="headers">
        /// GetUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserResponse
        /// </returns>
        public GetUserResponse GetUserWithOptions(string instanceId, string applicationId, string userId, GetUserRequest request, GetUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserRequest
        /// </param>
        /// <param name="headers">
        /// GetUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserResponse
        /// </returns>
        public async Task<GetUserResponse> GetUserWithOptionsAsync(string instanceId, string applicationId, string userId, GetUserRequest request, GetUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserResponse
        /// </returns>
        public GetUserResponse GetUser(string instanceId, string applicationId, string userId, GetUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserHeaders headers = new GetUserHeaders();
            return GetUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserResponse
        /// </returns>
        public async Task<GetUserResponse> GetUserAsync(string instanceId, string applicationId, string userId, GetUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserHeaders headers = new GetUserHeaders();
            return await GetUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the EIAM account ID by email address.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByEmailRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByEmailHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByEmailResponse
        /// </returns>
        public GetUserIdByEmailResponse GetUserIdByEmailWithOptions(string instanceId, string applicationId, GetUserIdByEmailRequest request, GetUserIdByEmailHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByEmail",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByEmail",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByEmailResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the EIAM account ID by email address.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByEmailRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByEmailHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByEmailResponse
        /// </returns>
        public async Task<GetUserIdByEmailResponse> GetUserIdByEmailWithOptionsAsync(string instanceId, string applicationId, GetUserIdByEmailRequest request, GetUserIdByEmailHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByEmail",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByEmail",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByEmailResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the EIAM account ID by email address.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByEmailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByEmailResponse
        /// </returns>
        public GetUserIdByEmailResponse GetUserIdByEmail(string instanceId, string applicationId, GetUserIdByEmailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByEmailHeaders headers = new GetUserIdByEmailHeaders();
            return GetUserIdByEmailWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the EIAM account ID by email address.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByEmailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByEmailResponse
        /// </returns>
        public async Task<GetUserIdByEmailResponse> GetUserIdByEmailAsync(string instanceId, string applicationId, GetUserIdByEmailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByEmailHeaders headers = new GetUserIdByEmailHeaders();
            return await GetUserIdByEmailWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the mobile number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByPhoneNumberRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByPhoneNumberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByPhoneNumberResponse
        /// </returns>
        public GetUserIdByPhoneNumberResponse GetUserIdByPhoneNumberWithOptions(string instanceId, string applicationId, GetUserIdByPhoneNumberRequest request, GetUserIdByPhoneNumberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByPhoneNumber",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByPhoneNumber",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByPhoneNumberResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the mobile number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByPhoneNumberRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByPhoneNumberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByPhoneNumberResponse
        /// </returns>
        public async Task<GetUserIdByPhoneNumberResponse> GetUserIdByPhoneNumberWithOptionsAsync(string instanceId, string applicationId, GetUserIdByPhoneNumberRequest request, GetUserIdByPhoneNumberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByPhoneNumber",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByPhoneNumber",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByPhoneNumberResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the mobile number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByPhoneNumberRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByPhoneNumberResponse
        /// </returns>
        public GetUserIdByPhoneNumberResponse GetUserIdByPhoneNumber(string instanceId, string applicationId, GetUserIdByPhoneNumberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByPhoneNumberHeaders headers = new GetUserIdByPhoneNumberHeaders();
            return GetUserIdByPhoneNumberWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the mobile number.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByPhoneNumberRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByPhoneNumberResponse
        /// </returns>
        public async Task<GetUserIdByPhoneNumberResponse> GetUserIdByPhoneNumberAsync(string instanceId, string applicationId, GetUserIdByPhoneNumberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByPhoneNumberHeaders headers = new GetUserIdByPhoneNumberHeaders();
            return await GetUserIdByPhoneNumberWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the external ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUserExternalIdRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByUserExternalIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUserExternalIdResponse
        /// </returns>
        public GetUserIdByUserExternalIdResponse GetUserIdByUserExternalIdWithOptions(string instanceId, string applicationId, GetUserIdByUserExternalIdRequest request, GetUserIdByUserExternalIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserExternalId))
            {
                body["userExternalId"] = request.UserExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserSourceId))
            {
                body["userSourceId"] = request.UserSourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserSourceType))
            {
                body["userSourceType"] = request.UserSourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByUserExternalId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByExternalId",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByUserExternalIdResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the external ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUserExternalIdRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByUserExternalIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUserExternalIdResponse
        /// </returns>
        public async Task<GetUserIdByUserExternalIdResponse> GetUserIdByUserExternalIdWithOptionsAsync(string instanceId, string applicationId, GetUserIdByUserExternalIdRequest request, GetUserIdByUserExternalIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserExternalId))
            {
                body["userExternalId"] = request.UserExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserSourceId))
            {
                body["userSourceId"] = request.UserSourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserSourceType))
            {
                body["userSourceType"] = request.UserSourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByUserExternalId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByExternalId",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByUserExternalIdResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the external ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUserExternalIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUserExternalIdResponse
        /// </returns>
        public GetUserIdByUserExternalIdResponse GetUserIdByUserExternalId(string instanceId, string applicationId, GetUserIdByUserExternalIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByUserExternalIdHeaders headers = new GetUserIdByUserExternalIdHeaders();
            return GetUserIdByUserExternalIdWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the external ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUserExternalIdRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUserExternalIdResponse
        /// </returns>
        public async Task<GetUserIdByUserExternalIdResponse> GetUserIdByUserExternalIdAsync(string instanceId, string applicationId, GetUserIdByUserExternalIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByUserExternalIdHeaders headers = new GetUserIdByUserExternalIdHeaders();
            return await GetUserIdByUserExternalIdWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the username.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUsernameRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByUsernameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUsernameResponse
        /// </returns>
        public GetUserIdByUsernameResponse GetUserIdByUsernameWithOptions(string instanceId, string applicationId, GetUserIdByUsernameRequest request, GetUserIdByUsernameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByUsername",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByUsername",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByUsernameResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the username.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUsernameRequest
        /// </param>
        /// <param name="headers">
        /// GetUserIdByUsernameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUsernameResponse
        /// </returns>
        public async Task<GetUserIdByUsernameResponse> GetUserIdByUsernameWithOptionsAsync(string instanceId, string applicationId, GetUserIdByUsernameRequest request, GetUserIdByUsernameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserIdByUsername",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/_/actions/getUserIdByUsername",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserIdByUsernameResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the username.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUsernameRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUsernameResponse
        /// </returns>
        public GetUserIdByUsernameResponse GetUserIdByUsername(string instanceId, string applicationId, GetUserIdByUsernameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByUsernameHeaders headers = new GetUserIdByUsernameHeaders();
            return GetUserIdByUsernameWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the ID of an Employee Identity and Access Management (EIAM) account based on the username.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserIdByUsernameRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserIdByUsernameResponse
        /// </returns>
        public async Task<GetUserIdByUsernameResponse> GetUserIdByUsernameAsync(string instanceId, string applicationId, GetUserIdByUsernameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserIdByUsernameHeaders headers = new GetUserIdByUsernameHeaders();
            return await GetUserIdByUsernameWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a user by using the user token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserInfoRequest
        /// </param>
        /// <param name="headers">
        /// GetUserInfoHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserInfoResponse
        /// </returns>
        public GetUserInfoResponse GetUserInfoWithOptions(string instanceId, string applicationId, GetUserInfoRequest request, GetUserInfoHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserInfo",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/userinfo",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserInfoResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a user by using the user token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserInfoRequest
        /// </param>
        /// <param name="headers">
        /// GetUserInfoHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUserInfoResponse
        /// </returns>
        public async Task<GetUserInfoResponse> GetUserInfoWithOptionsAsync(string instanceId, string applicationId, GetUserInfoRequest request, GetUserInfoHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUserInfo",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/userinfo",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUserInfoResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a user by using the user token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserInfoResponse
        /// </returns>
        public GetUserInfoResponse GetUserInfo(string instanceId, string applicationId, GetUserInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserInfoHeaders headers = new GetUserInfoHeaders();
            return GetUserInfoWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about a user by using the user token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetUserInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUserInfoResponse
        /// </returns>
        public async Task<GetUserInfoResponse> GetUserInfoAsync(string instanceId, string applicationId, GetUserInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUserInfoHeaders headers = new GetUserInfoHeaders();
            return await GetUserInfoWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for cloud roles with authorization for the current user or application. You can use paging to simultaneously query roles with authorization through permission templates. This operation returns only role information and does not issue temporary access credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Prerequisites</h2>
        /// <para>Use an access token issued by IDaaS. The token must have the &quot;Obtain cloud role access credentials&quot; permission in Privileged Access Management (PAM), which corresponds to the OAuth scope <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>. The query target is determined by the token, so you do not need to pass a user ID or application ID.</para>
        /// <h2>Query scope</h2>
        /// <list type="bullet">
        /// <item><description>To query only directly authorized cloud roles, omit <c>includePermissionTemplateRoles</c> or set it to <c>false</c>.</description></item>
        /// <item><description>To also query cloud roles authorized through permission templates, pass <c>includePermissionTemplateRoles=true</c> on each page. Only templates that are enabled, have a usage type matching the current principal, and are associated with roles are merged. User principals correspond to human-user templates, and application principals correspond to machine-user templates. If a role has multiple authorization paths, it is deduplicated by role ID before pagination.</description></item>
        /// </list>
        /// <h2>Pagination and credential exchange</h2>
        /// <para>Do not pass <c>nextToken</c> in the first request. To continue the query, keep the instance, calling principal, and query mode unchanged, and pass the <c>nextToken</c> returned from the previous page as is. When switching the query mode, restart the query from the first page.
        /// The list may contain disabled roles. When temporary credentials are required, select an enabled target role from <c>entities</c> and pass its <c>cloudAccountRoleExternalId</c> to <c>ObtainCloudAccountRoleAccessCredential</c>. Access permissions are re-verified during credential exchange.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAssumableCloudAccountRolesRequest
        /// </param>
        /// <param name="headers">
        /// ListAssumableCloudAccountRolesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAssumableCloudAccountRolesResponse
        /// </returns>
        public ListAssumableCloudAccountRolesResponse ListAssumableCloudAccountRolesWithOptions(string instanceId, ListAssumableCloudAccountRolesRequest request, ListAssumableCloudAccountRolesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludePermissionTemplateRoles))
            {
                query["includePermissionTemplateRoles"] = request.IncludePermissionTemplateRoles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAssumableCloudAccountRoles",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/cloudAccountRoles/_/actions/listAssumableCloudAccountRoles",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAssumableCloudAccountRolesResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for cloud roles with authorization for the current user or application. You can use paging to simultaneously query roles with authorization through permission templates. This operation returns only role information and does not issue temporary access credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Prerequisites</h2>
        /// <para>Use an access token issued by IDaaS. The token must have the &quot;Obtain cloud role access credentials&quot; permission in Privileged Access Management (PAM), which corresponds to the OAuth scope <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>. The query target is determined by the token, so you do not need to pass a user ID or application ID.</para>
        /// <h2>Query scope</h2>
        /// <list type="bullet">
        /// <item><description>To query only directly authorized cloud roles, omit <c>includePermissionTemplateRoles</c> or set it to <c>false</c>.</description></item>
        /// <item><description>To also query cloud roles authorized through permission templates, pass <c>includePermissionTemplateRoles=true</c> on each page. Only templates that are enabled, have a usage type matching the current principal, and are associated with roles are merged. User principals correspond to human-user templates, and application principals correspond to machine-user templates. If a role has multiple authorization paths, it is deduplicated by role ID before pagination.</description></item>
        /// </list>
        /// <h2>Pagination and credential exchange</h2>
        /// <para>Do not pass <c>nextToken</c> in the first request. To continue the query, keep the instance, calling principal, and query mode unchanged, and pass the <c>nextToken</c> returned from the previous page as is. When switching the query mode, restart the query from the first page.
        /// The list may contain disabled roles. When temporary credentials are required, select an enabled target role from <c>entities</c> and pass its <c>cloudAccountRoleExternalId</c> to <c>ObtainCloudAccountRoleAccessCredential</c>. Access permissions are re-verified during credential exchange.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAssumableCloudAccountRolesRequest
        /// </param>
        /// <param name="headers">
        /// ListAssumableCloudAccountRolesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAssumableCloudAccountRolesResponse
        /// </returns>
        public async Task<ListAssumableCloudAccountRolesResponse> ListAssumableCloudAccountRolesWithOptionsAsync(string instanceId, ListAssumableCloudAccountRolesRequest request, ListAssumableCloudAccountRolesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IncludePermissionTemplateRoles))
            {
                query["includePermissionTemplateRoles"] = request.IncludePermissionTemplateRoles;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAssumableCloudAccountRoles",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/cloudAccountRoles/_/actions/listAssumableCloudAccountRoles",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAssumableCloudAccountRolesResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for cloud roles with authorization for the current user or application. You can use paging to simultaneously query roles with authorization through permission templates. This operation returns only role information and does not issue temporary access credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Prerequisites</h2>
        /// <para>Use an access token issued by IDaaS. The token must have the &quot;Obtain cloud role access credentials&quot; permission in Privileged Access Management (PAM), which corresponds to the OAuth scope <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>. The query target is determined by the token, so you do not need to pass a user ID or application ID.</para>
        /// <h2>Query scope</h2>
        /// <list type="bullet">
        /// <item><description>To query only directly authorized cloud roles, omit <c>includePermissionTemplateRoles</c> or set it to <c>false</c>.</description></item>
        /// <item><description>To also query cloud roles authorized through permission templates, pass <c>includePermissionTemplateRoles=true</c> on each page. Only templates that are enabled, have a usage type matching the current principal, and are associated with roles are merged. User principals correspond to human-user templates, and application principals correspond to machine-user templates. If a role has multiple authorization paths, it is deduplicated by role ID before pagination.</description></item>
        /// </list>
        /// <h2>Pagination and credential exchange</h2>
        /// <para>Do not pass <c>nextToken</c> in the first request. To continue the query, keep the instance, calling principal, and query mode unchanged, and pass the <c>nextToken</c> returned from the previous page as is. When switching the query mode, restart the query from the first page.
        /// The list may contain disabled roles. When temporary credentials are required, select an enabled target role from <c>entities</c> and pass its <c>cloudAccountRoleExternalId</c> to <c>ObtainCloudAccountRoleAccessCredential</c>. Access permissions are re-verified during credential exchange.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAssumableCloudAccountRolesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAssumableCloudAccountRolesResponse
        /// </returns>
        public ListAssumableCloudAccountRolesResponse ListAssumableCloudAccountRoles(string instanceId, ListAssumableCloudAccountRolesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAssumableCloudAccountRolesHeaders headers = new ListAssumableCloudAccountRolesHeaders();
            return ListAssumableCloudAccountRolesWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for cloud roles with authorization for the current user or application. You can use paging to simultaneously query roles with authorization through permission templates. This operation returns only role information and does not issue temporary access credentials.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Prerequisites</h2>
        /// <para>Use an access token issued by IDaaS. The token must have the &quot;Obtain cloud role access credentials&quot; permission in Privileged Access Management (PAM), which corresponds to the OAuth scope <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>. The query target is determined by the token, so you do not need to pass a user ID or application ID.</para>
        /// <h2>Query scope</h2>
        /// <list type="bullet">
        /// <item><description>To query only directly authorized cloud roles, omit <c>includePermissionTemplateRoles</c> or set it to <c>false</c>.</description></item>
        /// <item><description>To also query cloud roles authorized through permission templates, pass <c>includePermissionTemplateRoles=true</c> on each page. Only templates that are enabled, have a usage type matching the current principal, and are associated with roles are merged. User principals correspond to human-user templates, and application principals correspond to machine-user templates. If a role has multiple authorization paths, it is deduplicated by role ID before pagination.</description></item>
        /// </list>
        /// <h2>Pagination and credential exchange</h2>
        /// <para>Do not pass <c>nextToken</c> in the first request. To continue the query, keep the instance, calling principal, and query mode unchanged, and pass the <c>nextToken</c> returned from the previous page as is. When switching the query mode, restart the query from the first page.
        /// The list may contain disabled roles. When temporary credentials are required, select an enabled target role from <c>entities</c> and pass its <c>cloudAccountRoleExternalId</c> to <c>ObtainCloudAccountRoleAccessCredential</c>. Access permissions are re-verified during credential exchange.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAssumableCloudAccountRolesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAssumableCloudAccountRolesResponse
        /// </returns>
        public async Task<ListAssumableCloudAccountRolesResponse> ListAssumableCloudAccountRolesAsync(string instanceId, ListAssumableCloudAccountRolesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAssumableCloudAccountRolesHeaders headers = new ListAssumableCloudAccountRolesHeaders();
            return await ListAssumableCloudAccountRolesWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists authentication tokens.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to query authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:read</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthenticationTokensRequest
        /// </param>
        /// <param name="headers">
        /// ListAuthenticationTokensHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAuthenticationTokensResponse
        /// </returns>
        public ListAuthenticationTokensResponse ListAuthenticationTokensWithOptions(string instanceId, ListAuthenticationTokensRequest request, ListAuthenticationTokensHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                query["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                query["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expired))
            {
                query["expired"] = request.Expired;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Revoked))
            {
                query["revoked"] = request.Revoked;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAuthenticationTokens",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAuthenticationTokensResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists authentication tokens.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to query authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:read</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthenticationTokensRequest
        /// </param>
        /// <param name="headers">
        /// ListAuthenticationTokensHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAuthenticationTokensResponse
        /// </returns>
        public async Task<ListAuthenticationTokensResponse> ListAuthenticationTokensWithOptionsAsync(string instanceId, ListAuthenticationTokensRequest request, ListAuthenticationTokensHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                query["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                query["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Expired))
            {
                query["expired"] = request.Expired;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Revoked))
            {
                query["revoked"] = request.Revoked;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAuthenticationTokens",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAuthenticationTokensResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists authentication tokens.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to query authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:read</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthenticationTokensRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAuthenticationTokensResponse
        /// </returns>
        public ListAuthenticationTokensResponse ListAuthenticationTokens(string instanceId, ListAuthenticationTokensRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAuthenticationTokensHeaders headers = new ListAuthenticationTokensHeaders();
            return ListAuthenticationTokensWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists authentication tokens.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to query authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:read</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListAuthenticationTokensRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAuthenticationTokensResponse
        /// </returns>
        public async Task<ListAuthenticationTokensResponse> ListAuthenticationTokensAsync(string instanceId, ListAuthenticationTokensRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAuthenticationTokensHeaders headers = new ListAuthenticationTokensHeaders();
            return await ListAuthenticationTokensWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about Employee Identity and Access Management (EIAM) groups by page.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsRequest
        /// </param>
        /// <param name="headers">
        /// ListGroupsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsResponse
        /// </returns>
        public ListGroupsResponse ListGroupsWithOptions(string instanceId, string applicationId, ListGroupsRequest request, ListGroupsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupNameStartWith))
            {
                query["groupNameStartWith"] = request.GroupNameStartWith;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListGroups",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGroupsResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about Employee Identity and Access Management (EIAM) groups by page.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsRequest
        /// </param>
        /// <param name="headers">
        /// ListGroupsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsResponse
        /// </returns>
        public async Task<ListGroupsResponse> ListGroupsWithOptionsAsync(string instanceId, string applicationId, ListGroupsRequest request, ListGroupsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupNameStartWith))
            {
                query["groupNameStartWith"] = request.GroupNameStartWith;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListGroups",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGroupsResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about Employee Identity and Access Management (EIAM) groups by page.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsResponse
        /// </returns>
        public ListGroupsResponse ListGroups(string instanceId, string applicationId, ListGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListGroupsHeaders headers = new ListGroupsHeaders();
            return ListGroupsWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about Employee Identity and Access Management (EIAM) groups by page.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsResponse
        /// </returns>
        public async Task<ListGroupsResponse> ListGroupsAsync(string instanceId, string applicationId, ListGroupsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListGroupsHeaders headers = new ListGroupsHeaders();
            return await ListGroupsWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the groups that an EIAM user is a member of.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsForUserRequest
        /// </param>
        /// <param name="headers">
        /// ListGroupsForUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsForUserResponse
        /// </returns>
        public ListGroupsForUserResponse ListGroupsForUserWithOptions(string instanceId, string applicationId, string userId, ListGroupsForUserRequest request, ListGroupsForUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListGroupsForUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/listGroupsForUser",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGroupsForUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the groups that an EIAM user is a member of.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsForUserRequest
        /// </param>
        /// <param name="headers">
        /// ListGroupsForUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsForUserResponse
        /// </returns>
        public async Task<ListGroupsForUserResponse> ListGroupsForUserWithOptionsAsync(string instanceId, string applicationId, string userId, ListGroupsForUserRequest request, ListGroupsForUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListGroupsForUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/listGroupsForUser",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListGroupsForUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the groups that an EIAM user is a member of.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsForUserRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsForUserResponse
        /// </returns>
        public ListGroupsForUserResponse ListGroupsForUser(string instanceId, string applicationId, string userId, ListGroupsForUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListGroupsForUserHeaders headers = new ListGroupsForUserHeaders();
            return ListGroupsForUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the groups that an EIAM user is a member of.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListGroupsForUserRequest
        /// </param>
        /// 
        /// <returns>
        /// ListGroupsForUserResponse
        /// </returns>
        public async Task<ListGroupsForUserResponse> ListGroupsForUserAsync(string instanceId, string applicationId, string userId, ListGroupsForUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListGroupsForUserHeaders headers = new ListGroupsForUserHeaders();
            return await ListGroupsForUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about all the parent organizational units of an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitParentIdsRequest
        /// </param>
        /// <param name="headers">
        /// ListOrganizationalUnitParentIdsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitParentIdsResponse
        /// </returns>
        public ListOrganizationalUnitParentIdsResponse ListOrganizationalUnitParentIdsWithOptions(string instanceId, string applicationId, string organizationalUnitId, ListOrganizationalUnitParentIdsRequest request, ListOrganizationalUnitParentIdsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationalUnitParentIds",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId) + "/parentIds",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationalUnitParentIdsResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about all the parent organizational units of an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitParentIdsRequest
        /// </param>
        /// <param name="headers">
        /// ListOrganizationalUnitParentIdsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitParentIdsResponse
        /// </returns>
        public async Task<ListOrganizationalUnitParentIdsResponse> ListOrganizationalUnitParentIdsWithOptionsAsync(string instanceId, string applicationId, string organizationalUnitId, ListOrganizationalUnitParentIdsRequest request, ListOrganizationalUnitParentIdsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationalUnitParentIds",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId) + "/parentIds",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationalUnitParentIdsResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about all the parent organizational units of an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitParentIdsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitParentIdsResponse
        /// </returns>
        public ListOrganizationalUnitParentIdsResponse ListOrganizationalUnitParentIds(string instanceId, string applicationId, string organizationalUnitId, ListOrganizationalUnitParentIdsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListOrganizationalUnitParentIdsHeaders headers = new ListOrganizationalUnitParentIdsHeaders();
            return ListOrganizationalUnitParentIdsWithOptions(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the information about all the parent organizational units of an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitParentIdsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitParentIdsResponse
        /// </returns>
        public async Task<ListOrganizationalUnitParentIdsResponse> ListOrganizationalUnitParentIdsAsync(string instanceId, string applicationId, string organizationalUnitId, ListOrganizationalUnitParentIdsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListOrganizationalUnitParentIdsHeaders headers = new ListOrganizationalUnitParentIdsHeaders();
            return await ListOrganizationalUnitParentIdsWithOptionsAsync(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve organization information from EIAM.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>To retrieve the direct child organizations of the root organization, set the request parameter as follows:</para>
        /// <pre><c>{
        ///   &quot;parentOrganizationalUnitId&quot;: &quot;ou_root&quot;
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// ListOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitsResponse
        /// </returns>
        public ListOrganizationalUnitsResponse ListOrganizationalUnitsWithOptions(string instanceId, string applicationId, ListOrganizationalUnitsRequest request, ListOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                query["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationalUnitsResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve organization information from EIAM.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>To retrieve the direct child organizations of the root organization, set the request parameter as follows:</para>
        /// <pre><c>{
        ///   &quot;parentOrganizationalUnitId&quot;: &quot;ou_root&quot;
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// ListOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitsResponse
        /// </returns>
        public async Task<ListOrganizationalUnitsResponse> ListOrganizationalUnitsWithOptionsAsync(string instanceId, string applicationId, ListOrganizationalUnitsRequest request, ListOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                query["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListOrganizationalUnitsResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve organization information from EIAM.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>To retrieve the direct child organizations of the root organization, set the request parameter as follows:</para>
        /// <pre><c>{
        ///   &quot;parentOrganizationalUnitId&quot;: &quot;ou_root&quot;
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitsResponse
        /// </returns>
        public ListOrganizationalUnitsResponse ListOrganizationalUnits(string instanceId, string applicationId, ListOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListOrganizationalUnitsHeaders headers = new ListOrganizationalUnitsHeaders();
            return ListOrganizationalUnitsWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query to retrieve organization information from EIAM.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>To retrieve the direct child organizations of the root organization, set the request parameter as follows:</para>
        /// <pre><c>{
        ///   &quot;parentOrganizationalUnitId&quot;: &quot;ou_root&quot;
        /// }
        /// </c></pre>
        /// </description>
        /// 
        /// <param name="request">
        /// ListOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListOrganizationalUnitsResponse
        /// </returns>
        public async Task<ListOrganizationalUnitsResponse> ListOrganizationalUnitsAsync(string instanceId, string applicationId, ListOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListOrganizationalUnitsHeaders headers = new ListOrganizationalUnitsHeaders();
            return await ListOrganizationalUnitsWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for EIAM account information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// <param name="headers">
        /// ListUsersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public ListUsersResponse ListUsersWithOptions(string instanceId, string applicationId, ListUsersRequest request, ListUsersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitId))
            {
                query["organizationalUnitId"] = request.OrganizationalUnitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsers",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for EIAM account information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// <param name="headers">
        /// ListUsersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public async Task<ListUsersResponse> ListUsersWithOptionsAsync(string instanceId, string applicationId, ListUsersRequest request, ListUsersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitId))
            {
                query["organizationalUnitId"] = request.OrganizationalUnitId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsers",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for EIAM account information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public ListUsersResponse ListUsers(string instanceId, string applicationId, ListUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUsersHeaders headers = new ListUsersHeaders();
            return ListUsersWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query for EIAM account information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public async Task<ListUsersResponse> ListUsersAsync(string instanceId, string applicationId, ListUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUsersHeaders headers = new ListUsersHeaders();
            return await ListUsersWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries accounts in an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersForGroupRequest
        /// </param>
        /// <param name="headers">
        /// ListUsersForGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersForGroupResponse
        /// </returns>
        public ListUsersForGroupResponse ListUsersForGroupWithOptions(string instanceId, string applicationId, string groupId, ListUsersForGroupRequest request, ListUsersForGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsersForGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/listUsersForGroup",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersForGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries accounts in an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersForGroupRequest
        /// </param>
        /// <param name="headers">
        /// ListUsersForGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersForGroupResponse
        /// </returns>
        public async Task<ListUsersForGroupResponse> ListUsersForGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, ListUsersForGroupRequest request, ListUsersForGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsersForGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/listUsersForGroup",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersForGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries accounts in an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersForGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersForGroupResponse
        /// </returns>
        public ListUsersForGroupResponse ListUsersForGroup(string instanceId, string applicationId, string groupId, ListUsersForGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUsersForGroupHeaders headers = new ListUsersForGroupHeaders();
            return ListUsersForGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries accounts in an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersForGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersForGroupResponse
        /// </returns>
        public async Task<ListUsersForGroupResponse> ListUsersForGroupAsync(string instanceId, string applicationId, string groupId, ListUsersForGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUsersForGroupHeaders headers = new ListUsersForGroupHeaders();
            return await ListUsersForGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the temporary access credentials for a cloud account role.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain cloud account role access credentials.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCloudAccountRoleAccessCredentialRequest
        /// </param>
        /// <param name="headers">
        /// ObtainCloudAccountRoleAccessCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainCloudAccountRoleAccessCredentialResponse
        /// </returns>
        public ObtainCloudAccountRoleAccessCredentialResponse ObtainCloudAccountRoleAccessCredentialWithOptions(string instanceId, ObtainCloudAccountRoleAccessCredentialRequest request, ObtainCloudAccountRoleAccessCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CloudAccountRoleExternalId))
            {
                query["cloudAccountRoleExternalId"] = request.CloudAccountRoleExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationSeconds))
            {
                query["durationSeconds"] = request.DurationSeconds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainCloudAccountRoleAccessCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/cloudAccountRoles/_/actions/obtainAccessCredential",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainCloudAccountRoleAccessCredentialResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the temporary access credentials for a cloud account role.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain cloud account role access credentials.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCloudAccountRoleAccessCredentialRequest
        /// </param>
        /// <param name="headers">
        /// ObtainCloudAccountRoleAccessCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainCloudAccountRoleAccessCredentialResponse
        /// </returns>
        public async Task<ObtainCloudAccountRoleAccessCredentialResponse> ObtainCloudAccountRoleAccessCredentialWithOptionsAsync(string instanceId, ObtainCloudAccountRoleAccessCredentialRequest request, ObtainCloudAccountRoleAccessCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CloudAccountRoleExternalId))
            {
                query["cloudAccountRoleExternalId"] = request.CloudAccountRoleExternalId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DurationSeconds))
            {
                query["durationSeconds"] = request.DurationSeconds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainCloudAccountRoleAccessCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/cloudAccountRoles/_/actions/obtainAccessCredential",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainCloudAccountRoleAccessCredentialResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the temporary access credentials for a cloud account role.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain cloud account role access credentials.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCloudAccountRoleAccessCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainCloudAccountRoleAccessCredentialResponse
        /// </returns>
        public ObtainCloudAccountRoleAccessCredentialResponse ObtainCloudAccountRoleAccessCredential(string instanceId, ObtainCloudAccountRoleAccessCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainCloudAccountRoleAccessCredentialHeaders headers = new ObtainCloudAccountRoleAccessCredentialHeaders();
            return ObtainCloudAccountRoleAccessCredentialWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the temporary access credentials for a cloud account role.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass has the functional authorization to access the built-in Privileged Access Management (PAM) application of IDaaS and obtain cloud account role access credentials.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|cloud_account_role:obtain_access_credential</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCloudAccountRoleAccessCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainCloudAccountRoleAccessCredentialResponse
        /// </returns>
        public async Task<ObtainCloudAccountRoleAccessCredentialResponse> ObtainCloudAccountRoleAccessCredentialAsync(string instanceId, ObtainCloudAccountRoleAccessCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainCloudAccountRoleAccessCredentialHeaders headers = new ObtainCloudAccountRoleAccessCredentialHeaders();
            return await ObtainCloudAccountRoleAccessCredentialWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries credential information and retrieves the credential plaintext.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the access token passed in has the functional authorization to obtain static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCredentialRequest
        /// </param>
        /// <param name="headers">
        /// ObtainCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainCredentialResponse
        /// </returns>
        public ObtainCredentialResponse ObtainCredentialWithOptions(string instanceId, ObtainCredentialRequest request, ObtainCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialIdentifier))
            {
                query["credentialIdentifier"] = request.CredentialIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/credentials/_/actions/obtain",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainCredentialResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries credential information and retrieves the credential plaintext.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the access token passed in has the functional authorization to obtain static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCredentialRequest
        /// </param>
        /// <param name="headers">
        /// ObtainCredentialHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainCredentialResponse
        /// </returns>
        public async Task<ObtainCredentialResponse> ObtainCredentialWithOptionsAsync(string instanceId, ObtainCredentialRequest request, ObtainCredentialHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialIdentifier))
            {
                query["credentialIdentifier"] = request.CredentialIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainCredential",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/credentials/_/actions/obtain",
                Method = "GET",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainCredentialResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries credential information and retrieves the credential plaintext.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the access token passed in has the functional authorization to obtain static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainCredentialResponse
        /// </returns>
        public ObtainCredentialResponse ObtainCredential(string instanceId, ObtainCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainCredentialHeaders headers = new ObtainCredentialHeaders();
            return ObtainCredentialWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries credential information and retrieves the credential plaintext.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the access token passed in has the functional authorization to obtain static credentials for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|credential:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainCredentialRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainCredentialResponse
        /// </returns>
        public async Task<ObtainCredentialResponse> ObtainCredentialAsync(string instanceId, ObtainCredentialRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainCredentialHeaders headers = new ObtainCredentialHeaders();
            return await ObtainCredentialWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the plaintext of a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to access the &quot;Obtain Authentication Token&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// ObtainJwtAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenResponse
        /// </returns>
        public ObtainJwtAuthenticationTokenResponse ObtainJwtAuthenticationTokenWithOptions(string instanceId, ObtainJwtAuthenticationTokenRequest request, ObtainJwtAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthenticationTokenId))
            {
                body["authenticationTokenId"] = request.AuthenticationTokenId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainJwtAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/obtainJwt",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainJwtAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the plaintext of a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to access the &quot;Obtain Authentication Token&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// ObtainJwtAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenResponse
        /// </returns>
        public async Task<ObtainJwtAuthenticationTokenResponse> ObtainJwtAuthenticationTokenWithOptionsAsync(string instanceId, ObtainJwtAuthenticationTokenRequest request, ObtainJwtAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AuthenticationTokenId))
            {
                body["authenticationTokenId"] = request.AuthenticationTokenId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainJwtAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/obtainJwt",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainJwtAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the plaintext of a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to access the &quot;Obtain Authentication Token&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenResponse
        /// </returns>
        public ObtainJwtAuthenticationTokenResponse ObtainJwtAuthenticationToken(string instanceId, ObtainJwtAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainJwtAuthenticationTokenHeaders headers = new ObtainJwtAuthenticationTokenHeaders();
            return ObtainJwtAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the plaintext of a JWT authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs authentication and authorization based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to access the &quot;Obtain Authentication Token&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:obtain</c>.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenResponse
        /// </returns>
        public async Task<ObtainJwtAuthenticationTokenResponse> ObtainJwtAuthenticationTokenAsync(string instanceId, ObtainJwtAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ObtainJwtAuthenticationTokenHeaders headers = new ObtainJwtAuthenticationTokenHeaders();
            return await ObtainJwtAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a JWT authentication token based on a derived short token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenResponse
        /// </returns>
        public ObtainJwtAuthenticationTokenByDerivedShortTokenResponse ObtainJwtAuthenticationTokenByDerivedShortTokenWithOptions(string instanceId, ObtainJwtAuthenticationTokenByDerivedShortTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DerivedShortToken))
            {
                body["derivedShortToken"] = request.DerivedShortToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainJwtAuthenticationTokenByDerivedShortToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/obtainJwtByDerivedShortToken",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainJwtAuthenticationTokenByDerivedShortTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a JWT authentication token based on a derived short token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenResponse
        /// </returns>
        public async Task<ObtainJwtAuthenticationTokenByDerivedShortTokenResponse> ObtainJwtAuthenticationTokenByDerivedShortTokenWithOptionsAsync(string instanceId, ObtainJwtAuthenticationTokenByDerivedShortTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DerivedShortToken))
            {
                body["derivedShortToken"] = request.DerivedShortToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ObtainJwtAuthenticationTokenByDerivedShortToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/obtainJwtByDerivedShortToken",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ObtainJwtAuthenticationTokenByDerivedShortTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a JWT authentication token based on a derived short token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenResponse
        /// </returns>
        public ObtainJwtAuthenticationTokenByDerivedShortTokenResponse ObtainJwtAuthenticationTokenByDerivedShortToken(string instanceId, ObtainJwtAuthenticationTokenByDerivedShortTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ObtainJwtAuthenticationTokenByDerivedShortTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a JWT authentication token based on a derived short token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ObtainJwtAuthenticationTokenByDerivedShortTokenResponse
        /// </returns>
        public async Task<ObtainJwtAuthenticationTokenByDerivedShortTokenResponse> ObtainJwtAuthenticationTokenByDerivedShortTokenAsync(string instanceId, ObtainJwtAuthenticationTokenByDerivedShortTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ObtainJwtAuthenticationTokenByDerivedShortTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies information about an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchGroupRequest
        /// </param>
        /// <param name="headers">
        /// PatchGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchGroupResponse
        /// </returns>
        public PatchGroupResponse PatchGroupWithOptions(string instanceId, string applicationId, string groupId, PatchGroupRequest request, PatchGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                body["groupName"] = request.GroupName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies information about an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchGroupRequest
        /// </param>
        /// <param name="headers">
        /// PatchGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchGroupResponse
        /// </returns>
        public async Task<PatchGroupResponse> PatchGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, PatchGroupRequest request, PatchGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupName))
            {
                body["groupName"] = request.GroupName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies information about an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchGroupResponse
        /// </returns>
        public PatchGroupResponse PatchGroup(string instanceId, string applicationId, string groupId, PatchGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchGroupHeaders headers = new PatchGroupHeaders();
            return PatchGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies information about an Employee Identity and Access Management (EIAM) group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchGroupResponse
        /// </returns>
        public async Task<PatchGroupResponse> PatchGroupAsync(string instanceId, string applicationId, string groupId, PatchGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchGroupHeaders headers = new PatchGroupHeaders();
            return await PatchGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an EIAM organizational unit.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// PatchOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitResponse
        /// </returns>
        public PatchOrganizationalUnitResponse PatchOrganizationalUnitWithOptions(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitRequest request, PatchOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitName))
            {
                body["organizationalUnitName"] = request.OrganizationalUnitName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchOrganizationalUnitResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an EIAM organizational unit.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// PatchOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitResponse
        /// </returns>
        public async Task<PatchOrganizationalUnitResponse> PatchOrganizationalUnitWithOptionsAsync(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitRequest request, PatchOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitName))
            {
                body["organizationalUnitName"] = request.OrganizationalUnitName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchOrganizationalUnitResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an EIAM organizational unit.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitResponse
        /// </returns>
        public PatchOrganizationalUnitResponse PatchOrganizationalUnit(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchOrganizationalUnitHeaders headers = new PatchOrganizationalUnitHeaders();
            return PatchOrganizationalUnitWithOptions(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an EIAM organizational unit.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitResponse
        /// </returns>
        public async Task<PatchOrganizationalUnitResponse> PatchOrganizationalUnitAsync(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchOrganizationalUnitHeaders headers = new PatchOrganizationalUnitHeaders();
            return await PatchOrganizationalUnitWithOptionsAsync(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Moves an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitParentIdRequest
        /// </param>
        /// <param name="headers">
        /// PatchOrganizationalUnitParentIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitParentIdResponse
        /// </returns>
        public PatchOrganizationalUnitParentIdResponse PatchOrganizationalUnitParentIdWithOptions(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitParentIdRequest request, PatchOrganizationalUnitParentIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                body["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchOrganizationalUnitParentId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId) + "/parentId",
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchOrganizationalUnitParentIdResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Moves an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitParentIdRequest
        /// </param>
        /// <param name="headers">
        /// PatchOrganizationalUnitParentIdHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitParentIdResponse
        /// </returns>
        public async Task<PatchOrganizationalUnitParentIdResponse> PatchOrganizationalUnitParentIdWithOptionsAsync(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitParentIdRequest request, PatchOrganizationalUnitParentIdHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ParentId))
            {
                body["parentId"] = request.ParentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchOrganizationalUnitParentId",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/organizationalUnits/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(organizationalUnitId) + "/parentId",
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchOrganizationalUnitParentIdResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Moves an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitParentIdRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitParentIdResponse
        /// </returns>
        public PatchOrganizationalUnitParentIdResponse PatchOrganizationalUnitParentId(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitParentIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchOrganizationalUnitParentIdHeaders headers = new PatchOrganizationalUnitParentIdHeaders();
            return PatchOrganizationalUnitParentIdWithOptions(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Moves an organizational unit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// PatchOrganizationalUnitParentIdRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchOrganizationalUnitParentIdResponse
        /// </returns>
        public async Task<PatchOrganizationalUnitParentIdResponse> PatchOrganizationalUnitParentIdAsync(string instanceId, string applicationId, string organizationalUnitId, PatchOrganizationalUnitParentIdRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchOrganizationalUnitParentIdHeaders headers = new PatchOrganizationalUnitParentIdHeaders();
            return await PatchOrganizationalUnitParentIdWithOptionsAsync(instanceId, applicationId, organizationalUnitId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchUserRequest
        /// </param>
        /// <param name="headers">
        /// PatchUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchUserResponse
        /// </returns>
        public PatchUserResponse PatchUserWithOptions(string instanceId, string applicationId, string userId, PatchUserRequest request, PatchUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomFields))
            {
                body["customFields"] = request.CustomFields;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmailVerified))
            {
                body["emailVerified"] = request.EmailVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberVerified))
            {
                body["phoneNumberVerified"] = request.PhoneNumberVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneRegion))
            {
                body["phoneRegion"] = request.PhoneRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchUserResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchUserRequest
        /// </param>
        /// <param name="headers">
        /// PatchUserHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PatchUserResponse
        /// </returns>
        public async Task<PatchUserResponse> PatchUserWithOptionsAsync(string instanceId, string applicationId, string userId, PatchUserRequest request, PatchUserHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomFields))
            {
                body["customFields"] = request.CustomFields;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayName))
            {
                body["displayName"] = request.DisplayName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Email))
            {
                body["email"] = request.Email;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmailVerified))
            {
                body["emailVerified"] = request.EmailVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumber))
            {
                body["phoneNumber"] = request.PhoneNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneNumberVerified))
            {
                body["phoneNumberVerified"] = request.PhoneNumberVerified;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneRegion))
            {
                body["phoneRegion"] = request.PhoneRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Username))
            {
                body["username"] = request.Username;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PatchUser",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId),
                Method = "PATCH",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<PatchUserResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchUserRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchUserResponse
        /// </returns>
        public PatchUserResponse PatchUser(string instanceId, string applicationId, string userId, PatchUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchUserHeaders headers = new PatchUserHeaders();
            return PatchUserWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies an Employee Identity and Access Management (EIAM) account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The operation conforms to the HTTP PATCH request method. The value of a parameter is modified only if the parameter is specified in the request.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// PatchUserRequest
        /// </param>
        /// 
        /// <returns>
        /// PatchUserResponse
        /// </returns>
        public async Task<PatchUserResponse> PatchUserAsync(string instanceId, string applicationId, string userId, PatchUserRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            PatchUserHeaders headers = new PatchUserHeaders();
            return await PatchUserWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass is authorized with the Manage Authentication Tokens permission for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// ReinstateAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenResponse
        /// </returns>
        public ReinstateAuthenticationTokenResponse ReinstateAuthenticationTokenWithOptions(string instanceId, ReinstateAuthenticationTokenRequest request, ReinstateAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReinstateAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/reinstate",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<ReinstateAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass is authorized with the Manage Authentication Tokens permission for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// ReinstateAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenResponse
        /// </returns>
        public async Task<ReinstateAuthenticationTokenResponse> ReinstateAuthenticationTokenWithOptionsAsync(string instanceId, ReinstateAuthenticationTokenRequest request, ReinstateAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReinstateAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/reinstate",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<ReinstateAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass is authorized with the Manage Authentication Tokens permission for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenResponse
        /// </returns>
        public ReinstateAuthenticationTokenResponse ReinstateAuthenticationToken(string instanceId, ReinstateAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ReinstateAuthenticationTokenHeaders headers = new ReinstateAuthenticationTokenHeaders();
            return ReinstateAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Make sure that the access token you pass is authorized with the Manage Authentication Tokens permission for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenResponse
        /// </returns>
        public async Task<ReinstateAuthenticationTokenResponse> ReinstateAuthenticationTokenAsync(string instanceId, ReinstateAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ReinstateAuthenticationTokenHeaders headers = new ReinstateAuthenticationTokenHeaders();
            return await ReinstateAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to manage authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenByConsumerRequest
        /// </param>
        /// <param name="headers">
        /// ReinstateAuthenticationTokenByConsumerHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenByConsumerResponse
        /// </returns>
        public ReinstateAuthenticationTokenByConsumerResponse ReinstateAuthenticationTokenByConsumerWithOptions(string instanceId, ReinstateAuthenticationTokenByConsumerRequest request, ReinstateAuthenticationTokenByConsumerHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReinstateAuthenticationTokenByConsumer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/reinstateByConsumer",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<ReinstateAuthenticationTokenByConsumerResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to manage authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenByConsumerRequest
        /// </param>
        /// <param name="headers">
        /// ReinstateAuthenticationTokenByConsumerHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenByConsumerResponse
        /// </returns>
        public async Task<ReinstateAuthenticationTokenByConsumerResponse> ReinstateAuthenticationTokenByConsumerWithOptionsAsync(string instanceId, ReinstateAuthenticationTokenByConsumerRequest request, ReinstateAuthenticationTokenByConsumerHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ReinstateAuthenticationTokenByConsumer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/reinstateByConsumer",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<ReinstateAuthenticationTokenByConsumerResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to manage authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenByConsumerRequest
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenByConsumerResponse
        /// </returns>
        public ReinstateAuthenticationTokenByConsumerResponse ReinstateAuthenticationTokenByConsumer(string instanceId, ReinstateAuthenticationTokenByConsumerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ReinstateAuthenticationTokenByConsumerHeaders headers = new ReinstateAuthenticationTokenByConsumerHeaders();
            return ReinstateAuthenticationTokenByConsumerWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Recovers an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API authenticates and authorizes requests based on an access token issued by IDaaS.
        /// Ensure that the provided access token is authorized to manage authentication tokens in the built-in Privileged Access Management (PAM) application of IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ReinstateAuthenticationTokenByConsumerRequest
        /// </param>
        /// 
        /// <returns>
        /// ReinstateAuthenticationTokenByConsumerResponse
        /// </returns>
        public async Task<ReinstateAuthenticationTokenByConsumerResponse> ReinstateAuthenticationTokenByConsumerAsync(string instanceId, ReinstateAuthenticationTokenByConsumerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ReinstateAuthenticationTokenByConsumerHeaders headers = new ReinstateAuthenticationTokenByConsumerHeaders();
            return await ReinstateAuthenticationTokenByConsumerWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an EIAM account from one or more EIAM organizational units. The operation succeeds even if the account is not in the specified organizational units.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUserFromOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// RemoveUserFromOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveUserFromOrganizationalUnitsResponse
        /// </returns>
        public RemoveUserFromOrganizationalUnitsResponse RemoveUserFromOrganizationalUnitsWithOptions(string instanceId, string applicationId, string userId, RemoveUserFromOrganizationalUnitsRequest request, RemoveUserFromOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitIds))
            {
                body["organizationalUnitIds"] = request.OrganizationalUnitIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveUserFromOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/removeUserFromOrganizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveUserFromOrganizationalUnitsResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an EIAM account from one or more EIAM organizational units. The operation succeeds even if the account is not in the specified organizational units.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUserFromOrganizationalUnitsRequest
        /// </param>
        /// <param name="headers">
        /// RemoveUserFromOrganizationalUnitsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveUserFromOrganizationalUnitsResponse
        /// </returns>
        public async Task<RemoveUserFromOrganizationalUnitsResponse> RemoveUserFromOrganizationalUnitsWithOptionsAsync(string instanceId, string applicationId, string userId, RemoveUserFromOrganizationalUnitsRequest request, RemoveUserFromOrganizationalUnitsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitIds))
            {
                body["organizationalUnitIds"] = request.OrganizationalUnitIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveUserFromOrganizationalUnits",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/removeUserFromOrganizationalUnits",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveUserFromOrganizationalUnitsResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an EIAM account from one or more EIAM organizational units. The operation succeeds even if the account is not in the specified organizational units.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUserFromOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveUserFromOrganizationalUnitsResponse
        /// </returns>
        public RemoveUserFromOrganizationalUnitsResponse RemoveUserFromOrganizationalUnits(string instanceId, string applicationId, string userId, RemoveUserFromOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RemoveUserFromOrganizationalUnitsHeaders headers = new RemoveUserFromOrganizationalUnitsHeaders();
            return RemoveUserFromOrganizationalUnitsWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes an EIAM account from one or more EIAM organizational units. The operation succeeds even if the account is not in the specified organizational units.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUserFromOrganizationalUnitsRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveUserFromOrganizationalUnitsResponse
        /// </returns>
        public async Task<RemoveUserFromOrganizationalUnitsResponse> RemoveUserFromOrganizationalUnitsAsync(string instanceId, string applicationId, string userId, RemoveUserFromOrganizationalUnitsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RemoveUserFromOrganizationalUnitsHeaders headers = new RemoveUserFromOrganizationalUnitsHeaders();
            return await RemoveUserFromOrganizationalUnitsWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes multiple Employee Identity and Access Management (EIAM) accounts from an EIAM group. If an account does not belong to the group, the removal succeeds by default.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUsersFromGroupRequest
        /// </param>
        /// <param name="headers">
        /// RemoveUsersFromGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveUsersFromGroupResponse
        /// </returns>
        public RemoveUsersFromGroupResponse RemoveUsersFromGroupWithOptions(string instanceId, string applicationId, string groupId, RemoveUsersFromGroupRequest request, RemoveUsersFromGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserIds))
            {
                body["userIds"] = request.UserIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveUsersFromGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/removeUsersFromGroup",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveUsersFromGroupResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes multiple Employee Identity and Access Management (EIAM) accounts from an EIAM group. If an account does not belong to the group, the removal succeeds by default.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUsersFromGroupRequest
        /// </param>
        /// <param name="headers">
        /// RemoveUsersFromGroupHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveUsersFromGroupResponse
        /// </returns>
        public async Task<RemoveUsersFromGroupResponse> RemoveUsersFromGroupWithOptionsAsync(string instanceId, string applicationId, string groupId, RemoveUsersFromGroupRequest request, RemoveUsersFromGroupHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserIds))
            {
                body["userIds"] = request.UserIds;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveUsersFromGroup",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/groups/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(groupId) + "/actions/removeUsersFromGroup",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RemoveUsersFromGroupResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes multiple Employee Identity and Access Management (EIAM) accounts from an EIAM group. If an account does not belong to the group, the removal succeeds by default.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUsersFromGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveUsersFromGroupResponse
        /// </returns>
        public RemoveUsersFromGroupResponse RemoveUsersFromGroup(string instanceId, string applicationId, string groupId, RemoveUsersFromGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RemoveUsersFromGroupHeaders headers = new RemoveUsersFromGroupHeaders();
            return RemoveUsersFromGroupWithOptions(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Removes multiple Employee Identity and Access Management (EIAM) accounts from an EIAM group. If an account does not belong to the group, the removal succeeds by default.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RemoveUsersFromGroupRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveUsersFromGroupResponse
        /// </returns>
        public async Task<RemoveUsersFromGroupResponse> RemoveUsersFromGroupAsync(string instanceId, string applicationId, string groupId, RemoveUsersFromGroupRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RemoveUsersFromGroupHeaders headers = new RemoveUsersFromGroupHeaders();
            return await RemoveUsersFromGroupWithOptionsAsync(instanceId, applicationId, groupId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the provided access token is authorized to manage authentication tokens for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT-based authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// RevokeAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenResponse
        /// </returns>
        public RevokeAuthenticationTokenResponse RevokeAuthenticationTokenWithOptions(string instanceId, RevokeAuthenticationTokenRequest request, RevokeAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/revoke",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RevokeAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the provided access token is authorized to manage authentication tokens for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT-based authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// RevokeAuthenticationTokenHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenResponse
        /// </returns>
        public async Task<RevokeAuthenticationTokenResponse> RevokeAuthenticationTokenWithOptionsAsync(string instanceId, RevokeAuthenticationTokenRequest request, RevokeAuthenticationTokenHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/revoke",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RevokeAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the provided access token is authorized to manage authentication tokens for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT-based authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenResponse
        /// </returns>
        public RevokeAuthenticationTokenResponse RevokeAuthenticationToken(string instanceId, RevokeAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RevokeAuthenticationTokenHeaders headers = new RevokeAuthenticationTokenHeaders();
            return RevokeAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API uses an access token issued by IDaaS for authentication and authorization.
        /// Ensure that the provided access token is authorized to manage authentication tokens for the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT-based authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenResponse
        /// </returns>
        public async Task<RevokeAuthenticationTokenResponse> RevokeAuthenticationTokenAsync(string instanceId, RevokeAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RevokeAuthenticationTokenHeaders headers = new RevokeAuthenticationTokenHeaders();
            return await RevokeAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs identity authentication and authorization based on the access token issued by IDaaS.
        /// Ensure that the access token you pass has the required permissions to access the &quot;Manage Authentication Tokens&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenByConsumerRequest
        /// </param>
        /// <param name="headers">
        /// RevokeAuthenticationTokenByConsumerHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenByConsumerResponse
        /// </returns>
        public RevokeAuthenticationTokenByConsumerResponse RevokeAuthenticationTokenByConsumerWithOptions(string instanceId, RevokeAuthenticationTokenByConsumerRequest request, RevokeAuthenticationTokenByConsumerHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeAuthenticationTokenByConsumer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/revokeByConsumer",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RevokeAuthenticationTokenByConsumerResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs identity authentication and authorization based on the access token issued by IDaaS.
        /// Ensure that the access token you pass has the required permissions to access the &quot;Manage Authentication Tokens&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenByConsumerRequest
        /// </param>
        /// <param name="headers">
        /// RevokeAuthenticationTokenByConsumerHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenByConsumerResponse
        /// </returns>
        public async Task<RevokeAuthenticationTokenByConsumerResponse> RevokeAuthenticationTokenByConsumerWithOptionsAsync(string instanceId, RevokeAuthenticationTokenByConsumerRequest request, RevokeAuthenticationTokenByConsumerHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConsumerId))
            {
                body["consumerId"] = request.ConsumerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CredentialProviderIdentifier))
            {
                body["credentialProviderIdentifier"] = request.CredentialProviderIdentifier;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeAuthenticationTokenByConsumer",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/revokeByConsumer",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<RevokeAuthenticationTokenByConsumerResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs identity authentication and authorization based on the access token issued by IDaaS.
        /// Ensure that the access token you pass has the required permissions to access the &quot;Manage Authentication Tokens&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenByConsumerRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenByConsumerResponse
        /// </returns>
        public RevokeAuthenticationTokenByConsumerResponse RevokeAuthenticationTokenByConsumer(string instanceId, RevokeAuthenticationTokenByConsumerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RevokeAuthenticationTokenByConsumerHeaders headers = new RevokeAuthenticationTokenByConsumerHeaders();
            return RevokeAuthenticationTokenByConsumerWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes an authentication token based on the consumer.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This API performs identity authentication and authorization based on the access token issued by IDaaS.
        /// Ensure that the access token you pass has the required permissions to access the &quot;Manage Authentication Tokens&quot; feature of the built-in Privileged Access Management (PAM) application in IDaaS.</para>
        /// <remarks>
        /// <para>The corresponding scope is <c>urn:cloud:idaas:pam|authentication_token:manage</c>.
        /// Notice: Currently, only JWT authentication tokens support this operation.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RevokeAuthenticationTokenByConsumerRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeAuthenticationTokenByConsumerResponse
        /// </returns>
        public async Task<RevokeAuthenticationTokenByConsumerResponse> RevokeAuthenticationTokenByConsumerAsync(string instanceId, RevokeAuthenticationTokenByConsumerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RevokeAuthenticationTokenByConsumerHeaders headers = new RevokeAuthenticationTokenByConsumerHeaders();
            return await RevokeAuthenticationTokenByConsumerWithOptionsAsync(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes a specified access token or refresh token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenResponse
        /// </returns>
        public RevokeTokenResponse RevokeTokenWithOptions(string instanceId, string applicationId, RevokeTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                query["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                query["token_type_hint"] = request.TokenTypeHint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/revoke",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RevokeTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes a specified access token or refresh token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenResponse
        /// </returns>
        public async Task<RevokeTokenResponse> RevokeTokenWithOptionsAsync(string instanceId, string applicationId, RevokeTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientId))
            {
                query["client_id"] = request.ClientId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientSecret))
            {
                query["client_secret"] = request.ClientSecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                query["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                query["token_type_hint"] = request.TokenTypeHint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RevokeToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/oauth2/revoke",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RevokeTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes a specified access token or refresh token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenResponse
        /// </returns>
        public RevokeTokenResponse RevokeToken(string instanceId, string applicationId, RevokeTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RevokeTokenWithOptions(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Revokes a specified access token or refresh token.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RevokeTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// RevokeTokenResponse
        /// </returns>
        public async Task<RevokeTokenResponse> RevokeTokenAsync(string instanceId, string applicationId, RevokeTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RevokeTokenWithOptionsAsync(instanceId, applicationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the primary organization for an EIAM account. This operation removes the account from the old primary organization and adds it to the new one.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetUserPrimaryOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// SetUserPrimaryOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetUserPrimaryOrganizationalUnitResponse
        /// </returns>
        public SetUserPrimaryOrganizationalUnitResponse SetUserPrimaryOrganizationalUnitWithOptions(string instanceId, string applicationId, string userId, SetUserPrimaryOrganizationalUnitRequest request, SetUserPrimaryOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitId))
            {
                body["organizationalUnitId"] = request.OrganizationalUnitId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetUserPrimaryOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/setUserPrimaryOrganizationalUnit",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<SetUserPrimaryOrganizationalUnitResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the primary organization for an EIAM account. This operation removes the account from the old primary organization and adds it to the new one.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetUserPrimaryOrganizationalUnitRequest
        /// </param>
        /// <param name="headers">
        /// SetUserPrimaryOrganizationalUnitHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SetUserPrimaryOrganizationalUnitResponse
        /// </returns>
        public async Task<SetUserPrimaryOrganizationalUnitResponse> SetUserPrimaryOrganizationalUnitWithOptionsAsync(string instanceId, string applicationId, string userId, SetUserPrimaryOrganizationalUnitRequest request, SetUserPrimaryOrganizationalUnitHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrganizationalUnitId))
            {
                body["organizationalUnitId"] = request.OrganizationalUnitId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SetUserPrimaryOrganizationalUnit",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/setUserPrimaryOrganizationalUnit",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<SetUserPrimaryOrganizationalUnitResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the primary organization for an EIAM account. This operation removes the account from the old primary organization and adds it to the new one.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetUserPrimaryOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// SetUserPrimaryOrganizationalUnitResponse
        /// </returns>
        public SetUserPrimaryOrganizationalUnitResponse SetUserPrimaryOrganizationalUnit(string instanceId, string applicationId, string userId, SetUserPrimaryOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SetUserPrimaryOrganizationalUnitHeaders headers = new SetUserPrimaryOrganizationalUnitHeaders();
            return SetUserPrimaryOrganizationalUnitWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sets the primary organization for an EIAM account. This operation removes the account from the old primary organization and adds it to the new one.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SetUserPrimaryOrganizationalUnitRequest
        /// </param>
        /// 
        /// <returns>
        /// SetUserPrimaryOrganizationalUnitResponse
        /// </returns>
        public async Task<SetUserPrimaryOrganizationalUnitResponse> SetUserPrimaryOrganizationalUnitAsync(string instanceId, string applicationId, string userId, SetUserPrimaryOrganizationalUnitRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SetUserPrimaryOrganizationalUnitHeaders headers = new SetUserPrimaryOrganizationalUnitHeaders();
            return await SetUserPrimaryOrganizationalUnitWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the password information of a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUserPasswordRequest
        /// </param>
        /// <param name="headers">
        /// UpdateUserPasswordHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUserPasswordResponse
        /// </returns>
        public UpdateUserPasswordResponse UpdateUserPasswordWithOptions(string instanceId, string applicationId, string userId, UpdateUserPasswordRequest request, UpdateUserPasswordHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                body["password"] = request.Password;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUserPassword",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/updateUserPassword",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<UpdateUserPasswordResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the password information of a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUserPasswordRequest
        /// </param>
        /// <param name="headers">
        /// UpdateUserPasswordHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUserPasswordResponse
        /// </returns>
        public async Task<UpdateUserPasswordResponse> UpdateUserPasswordWithOptionsAsync(string instanceId, string applicationId, string userId, UpdateUserPasswordRequest request, UpdateUserPasswordHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Password))
            {
                body["password"] = request.Password;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Authorization))
            {
                realHeaders["Authorization"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Authorization);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUserPassword",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(applicationId) + "/users/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(userId) + "/actions/updateUserPassword",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "none",
            };
            return TeaModel.ToObject<UpdateUserPasswordResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the password information of a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUserPasswordRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUserPasswordResponse
        /// </returns>
        public UpdateUserPasswordResponse UpdateUserPassword(string instanceId, string applicationId, string userId, UpdateUserPasswordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateUserPasswordHeaders headers = new UpdateUserPasswordHeaders();
            return UpdateUserPasswordWithOptions(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the password information of a specified EIAM account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUserPasswordRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUserPasswordResponse
        /// </returns>
        public async Task<UpdateUserPasswordResponse> UpdateUserPasswordAsync(string instanceId, string applicationId, string userId, UpdateUserPasswordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateUserPasswordHeaders headers = new UpdateUserPasswordHeaders();
            return await UpdateUserPasswordWithOptionsAsync(instanceId, applicationId, userId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Currently, only JWT authentication tokens support this operation.</notice></para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateAuthenticationTokenResponse
        /// </returns>
        public ValidateAuthenticationTokenResponse ValidateAuthenticationTokenWithOptions(string instanceId, ValidateAuthenticationTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/validate",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateAuthenticationTokenResponse>(DoROARequest(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Currently, only JWT authentication tokens support this operation.</notice></para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateAuthenticationTokenRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateAuthenticationTokenResponse
        /// </returns>
        public async Task<ValidateAuthenticationTokenResponse> ValidateAuthenticationTokenWithOptionsAsync(string instanceId, ValidateAuthenticationTokenRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Token))
            {
                body["token"] = request.Token;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TokenTypeHint))
            {
                body["token_type_hint"] = request.TokenTypeHint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateAuthenticationToken",
                Version = "2022-02-25",
                Protocol = "HTTPS",
                Pathname = "/v2/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/authenticationTokens/_/actions/validate",
                Method = "POST",
                AuthType = "Anonymous",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateAuthenticationTokenResponse>(await DoROARequestAsync(params_.Action, params_.Version, params_.Protocol, params_.Method, params_.AuthType, params_.Pathname, params_.BodyType, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Currently, only JWT authentication tokens support this operation.</notice></para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateAuthenticationTokenResponse
        /// </returns>
        public ValidateAuthenticationTokenResponse ValidateAuthenticationToken(string instanceId, ValidateAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ValidateAuthenticationTokenWithOptions(instanceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates an authentication token.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para>Notice: Currently, only JWT authentication tokens support this operation.</notice></para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateAuthenticationTokenRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateAuthenticationTokenResponse
        /// </returns>
        public async Task<ValidateAuthenticationTokenResponse> ValidateAuthenticationTokenAsync(string instanceId, ValidateAuthenticationTokenRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ValidateAuthenticationTokenWithOptionsAsync(instanceId, request, headers, runtime);
        }

    }
}
