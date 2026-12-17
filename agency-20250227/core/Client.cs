// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Agency20250227.Models;

namespace AlibabaCloud.SDK.Agency20250227
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "Agency";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-northeast-1", "agency.aliyuncs.com"},
                {"ap-northeast-2-pop", "agency.aliyuncs.com"},
                {"ap-south-1", "agency.aliyuncs.com"},
                {"ap-southeast-2", "agency.aliyuncs.com"},
                {"ap-southeast-3", "agency.aliyuncs.com"},
                {"ap-southeast-5", "agency.aliyuncs.com"},
                {"cn-beijing", "agency.aliyuncs.com"},
                {"cn-beijing-finance-1", "agency.aliyuncs.com"},
                {"cn-beijing-finance-pop", "agency.aliyuncs.com"},
                {"cn-beijing-gov-1", "agency.aliyuncs.com"},
                {"cn-beijing-nu16-b01", "agency.aliyuncs.com"},
                {"cn-chengdu", "agency.aliyuncs.com"},
                {"cn-edge-1", "agency.aliyuncs.com"},
                {"cn-fujian", "agency.aliyuncs.com"},
                {"cn-haidian-cm12-c01", "agency.aliyuncs.com"},
                {"cn-hangzhou", "agency.aliyuncs.com"},
                {"cn-hangzhou-bj-b01", "agency.aliyuncs.com"},
                {"cn-hangzhou-finance", "agency.aliyuncs.com"},
                {"cn-hangzhou-internal-prod-1", "agency.aliyuncs.com"},
                {"cn-hangzhou-internal-test-1", "agency.aliyuncs.com"},
                {"cn-hangzhou-internal-test-2", "agency.aliyuncs.com"},
                {"cn-hangzhou-internal-test-3", "agency.aliyuncs.com"},
                {"cn-hangzhou-test-306", "agency.aliyuncs.com"},
                {"cn-hongkong", "agency.aliyuncs.com"},
                {"cn-hongkong-finance-pop", "agency.aliyuncs.com"},
                {"cn-huhehaote", "agency.aliyuncs.com"},
                {"cn-huhehaote-nebula-1", "agency.aliyuncs.com"},
                {"cn-north-2-gov-1", "agency.aliyuncs.com"},
                {"cn-qingdao", "agency.aliyuncs.com"},
                {"cn-qingdao-nebula", "agency.aliyuncs.com"},
                {"cn-shanghai", "agency.aliyuncs.com"},
                {"cn-shanghai-et15-b01", "agency.aliyuncs.com"},
                {"cn-shanghai-et2-b01", "agency.aliyuncs.com"},
                {"cn-shanghai-finance-1", "agency.aliyuncs.com"},
                {"cn-shanghai-inner", "agency.aliyuncs.com"},
                {"cn-shanghai-internal-test-1", "agency.aliyuncs.com"},
                {"cn-shenzhen", "agency.aliyuncs.com"},
                {"cn-shenzhen-finance-1", "agency.aliyuncs.com"},
                {"cn-shenzhen-inner", "agency.aliyuncs.com"},
                {"cn-shenzhen-st4-d01", "agency.aliyuncs.com"},
                {"cn-shenzhen-su18-b01", "agency.aliyuncs.com"},
                {"cn-wuhan", "agency.aliyuncs.com"},
                {"cn-wulanchabu", "agency.aliyuncs.com"},
                {"cn-yushanfang", "agency.aliyuncs.com"},
                {"cn-zhangbei", "agency.aliyuncs.com"},
                {"cn-zhangbei-na61-b01", "agency.aliyuncs.com"},
                {"cn-zhangjiakou", "agency.aliyuncs.com"},
                {"cn-zhangjiakou-na62-a01", "agency.aliyuncs.com"},
                {"cn-zhengzhou-nebula-1", "agency.aliyuncs.com"},
                {"eu-central-1", "agency.aliyuncs.com"},
                {"eu-west-1", "agency.aliyuncs.com"},
                {"eu-west-1-oxs", "agency.aliyuncs.com"},
                {"me-east-1", "agency.aliyuncs.com"},
                {"rus-west-1-pop", "agency.aliyuncs.com"},
                {"us-east-1", "agency.aliyuncs.com"},
                {"us-west-1", "agency.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("agency", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Creates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteCreateResponse
        /// </returns>
        public CustomerNoteCreateResponse CustomerNoteCreateWithOptions(CustomerNoteCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactInformation))
            {
                body["ContactInformation"] = request.ContactInformation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactName))
            {
                body["ContactName"] = request.ContactName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteContent))
            {
                body["NoteContent"] = request.NoteContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TouchDate))
            {
                body["TouchDate"] = request.TouchDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteCreate",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteCreateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteCreateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteCreateResponse
        /// </returns>
        public async Task<CustomerNoteCreateResponse> CustomerNoteCreateWithOptionsAsync(CustomerNoteCreateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactInformation))
            {
                body["ContactInformation"] = request.ContactInformation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactName))
            {
                body["ContactName"] = request.ContactName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteContent))
            {
                body["NoteContent"] = request.NoteContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TouchDate))
            {
                body["TouchDate"] = request.TouchDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteCreate",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteCreateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteCreateResponse
        /// </returns>
        public CustomerNoteCreateResponse CustomerNoteCreate(CustomerNoteCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CustomerNoteCreateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteCreateRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteCreateResponse
        /// </returns>
        public async Task<CustomerNoteCreateResponse> CustomerNoteCreateAsync(CustomerNoteCreateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CustomerNoteCreateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteEditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteEditResponse
        /// </returns>
        public CustomerNoteEditResponse CustomerNoteEditWithOptions(CustomerNoteEditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactInformation))
            {
                body["ContactInformation"] = request.ContactInformation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactName))
            {
                body["ContactName"] = request.ContactName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteContent))
            {
                body["NoteContent"] = request.NoteContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteId))
            {
                body["NoteId"] = request.NoteId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TouchDate))
            {
                body["TouchDate"] = request.TouchDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteEdit",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteEditResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteEditRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteEditResponse
        /// </returns>
        public async Task<CustomerNoteEditResponse> CustomerNoteEditWithOptionsAsync(CustomerNoteEditRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactInformation))
            {
                body["ContactInformation"] = request.ContactInformation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ContactName))
            {
                body["ContactName"] = request.ContactName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteContent))
            {
                body["NoteContent"] = request.NoteContent;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteId))
            {
                body["NoteId"] = request.NoteId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TouchDate))
            {
                body["TouchDate"] = request.TouchDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteEdit",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteEditResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteEditRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteEditResponse
        /// </returns>
        public CustomerNoteEditResponse CustomerNoteEdit(CustomerNoteEditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CustomerNoteEditWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteEditRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteEditResponse
        /// </returns>
        public async Task<CustomerNoteEditResponse> CustomerNoteEditAsync(CustomerNoteEditRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CustomerNoteEditWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of customer notes by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListResponse
        /// </returns>
        public CustomerNoteListResponse CustomerNoteListWithOptions(CustomerNoteListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                body["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of customer notes by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListResponse
        /// </returns>
        public async Task<CustomerNoteListResponse> CustomerNoteListWithOptionsAsync(CustomerNoteListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                body["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of customer notes by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListResponse
        /// </returns>
        public CustomerNoteListResponse CustomerNoteList(CustomerNoteListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CustomerNoteListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of customer notes by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListResponse
        /// </returns>
        public async Task<CustomerNoteListResponse> CustomerNoteListAsync(CustomerNoteListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CustomerNoteListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListDetailResponse
        /// </returns>
        public CustomerNoteListDetailResponse CustomerNoteListDetailWithOptions(CustomerNoteListDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteId))
            {
                body["NoteId"] = request.NoteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteListDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteListDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListDetailResponse
        /// </returns>
        public async Task<CustomerNoteListDetailResponse> CustomerNoteListDetailWithOptionsAsync(CustomerNoteListDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoteId))
            {
                body["NoteId"] = request.NoteId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CustomerNoteListDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CustomerNoteListDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListDetailResponse
        /// </returns>
        public CustomerNoteListDetailResponse CustomerNoteListDetail(CustomerNoteListDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CustomerNoteListDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a customer note.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CustomerNoteListDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// CustomerNoteListDetailResponse
        /// </returns>
        public async Task<CustomerNoteListDetailResponse> CustomerNoteListDetailAsync(CustomerNoteListDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CustomerNoteListDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the bill export file for a specific billing cycle of a domestic partner and pushes the file to the OSS bucket specified by the partner.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <ol>
        /// <item><description>You must call this operation by using an Alibaba Cloud account (Alibaba Cloud UID).</description></item>
        /// <item><description>The caller must be a valid ecosystem distribution partner.</description></item>
        /// <item><description>If you call this operation multiple times for the same billing cycle within the minimum interval (8 hours by default), the system returns the previously generated file and does not export it again.</description></item>
        /// <item><description>If a generated file is matched for a historical billing cycle (3 months by default), the system reuses the file and does not export it again.</description></item>
        /// <item><description>Billing cycle range: Only billing cycles within a specific number of recent months (12 months by default) are supported.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// GetBillDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillDetailFileListResponse
        /// </returns>
        public GetBillDetailFileListResponse GetBillDetailFileListWithOptions(GetBillDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillDetailFileListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the bill export file for a specific billing cycle of a domestic partner and pushes the file to the OSS bucket specified by the partner.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <ol>
        /// <item><description>You must call this operation by using an Alibaba Cloud account (Alibaba Cloud UID).</description></item>
        /// <item><description>The caller must be a valid ecosystem distribution partner.</description></item>
        /// <item><description>If you call this operation multiple times for the same billing cycle within the minimum interval (8 hours by default), the system returns the previously generated file and does not export it again.</description></item>
        /// <item><description>If a generated file is matched for a historical billing cycle (3 months by default), the system reuses the file and does not export it again.</description></item>
        /// <item><description>Billing cycle range: Only billing cycles within a specific number of recent months (12 months by default) are supported.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// GetBillDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetBillDetailFileListResponse
        /// </returns>
        public async Task<GetBillDetailFileListResponse> GetBillDetailFileListWithOptionsAsync(GetBillDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetBillDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetBillDetailFileListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the bill export file for a specific billing cycle of a domestic partner and pushes the file to the OSS bucket specified by the partner.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <ol>
        /// <item><description>You must call this operation by using an Alibaba Cloud account (Alibaba Cloud UID).</description></item>
        /// <item><description>The caller must be a valid ecosystem distribution partner.</description></item>
        /// <item><description>If you call this operation multiple times for the same billing cycle within the minimum interval (8 hours by default), the system returns the previously generated file and does not export it again.</description></item>
        /// <item><description>If a generated file is matched for a historical billing cycle (3 months by default), the system reuses the file and does not export it again.</description></item>
        /// <item><description>Billing cycle range: Only billing cycles within a specific number of recent months (12 months by default) are supported.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// GetBillDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillDetailFileListResponse
        /// </returns>
        public GetBillDetailFileListResponse GetBillDetailFileList(GetBillDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetBillDetailFileListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the bill export file for a specific billing cycle of a domestic partner and pushes the file to the OSS bucket specified by the partner.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <ol>
        /// <item><description>You must call this operation by using an Alibaba Cloud account (Alibaba Cloud UID).</description></item>
        /// <item><description>The caller must be a valid ecosystem distribution partner.</description></item>
        /// <item><description>If you call this operation multiple times for the same billing cycle within the minimum interval (8 hours by default), the system returns the previously generated file and does not export it again.</description></item>
        /// <item><description>If a generated file is matched for a historical billing cycle (3 months by default), the system reuses the file and does not export it again.</description></item>
        /// <item><description>Billing cycle range: Only billing cycles within a specific number of recent months (12 months by default) are supported.</description></item>
        /// </ol>
        /// </description>
        /// 
        /// <param name="request">
        /// GetBillDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetBillDetailFileListResponse
        /// </returns>
        public async Task<GetBillDetailFileListResponse> GetBillDetailFileListAsync(GetBillDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetBillDetailFileListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the commission details of a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCommissionDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCommissionDetailFileListResponse
        /// </returns>
        public GetCommissionDetailFileListResponse GetCommissionDetailFileListWithOptions(GetCommissionDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCommissionDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCommissionDetailFileListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the commission details of a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCommissionDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCommissionDetailFileListResponse
        /// </returns>
        public async Task<GetCommissionDetailFileListResponse> GetCommissionDetailFileListWithOptionsAsync(GetCommissionDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCommissionDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCommissionDetailFileListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the commission details of a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCommissionDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCommissionDetailFileListResponse
        /// </returns>
        public GetCommissionDetailFileListResponse GetCommissionDetailFileList(GetCommissionDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCommissionDetailFileListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the commission details of a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCommissionDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCommissionDetailFileListResponse
        /// </returns>
        public async Task<GetCommissionDetailFileListResponse> GetCommissionDetailFileListAsync(GetCommissionDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCommissionDetailFileListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic details of a customer (basic information block).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerBasicDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerBasicDetailResponse
        /// </returns>
        public GetCustomerBasicDetailResponse GetCustomerBasicDetailWithOptions(GetCustomerBasicDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerBasicDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerBasicDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic details of a customer (basic information block).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerBasicDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerBasicDetailResponse
        /// </returns>
        public async Task<GetCustomerBasicDetailResponse> GetCustomerBasicDetailWithOptionsAsync(GetCustomerBasicDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerBasicDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerBasicDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic details of a customer (basic information block).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerBasicDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerBasicDetailResponse
        /// </returns>
        public GetCustomerBasicDetailResponse GetCustomerBasicDetail(GetCustomerBasicDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCustomerBasicDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic details of a customer (basic information block).</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerBasicDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerBasicDetailResponse
        /// </returns>
        public async Task<GetCustomerBasicDetailResponse> GetCustomerBasicDetailAsync(GetCustomerBasicDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCustomerBasicDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the customer invitations for a registration record.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerInvitationListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerInvitationListResponse
        /// </returns>
        public GetCustomerInvitationListResponse GetCustomerInvitationListWithOptions(GetCustomerInvitationListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordId))
            {
                query["RecordId"] = request.RecordId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerInvitationList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerInvitationListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the customer invitations for a registration record.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerInvitationListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerInvitationListResponse
        /// </returns>
        public async Task<GetCustomerInvitationListResponse> GetCustomerInvitationListWithOptionsAsync(GetCustomerInvitationListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecordId))
            {
                query["RecordId"] = request.RecordId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerInvitationList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerInvitationListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the customer invitations for a registration record.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerInvitationListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerInvitationListResponse
        /// </returns>
        public GetCustomerInvitationListResponse GetCustomerInvitationList(GetCustomerInvitationListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCustomerInvitationListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the customer invitations for a registration record.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerInvitationListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerInvitationListResponse
        /// </returns>
        public async Task<GetCustomerInvitationListResponse> GetCustomerInvitationListAsync(GetCustomerInvitationListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCustomerInvitationListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the customers associated with a partner.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetCustomerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerListResponse
        /// </returns>
        public GetCustomerListResponse GetCustomerListWithOptions(GetCustomerListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetCustomerListShrinkRequest request = new GetCustomerListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GlobalConsumptionTag))
            {
                request.GlobalConsumptionTagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GlobalConsumptionTag, "GlobalConsumptionTag", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MaasConsumptionTag))
            {
                request.MaasConsumptionTagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MaasConsumptionTag, "MaasConsumptionTag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMax))
            {
                query["CashBalanceMax"] = request.CashBalanceMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMin))
            {
                query["CashBalanceMin"] = request.CashBalanceMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerClassification))
            {
                query["CustomerClassification"] = request.CustomerClassification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerRebateType))
            {
                query["CustomerRebateType"] = request.CustomerRebateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GlobalConsumptionTagShrink))
            {
                query["GlobalConsumptionTag"] = request.GlobalConsumptionTagShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsNewCustomer))
            {
                query["IsNewCustomer"] = request.IsNewCustomer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaasConsumptionTagShrink))
            {
                query["MaasConsumptionTag"] = request.MaasConsumptionTagShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaasLibraryType))
            {
                query["MaasLibraryType"] = request.MaasLibraryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentNotificationStatus))
            {
                query["PaymentNotificationStatus"] = request.PaymentNotificationStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMax))
            {
                query["PendingInvoiceAmountMax"] = request.PendingInvoiceAmountMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMin))
            {
                query["PendingInvoiceAmountMin"] = request.PendingInvoiceAmountMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseDateEnd))
            {
                query["PlanReleaseDateEnd"] = request.PlanReleaseDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseDateStart))
            {
                query["PlanReleaseDateStart"] = request.PlanReleaseDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseReason))
            {
                query["PlanReleaseReason"] = request.PlanReleaseReason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RealName))
            {
                query["RealName"] = request.RealName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the customers associated with a partner.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetCustomerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerListResponse
        /// </returns>
        public async Task<GetCustomerListResponse> GetCustomerListWithOptionsAsync(GetCustomerListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetCustomerListShrinkRequest request = new GetCustomerListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.GlobalConsumptionTag))
            {
                request.GlobalConsumptionTagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.GlobalConsumptionTag, "GlobalConsumptionTag", "json");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.MaasConsumptionTag))
            {
                request.MaasConsumptionTagShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.MaasConsumptionTag, "MaasConsumptionTag", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMax))
            {
                query["CashBalanceMax"] = request.CashBalanceMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMin))
            {
                query["CashBalanceMin"] = request.CashBalanceMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerClassification))
            {
                query["CustomerClassification"] = request.CustomerClassification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerRebateType))
            {
                query["CustomerRebateType"] = request.CustomerRebateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GlobalConsumptionTagShrink))
            {
                query["GlobalConsumptionTag"] = request.GlobalConsumptionTagShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsNewCustomer))
            {
                query["IsNewCustomer"] = request.IsNewCustomer;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaasConsumptionTagShrink))
            {
                query["MaasConsumptionTag"] = request.MaasConsumptionTagShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaasLibraryType))
            {
                query["MaasLibraryType"] = request.MaasLibraryType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentNotificationStatus))
            {
                query["PaymentNotificationStatus"] = request.PaymentNotificationStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMax))
            {
                query["PendingInvoiceAmountMax"] = request.PendingInvoiceAmountMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMin))
            {
                query["PendingInvoiceAmountMin"] = request.PendingInvoiceAmountMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseDateEnd))
            {
                query["PlanReleaseDateEnd"] = request.PlanReleaseDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseDateStart))
            {
                query["PlanReleaseDateStart"] = request.PlanReleaseDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlanReleaseReason))
            {
                query["PlanReleaseReason"] = request.PlanReleaseReason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RealName))
            {
                query["RealName"] = request.RealName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the customers associated with a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerListResponse
        /// </returns>
        public GetCustomerListResponse GetCustomerList(GetCustomerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCustomerListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the customers associated with a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerListResponse
        /// </returns>
        public async Task<GetCustomerListResponse> GetCustomerListAsync(GetCustomerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCustomerListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries partner customer acquisition orders.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetCustomerOrderListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerOrderListResponse
        /// </returns>
        public GetCustomerOrderListResponse GetCustomerOrderListWithOptions(GetCustomerOrderListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetCustomerOrderListShrinkRequest request = new GetCustomerOrderListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderTypeList))
            {
                request.OrderTypeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderTypeList, "OrderTypeList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                query["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateAfter))
            {
                query["OrderCreateAfter"] = request.OrderCreateAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateBefore))
            {
                query["OrderCreateBefore"] = request.OrderCreateBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayAfter))
            {
                query["OrderPayAfter"] = request.OrderPayAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayBefore))
            {
                query["OrderPayBefore"] = request.OrderPayBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderStatus))
            {
                query["OrderStatus"] = request.OrderStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderTypeListShrink))
            {
                query["OrderTypeList"] = request.OrderTypeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountAfter))
            {
                query["PayAmountAfter"] = request.PayAmountAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountBefore))
            {
                query["PayAmountBefore"] = request.PayAmountBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayType))
            {
                query["PayType"] = request.PayType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductCode))
            {
                query["ProductCode"] = request.ProductCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductName))
            {
                query["ProductName"] = request.ProductName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RamAccountForCustomerManager))
            {
                query["RamAccountForCustomerManager"] = request.RamAccountForCustomerManager;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RebateType))
            {
                query["RebateType"] = request.RebateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerOrderList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerOrderListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries partner customer acquisition orders.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetCustomerOrderListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerOrderListResponse
        /// </returns>
        public async Task<GetCustomerOrderListResponse> GetCustomerOrderListWithOptionsAsync(GetCustomerOrderListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetCustomerOrderListShrinkRequest request = new GetCustomerOrderListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderTypeList))
            {
                request.OrderTypeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderTypeList, "OrderTypeList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                query["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateAfter))
            {
                query["OrderCreateAfter"] = request.OrderCreateAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateBefore))
            {
                query["OrderCreateBefore"] = request.OrderCreateBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayAfter))
            {
                query["OrderPayAfter"] = request.OrderPayAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayBefore))
            {
                query["OrderPayBefore"] = request.OrderPayBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderStatus))
            {
                query["OrderStatus"] = request.OrderStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderTypeListShrink))
            {
                query["OrderTypeList"] = request.OrderTypeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountAfter))
            {
                query["PayAmountAfter"] = request.PayAmountAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountBefore))
            {
                query["PayAmountBefore"] = request.PayAmountBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayType))
            {
                query["PayType"] = request.PayType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductCode))
            {
                query["ProductCode"] = request.ProductCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductName))
            {
                query["ProductName"] = request.ProductName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RamAccountForCustomerManager))
            {
                query["RamAccountForCustomerManager"] = request.RamAccountForCustomerManager;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RebateType))
            {
                query["RebateType"] = request.RebateType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerOrderList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerOrderListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries partner customer acquisition orders.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerOrderListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerOrderListResponse
        /// </returns>
        public GetCustomerOrderListResponse GetCustomerOrderList(GetCustomerOrderListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCustomerOrderListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries partner customer acquisition orders.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerOrderListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerOrderListResponse
        /// </returns>
        public async Task<GetCustomerOrderListResponse> GetCustomerOrderListAsync(GetCustomerOrderListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCustomerOrderListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of customer registration records by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerReportListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerReportListResponse
        /// </returns>
        public GetCustomerReportListResponse GetCustomerReportListWithOptions(GetCustomerReportListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplyType))
            {
                query["ApplyType"] = request.ApplyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportInvalidTimeEnd))
            {
                query["ReportInvalidTimeEnd"] = request.ReportInvalidTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportInvalidTimeStart))
            {
                query["ReportInvalidTimeStart"] = request.ReportInvalidTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportName))
            {
                query["ReportName"] = request.ReportName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportStatus))
            {
                query["ReportStatus"] = request.ReportStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTimeEnd))
            {
                query["ReportTimeEnd"] = request.ReportTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTimeStart))
            {
                query["ReportTimeStart"] = request.ReportTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneType))
            {
                query["SceneType"] = request.SceneType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubmittedByAccount))
            {
                query["SubmittedByAccount"] = request.SubmittedByAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubmittedByName))
            {
                query["SubmittedByName"] = request.SubmittedByName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerReportList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerReportListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of customer registration records by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerReportListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerReportListResponse
        /// </returns>
        public async Task<GetCustomerReportListResponse> GetCustomerReportListWithOptionsAsync(GetCustomerReportListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ApplyType))
            {
                query["ApplyType"] = request.ApplyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportInvalidTimeEnd))
            {
                query["ReportInvalidTimeEnd"] = request.ReportInvalidTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportInvalidTimeStart))
            {
                query["ReportInvalidTimeStart"] = request.ReportInvalidTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportName))
            {
                query["ReportName"] = request.ReportName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportStatus))
            {
                query["ReportStatus"] = request.ReportStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTimeEnd))
            {
                query["ReportTimeEnd"] = request.ReportTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportTimeStart))
            {
                query["ReportTimeStart"] = request.ReportTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneType))
            {
                query["SceneType"] = request.SceneType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubmittedByAccount))
            {
                query["SubmittedByAccount"] = request.SubmittedByAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubmittedByName))
            {
                query["SubmittedByName"] = request.SubmittedByName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCustomerReportList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCustomerReportListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of customer registration records by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerReportListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerReportListResponse
        /// </returns>
        public GetCustomerReportListResponse GetCustomerReportList(GetCustomerReportListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetCustomerReportListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of customer registration records by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetCustomerReportListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCustomerReportListResponse
        /// </returns>
        public async Task<GetCustomerReportListResponse> GetCustomerReportListAsync(GetCustomerReportListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetCustomerReportListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Downloads the commission details of international partners.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Ensure that the current caller account is a T1 distribution partner. 
        /// <notice>Available only on the international site.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetIntlCommissionDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetIntlCommissionDetailFileListResponse
        /// </returns>
        public GetIntlCommissionDetailFileListResponse GetIntlCommissionDetailFileListWithOptions(GetIntlCommissionDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetIntlCommissionDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetIntlCommissionDetailFileListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Downloads the commission details of international partners.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Ensure that the current caller account is a T1 distribution partner. 
        /// <notice>Available only on the international site.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetIntlCommissionDetailFileListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetIntlCommissionDetailFileListResponse
        /// </returns>
        public async Task<GetIntlCommissionDetailFileListResponse> GetIntlCommissionDetailFileListWithOptionsAsync(GetIntlCommissionDetailFileListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillMonth))
            {
                query["BillMonth"] = request.BillMonth;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeyId))
            {
                query["OssAccessKeyId"] = request.OssAccessKeyId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssAccessKeySecret))
            {
                query["OssAccessKeySecret"] = request.OssAccessKeySecret;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssBucketName))
            {
                query["OssBucketName"] = request.OssBucketName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssEndpoint))
            {
                query["OssEndpoint"] = request.OssEndpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssRegion))
            {
                query["OssRegion"] = request.OssRegion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OssSecurityToken))
            {
                query["OssSecurityToken"] = request.OssSecurityToken;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetIntlCommissionDetailFileList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetIntlCommissionDetailFileListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Downloads the commission details of international partners.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Ensure that the current caller account is a T1 distribution partner. 
        /// <notice>Available only on the international site.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetIntlCommissionDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetIntlCommissionDetailFileListResponse
        /// </returns>
        public GetIntlCommissionDetailFileListResponse GetIntlCommissionDetailFileList(GetIntlCommissionDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetIntlCommissionDetailFileListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Downloads the commission details of international partners.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Ensure that the current caller account is a T1 distribution partner. 
        /// <notice>Available only on the international site.</notice></para>
        /// </description>
        /// 
        /// <param name="request">
        /// GetIntlCommissionDetailFileListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetIntlCommissionDetailFileListResponse
        /// </returns>
        public async Task<GetIntlCommissionDetailFileListResponse> GetIntlCommissionDetailFileListAsync(GetIntlCommissionDetailFileListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetIntlCommissionDetailFileListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the list of released customers for a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReleasedCustomerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReleasedCustomerListResponse
        /// </returns>
        public GetReleasedCustomerListResponse GetReleasedCustomerListWithOptions(GetReleasedCustomerListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseDateEnd))
            {
                query["ActualReleaseDateEnd"] = request.ActualReleaseDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseDateStart))
            {
                query["ActualReleaseDateStart"] = request.ActualReleaseDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseReason))
            {
                query["ActualReleaseReason"] = request.ActualReleaseReason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMax))
            {
                query["CashBalanceMax"] = request.CashBalanceMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMin))
            {
                query["CashBalanceMin"] = request.CashBalanceMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerClassification))
            {
                query["CustomerClassification"] = request.CustomerClassification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerRebateType))
            {
                query["CustomerRebateType"] = request.CustomerRebateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentNotificationStatus))
            {
                query["PaymentNotificationStatus"] = request.PaymentNotificationStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMax))
            {
                query["PendingInvoiceAmountMax"] = request.PendingInvoiceAmountMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMin))
            {
                query["PendingInvoiceAmountMin"] = request.PendingInvoiceAmountMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RealName))
            {
                query["RealName"] = request.RealName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReleasedCustomerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReleasedCustomerListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the list of released customers for a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReleasedCustomerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetReleasedCustomerListResponse
        /// </returns>
        public async Task<GetReleasedCustomerListResponse> GetReleasedCustomerListWithOptionsAsync(GetReleasedCustomerListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseDateEnd))
            {
                query["ActualReleaseDateEnd"] = request.ActualReleaseDateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseDateStart))
            {
                query["ActualReleaseDateStart"] = request.ActualReleaseDateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActualReleaseReason))
            {
                query["ActualReleaseReason"] = request.ActualReleaseReason;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                query["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMax))
            {
                query["CashBalanceMax"] = request.CashBalanceMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CashBalanceMin))
            {
                query["CashBalanceMin"] = request.CashBalanceMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerAccount))
            {
                query["CustomerAccount"] = request.CustomerAccount;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerClassification))
            {
                query["CustomerClassification"] = request.CustomerClassification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerPk))
            {
                query["CustomerPk"] = request.CustomerPk;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerRebateType))
            {
                query["CustomerRebateType"] = request.CustomerRebateType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PaymentNotificationStatus))
            {
                query["PaymentNotificationStatus"] = request.PaymentNotificationStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMax))
            {
                query["PendingInvoiceAmountMax"] = request.PendingInvoiceAmountMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PendingInvoiceAmountMin))
            {
                query["PendingInvoiceAmountMin"] = request.PendingInvoiceAmountMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RealName))
            {
                query["RealName"] = request.RealName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportType))
            {
                query["ReportType"] = request.ReportType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetReleasedCustomerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetReleasedCustomerListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the list of released customers for a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReleasedCustomerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReleasedCustomerListResponse
        /// </returns>
        public GetReleasedCustomerListResponse GetReleasedCustomerList(GetReleasedCustomerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetReleasedCustomerListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the list of released customers for a partner.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetReleasedCustomerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetReleasedCustomerListResponse
        /// </returns>
        public async Task<GetReleasedCustomerListResponse> GetReleasedCustomerListAsync(GetReleasedCustomerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetReleasedCustomerListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the partner renewal rate.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRenewalRateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRenewalRateListResponse
        /// </returns>
        public GetRenewalRateListResponse GetRenewalRateListWithOptions(GetRenewalRateListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FiscalYearAndQuarter))
            {
                query["FiscalYearAndQuarter"] = request.FiscalYearAndQuarter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRenewalRateList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRenewalRateListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the partner renewal rate.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRenewalRateListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRenewalRateListResponse
        /// </returns>
        public async Task<GetRenewalRateListResponse> GetRenewalRateListWithOptionsAsync(GetRenewalRateListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FiscalYearAndQuarter))
            {
                query["FiscalYearAndQuarter"] = request.FiscalYearAndQuarter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRenewalRateList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRenewalRateListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the partner renewal rate.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRenewalRateListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRenewalRateListResponse
        /// </returns>
        public GetRenewalRateListResponse GetRenewalRateList(GetRenewalRateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetRenewalRateListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the partner renewal rate.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRenewalRateListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRenewalRateListResponse
        /// </returns>
        public async Task<GetRenewalRateListResponse> GetRenewalRateListAsync(GetRenewalRateListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetRenewalRateListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of secondary distributors.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerListResponse
        /// </returns>
        public GetSubPartnerListResponse GetSubPartnerListWithOptions(GetSubPartnerListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerCompanyName))
            {
                query["SubPartnerCompanyName"] = request.SubPartnerCompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerPid))
            {
                query["SubPartnerPid"] = request.SubPartnerPid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubPartnerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubPartnerListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of secondary distributors.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerListResponse
        /// </returns>
        public async Task<GetSubPartnerListResponse> GetSubPartnerListWithOptionsAsync(GetSubPartnerListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerCompanyName))
            {
                query["SubPartnerCompanyName"] = request.SubPartnerCompanyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerPid))
            {
                query["SubPartnerPid"] = request.SubPartnerPid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubPartnerList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubPartnerListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of secondary distributors.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerListResponse
        /// </returns>
        public GetSubPartnerListResponse GetSubPartnerList(GetSubPartnerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSubPartnerListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of secondary distributors.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerListResponse
        /// </returns>
        public async Task<GetSubPartnerListResponse> GetSubPartnerListAsync(GetSubPartnerListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSubPartnerListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries channel expansion orders.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetSubPartnerOrderListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerOrderListResponse
        /// </returns>
        public GetSubPartnerOrderListResponse GetSubPartnerOrderListWithOptions(GetSubPartnerOrderListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetSubPartnerOrderListShrinkRequest request = new GetSubPartnerOrderListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderTypeList))
            {
                request.OrderTypeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderTypeList, "OrderTypeList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateAfter))
            {
                query["OrderCreateAfter"] = request.OrderCreateAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateBefore))
            {
                query["OrderCreateBefore"] = request.OrderCreateBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayAfter))
            {
                query["OrderPayAfter"] = request.OrderPayAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayBefore))
            {
                query["OrderPayBefore"] = request.OrderPayBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderStatus))
            {
                query["OrderStatus"] = request.OrderStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderTypeListShrink))
            {
                query["OrderTypeList"] = request.OrderTypeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountAfter))
            {
                query["PayAmountAfter"] = request.PayAmountAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountBefore))
            {
                query["PayAmountBefore"] = request.PayAmountBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayType))
            {
                query["PayType"] = request.PayType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductCode))
            {
                query["ProductCode"] = request.ProductCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductName))
            {
                query["ProductName"] = request.ProductName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerName))
            {
                query["SubPartnerName"] = request.SubPartnerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerUid))
            {
                query["SubPartnerUid"] = request.SubPartnerUid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubPartnerOrderList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubPartnerOrderListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries channel expansion orders.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetSubPartnerOrderListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerOrderListResponse
        /// </returns>
        public async Task<GetSubPartnerOrderListResponse> GetSubPartnerOrderListWithOptionsAsync(GetSubPartnerOrderListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetSubPartnerOrderListShrinkRequest request = new GetSubPartnerOrderListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.OrderTypeList))
            {
                request.OrderTypeListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.OrderTypeList, "OrderTypeList", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateAfter))
            {
                query["OrderCreateAfter"] = request.OrderCreateAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderCreateBefore))
            {
                query["OrderCreateBefore"] = request.OrderCreateBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderId))
            {
                query["OrderId"] = request.OrderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayAfter))
            {
                query["OrderPayAfter"] = request.OrderPayAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderPayBefore))
            {
                query["OrderPayBefore"] = request.OrderPayBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderStatus))
            {
                query["OrderStatus"] = request.OrderStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderTypeListShrink))
            {
                query["OrderTypeList"] = request.OrderTypeListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                query["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountAfter))
            {
                query["PayAmountAfter"] = request.PayAmountAfter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayAmountBefore))
            {
                query["PayAmountBefore"] = request.PayAmountBefore;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PayType))
            {
                query["PayType"] = request.PayType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductCode))
            {
                query["ProductCode"] = request.ProductCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductName))
            {
                query["ProductName"] = request.ProductName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectId))
            {
                query["ProjectId"] = request.ProjectId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerName))
            {
                query["SubPartnerName"] = request.SubPartnerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubPartnerUid))
            {
                query["SubPartnerUid"] = request.SubPartnerUid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSubPartnerOrderList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSubPartnerOrderListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries channel expansion orders.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerOrderListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerOrderListResponse
        /// </returns>
        public GetSubPartnerOrderListResponse GetSubPartnerOrderList(GetSubPartnerOrderListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return GetSubPartnerOrderListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries channel expansion orders.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSubPartnerOrderListRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSubPartnerOrderListResponse
        /// </returns>
        public async Task<GetSubPartnerOrderListResponse> GetSubPartnerOrderListAsync(GetSubPartnerOrderListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await GetSubPartnerOrderListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an intelligence group by group ID. The group ID is grouped by customer UID and can be queried from the intelligence list API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceDetailResponse
        /// </returns>
        public IntelligenceDetailResponse IntelligenceDetailWithOptions(IntelligenceDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "IntelligenceDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an intelligence group by group ID. The group ID is grouped by customer UID and can be queried from the intelligence list API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceDetailResponse
        /// </returns>
        public async Task<IntelligenceDetailResponse> IntelligenceDetailWithOptionsAsync(IntelligenceDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "IntelligenceDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an intelligence group by group ID. The group ID is grouped by customer UID and can be queried from the intelligence list API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceDetailResponse
        /// </returns>
        public IntelligenceDetailResponse IntelligenceDetail(IntelligenceDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return IntelligenceDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of an intelligence group by group ID. The group ID is grouped by customer UID and can be queried from the intelligence list API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceDetailResponse
        /// </returns>
        public async Task<IntelligenceDetailResponse> IntelligenceDetailAsync(IntelligenceDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await IntelligenceDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch feedback for intelligence groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceFeedbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceFeedbackResponse
        /// </returns>
        public IntelligenceFeedbackResponse IntelligenceFeedbackWithOptions(IntelligenceFeedbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackInfo))
            {
                body["FeedbackInfo"] = request.FeedbackInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackJson))
            {
                body["FeedbackJson"] = request.FeedbackJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpportunityId))
            {
                body["OpportunityId"] = request.OpportunityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpportunityName))
            {
                body["OpportunityName"] = request.OpportunityName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetStatus))
            {
                body["TargetStatus"] = request.TargetStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "IntelligenceFeedback",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceFeedbackResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch feedback for intelligence groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceFeedbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceFeedbackResponse
        /// </returns>
        public async Task<IntelligenceFeedbackResponse> IntelligenceFeedbackWithOptionsAsync(IntelligenceFeedbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackInfo))
            {
                body["FeedbackInfo"] = request.FeedbackInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackJson))
            {
                body["FeedbackJson"] = request.FeedbackJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupId))
            {
                body["GroupId"] = request.GroupId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpportunityId))
            {
                body["OpportunityId"] = request.OpportunityId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpportunityName))
            {
                body["OpportunityName"] = request.OpportunityName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetStatus))
            {
                body["TargetStatus"] = request.TargetStatus;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "IntelligenceFeedback",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceFeedbackResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch feedback for intelligence groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceFeedbackRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceFeedbackResponse
        /// </returns>
        public IntelligenceFeedbackResponse IntelligenceFeedback(IntelligenceFeedbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return IntelligenceFeedbackWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits batch feedback for intelligence groups.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceFeedbackRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceFeedbackResponse
        /// </returns>
        public async Task<IntelligenceFeedbackResponse> IntelligenceFeedbackAsync(IntelligenceFeedbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await IntelligenceFeedbackWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the intelligence records grouped by customer.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// IntelligenceListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceListResponse
        /// </returns>
        public IntelligenceListResponse IntelligenceListWithOptions(IntelligenceListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            IntelligenceListShrinkRequest request = new IntelligenceListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.IntelligenceStatusList))
            {
                request.IntelligenceStatusListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.IntelligenceStatusList, "IntelligenceStatusList", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountName))
            {
                body["AccountName"] = request.AccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                body["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmployeeAccountName))
            {
                body["EmployeeAccountName"] = request.EmployeeAccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FollowDaysMax))
            {
                body["FollowDaysMax"] = request.FollowDaysMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FollowDaysMin))
            {
                body["FollowDaysMin"] = request.FollowDaysMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateEnd))
            {
                body["GmtCreateEnd"] = request.GmtCreateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateStart))
            {
                body["GmtCreateStart"] = request.GmtCreateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntelligenceName))
            {
                body["IntelligenceName"] = request.IntelligenceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntelligenceStatusListShrink))
            {
                body["IntelligenceStatusList"] = request.IntelligenceStatusListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderDirection))
            {
                body["OrderDirection"] = request.OrderDirection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderField))
            {
                body["OrderField"] = request.OrderField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "IntelligenceList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the intelligence records grouped by customer.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// IntelligenceListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceListResponse
        /// </returns>
        public async Task<IntelligenceListResponse> IntelligenceListWithOptionsAsync(IntelligenceListRequest tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            IntelligenceListShrinkRequest request = new IntelligenceListShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.IntelligenceStatusList))
            {
                request.IntelligenceStatusListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.IntelligenceStatusList, "IntelligenceStatusList", "json");
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AccountName))
            {
                body["AccountName"] = request.AccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                body["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EmployeeAccountName))
            {
                body["EmployeeAccountName"] = request.EmployeeAccountName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FollowDaysMax))
            {
                body["FollowDaysMax"] = request.FollowDaysMax;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FollowDaysMin))
            {
                body["FollowDaysMin"] = request.FollowDaysMin;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateEnd))
            {
                body["GmtCreateEnd"] = request.GmtCreateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateStart))
            {
                body["GmtCreateStart"] = request.GmtCreateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntelligenceName))
            {
                body["IntelligenceName"] = request.IntelligenceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IntelligenceStatusListShrink))
            {
                body["IntelligenceStatusList"] = request.IntelligenceStatusListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderDirection))
            {
                body["OrderDirection"] = request.OrderDirection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderField))
            {
                body["OrderField"] = request.OrderField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "IntelligenceList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the intelligence records grouped by customer.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceListRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceListResponse
        /// </returns>
        public IntelligenceListResponse IntelligenceList(IntelligenceListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return IntelligenceListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the intelligence records grouped by customer.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceListRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceListResponse
        /// </returns>
        public async Task<IntelligenceListResponse> IntelligenceListAsync(IntelligenceListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await IntelligenceListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the processing records of a lead group by group ID. The records are sorted in descending order of feedback time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceProcessRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceProcessRecordsResponse
        /// </returns>
        public IntelligenceProcessRecordsResponse IntelligenceProcessRecordsWithOptions(IntelligenceProcessRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "IntelligenceProcessRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceProcessRecordsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the processing records of a lead group by group ID. The records are sorted in descending order of feedback time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceProcessRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceProcessRecordsResponse
        /// </returns>
        public async Task<IntelligenceProcessRecordsResponse> IntelligenceProcessRecordsWithOptionsAsync(IntelligenceProcessRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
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
                Action = "IntelligenceProcessRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<IntelligenceProcessRecordsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the processing records of a lead group by group ID. The records are sorted in descending order of feedback time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceProcessRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceProcessRecordsResponse
        /// </returns>
        public IntelligenceProcessRecordsResponse IntelligenceProcessRecords(IntelligenceProcessRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return IntelligenceProcessRecordsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the processing records of a lead group by group ID. The records are sorted in descending order of feedback time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// IntelligenceProcessRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// IntelligenceProcessRecordsResponse
        /// </returns>
        public async Task<IntelligenceProcessRecordsResponse> IntelligenceProcessRecordsAsync(IntelligenceProcessRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await IntelligenceProcessRecordsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a lead based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsDetailResponse
        /// </returns>
        public LeadsDetailResponse LeadsDetailWithOptions(LeadsDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a lead based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsDetailResponse
        /// </returns>
        public async Task<LeadsDetailResponse> LeadsDetailWithOptionsAsync(LeadsDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a lead based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsDetailResponse
        /// </returns>
        public LeadsDetailResponse LeadsDetail(LeadsDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LeadsDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a lead based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsDetailResponse
        /// </returns>
        public async Task<LeadsDetailResponse> LeadsDetailAsync(LeadsDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LeadsDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the leads list with pagination. A master account can query all leads under the partner, while an employee account can only query leads assigned to that employee.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsListResponse
        /// </returns>
        public LeadsListResponse LeadsListWithOptions(LeadsListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssignedEmpId))
            {
                body["AssignedEmpId"] = request.AssignedEmpId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                body["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateEnd))
            {
                body["GmtCreateEnd"] = request.GmtCreateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateStart))
            {
                body["GmtCreateStart"] = request.GmtCreateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtProtectionEndEnd))
            {
                body["GmtProtectionEndEnd"] = request.GmtProtectionEndEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtProtectionEndStart))
            {
                body["GmtProtectionEndStart"] = request.GmtProtectionEndStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsName))
            {
                body["LeadsName"] = request.LeadsName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsStatus))
            {
                body["LeadsStatus"] = request.LeadsStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsTag))
            {
                body["LeadsTag"] = request.LeadsTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderDirection))
            {
                body["OrderDirection"] = request.OrderDirection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderField))
            {
                body["OrderField"] = request.OrderField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the leads list with pagination. A master account can query all leads under the partner, while an employee account can only query leads assigned to that employee.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsListResponse
        /// </returns>
        public async Task<LeadsListResponse> LeadsListWithOptionsAsync(LeadsListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AssignedEmpId))
            {
                body["AssignedEmpId"] = request.AssignedEmpId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BusinessRelationType))
            {
                body["BusinessRelationType"] = request.BusinessRelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateEnd))
            {
                body["GmtCreateEnd"] = request.GmtCreateEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtCreateStart))
            {
                body["GmtCreateStart"] = request.GmtCreateStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtProtectionEndEnd))
            {
                body["GmtProtectionEndEnd"] = request.GmtProtectionEndEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GmtProtectionEndStart))
            {
                body["GmtProtectionEndStart"] = request.GmtProtectionEndStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsName))
            {
                body["LeadsName"] = request.LeadsName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsStatus))
            {
                body["LeadsStatus"] = request.LeadsStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsTag))
            {
                body["LeadsTag"] = request.LeadsTag;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderDirection))
            {
                body["OrderDirection"] = request.OrderDirection;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderField))
            {
                body["OrderField"] = request.OrderField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the leads list with pagination. A master account can query all leads under the partner, while an employee account can only query leads assigned to that employee.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsListRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsListResponse
        /// </returns>
        public LeadsListResponse LeadsList(LeadsListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LeadsListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the leads list with pagination. A master account can query all leads under the partner, while an employee account can only query leads assigned to that employee.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsListRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsListResponse
        /// </returns>
        public async Task<LeadsListResponse> LeadsListAsync(LeadsListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LeadsListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the feedback records for a lead by lead ID, sorted in descending order by time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsProcessRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsProcessRecordsResponse
        /// </returns>
        public LeadsProcessRecordsResponse LeadsProcessRecordsWithOptions(LeadsProcessRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsProcessRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsProcessRecordsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the feedback records for a lead by lead ID, sorted in descending order by time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsProcessRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsProcessRecordsResponse
        /// </returns>
        public async Task<LeadsProcessRecordsResponse> LeadsProcessRecordsWithOptionsAsync(LeadsProcessRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsProcessRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsProcessRecordsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the feedback records for a lead by lead ID, sorted in descending order by time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsProcessRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsProcessRecordsResponse
        /// </returns>
        public LeadsProcessRecordsResponse LeadsProcessRecords(LeadsProcessRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LeadsProcessRecordsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the feedback records for a lead by lead ID, sorted in descending order by time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsProcessRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsProcessRecordsResponse
        /// </returns>
        public async Task<LeadsProcessRecordsResponse> LeadsProcessRecordsAsync(LeadsProcessRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LeadsProcessRecordsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the registration records of a lead customer based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsReportRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsReportRecordsResponse
        /// </returns>
        public LeadsReportRecordsResponse LeadsReportRecordsWithOptions(LeadsReportRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsReportRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsReportRecordsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the registration records of a lead customer based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsReportRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsReportRecordsResponse
        /// </returns>
        public async Task<LeadsReportRecordsResponse> LeadsReportRecordsWithOptionsAsync(LeadsReportRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNo))
            {
                body["PageNo"] = request.PageNo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsReportRecords",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsReportRecordsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the registration records of a lead customer based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsReportRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsReportRecordsResponse
        /// </returns>
        public LeadsReportRecordsResponse LeadsReportRecords(LeadsReportRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LeadsReportRecordsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the registration records of a lead customer based on the lead ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsReportRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsReportRecordsResponse
        /// </returns>
        public async Task<LeadsReportRecordsResponse> LeadsReportRecordsAsync(LeadsReportRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LeadsReportRecordsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits lead feedback information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsSubmitFeedbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsSubmitFeedbackResponse
        /// </returns>
        public LeadsSubmitFeedbackResponse LeadsSubmitFeedbackWithOptions(LeadsSubmitFeedbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackInfo))
            {
                body["FeedbackInfo"] = request.FeedbackInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackJson))
            {
                body["FeedbackJson"] = request.FeedbackJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsStatus))
            {
                body["LeadsStatus"] = request.LeadsStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoIntentionReason))
            {
                body["NoIntentionReason"] = request.NoIntentionReason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsSubmitFeedback",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsSubmitFeedbackResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits lead feedback information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsSubmitFeedbackRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// LeadsSubmitFeedbackResponse
        /// </returns>
        public async Task<LeadsSubmitFeedbackResponse> LeadsSubmitFeedbackWithOptionsAsync(LeadsSubmitFeedbackRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackInfo))
            {
                body["FeedbackInfo"] = request.FeedbackInfo;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FeedbackJson))
            {
                body["FeedbackJson"] = request.FeedbackJson;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsId))
            {
                body["LeadsId"] = request.LeadsId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadsStatus))
            {
                body["LeadsStatus"] = request.LeadsStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NoIntentionReason))
            {
                body["NoIntentionReason"] = request.NoIntentionReason;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "LeadsSubmitFeedback",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<LeadsSubmitFeedbackResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits lead feedback information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsSubmitFeedbackRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsSubmitFeedbackResponse
        /// </returns>
        public LeadsSubmitFeedbackResponse LeadsSubmitFeedback(LeadsSubmitFeedbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return LeadsSubmitFeedbackWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits lead feedback information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// LeadsSubmitFeedbackRequest
        /// </param>
        /// 
        /// <returns>
        /// LeadsSubmitFeedbackResponse
        /// </returns>
        public async Task<LeadsSubmitFeedbackResponse> LeadsSubmitFeedbackAsync(LeadsSubmitFeedbackRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await LeadsSubmitFeedbackWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on outbound call records and returns information such as call records, call statuses, recording playback URLs, and automatic speech recognition (ASR) transcriptions. Data visibility is controlled based on the caller identity: the primary account can view all partner records, department administrators can view records of their department and sub-departments, and regular employees can view only their own records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OutboundQueryRecordListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OutboundQueryRecordListResponse
        /// </returns>
        public OutboundQueryRecordListResponse OutboundQueryRecordListWithOptions(OutboundQueryRecordListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStatus))
            {
                query["CallStatus"] = request.CallStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallTimeEnd))
            {
                query["CallTimeEnd"] = request.CallTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallTimeStart))
            {
                query["CallTimeStart"] = request.CallTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerName))
            {
                query["CallerName"] = request.CallerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                query["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["Language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadName))
            {
                query["LeadName"] = request.LeadName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneLast4))
            {
                query["PhoneLast4"] = request.PhoneLast4;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortField))
            {
                query["SortField"] = request.SortField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["SortOrder"] = request.SortOrder;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewPartnerUid))
            {
                body["ViewPartnerUid"] = request.ViewPartnerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewRamUid))
            {
                body["ViewRamUid"] = request.ViewRamUid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OutboundQueryRecordList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OutboundQueryRecordListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on outbound call records and returns information such as call records, call statuses, recording playback URLs, and automatic speech recognition (ASR) transcriptions. Data visibility is controlled based on the caller identity: the primary account can view all partner records, department administrators can view records of their department and sub-departments, and regular employees can view only their own records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OutboundQueryRecordListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OutboundQueryRecordListResponse
        /// </returns>
        public async Task<OutboundQueryRecordListResponse> OutboundQueryRecordListWithOptionsAsync(OutboundQueryRecordListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallStatus))
            {
                query["CallStatus"] = request.CallStatus;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallTimeEnd))
            {
                query["CallTimeEnd"] = request.CallTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallTimeStart))
            {
                query["CallTimeStart"] = request.CallTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CallerName))
            {
                query["CallerName"] = request.CallerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                query["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Language))
            {
                query["Language"] = request.Language;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LeadName))
            {
                query["LeadName"] = request.LeadName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PhoneLast4))
            {
                query["PhoneLast4"] = request.PhoneLast4;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortField))
            {
                query["SortField"] = request.SortField;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["SortOrder"] = request.SortOrder;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewPartnerUid))
            {
                body["ViewPartnerUid"] = request.ViewPartnerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ViewRamUid))
            {
                body["ViewRamUid"] = request.ViewRamUid;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OutboundQueryRecordList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<OutboundQueryRecordListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on outbound call records and returns information such as call records, call statuses, recording playback URLs, and automatic speech recognition (ASR) transcriptions. Data visibility is controlled based on the caller identity: the primary account can view all partner records, department administrators can view records of their department and sub-departments, and regular employees can view only their own records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OutboundQueryRecordListRequest
        /// </param>
        /// 
        /// <returns>
        /// OutboundQueryRecordListResponse
        /// </returns>
        public OutboundQueryRecordListResponse OutboundQueryRecordList(OutboundQueryRecordListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return OutboundQueryRecordListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on outbound call records and returns information such as call records, call statuses, recording playback URLs, and automatic speech recognition (ASR) transcriptions. Data visibility is controlled based on the caller identity: the primary account can view all partner records, department administrators can view records of their department and sub-departments, and regular employees can view only their own records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OutboundQueryRecordListRequest
        /// </param>
        /// 
        /// <returns>
        /// OutboundQueryRecordListResponse
        /// </returns>
        public async Task<OutboundQueryRecordListResponse> OutboundQueryRecordListAsync(OutboundQueryRecordListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await OutboundQueryRecordListWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a visit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VisitDetailResponse
        /// </returns>
        public VisitDetailResponse VisitDetailWithOptions(VisitDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitId))
            {
                body["VisitId"] = request.VisitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VisitDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VisitDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a visit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitDetailRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VisitDetailResponse
        /// </returns>
        public async Task<VisitDetailResponse> VisitDetailWithOptionsAsync(VisitDetailRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitId))
            {
                body["VisitId"] = request.VisitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VisitDetail",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VisitDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a visit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// VisitDetailResponse
        /// </returns>
        public VisitDetailResponse VisitDetail(VisitDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return VisitDetailWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a visit.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// VisitDetailResponse
        /// </returns>
        public async Task<VisitDetailResponse> VisitDetailAsync(VisitDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await VisitDetailWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the visit list with paging support.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VisitListResponse
        /// </returns>
        public VisitListResponse VisitListWithOptions(VisitListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorName))
            {
                query["CreatorName"] = request.CreatorName;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                body["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitBeginDate))
            {
                body["VisitBeginDate"] = request.VisitBeginDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitEndDate))
            {
                body["VisitEndDate"] = request.VisitEndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitId))
            {
                body["VisitId"] = request.VisitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VisitList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VisitListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the visit list with paging support.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitListRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// VisitListResponse
        /// </returns>
        public async Task<VisitListResponse> VisitListWithOptionsAsync(VisitListRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CreatorName))
            {
                query["CreatorName"] = request.CreatorName;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerName))
            {
                body["CustomerName"] = request.CustomerName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CustomerUid))
            {
                body["CustomerUid"] = request.CustomerUid;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                body["PageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["Status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitBeginDate))
            {
                body["VisitBeginDate"] = request.VisitBeginDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitEndDate))
            {
                body["VisitEndDate"] = request.VisitEndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.VisitId))
            {
                body["VisitId"] = request.VisitId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "VisitList",
                Version = "2025-02-27",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<VisitListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the visit list with paging support.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitListRequest
        /// </param>
        /// 
        /// <returns>
        /// VisitListResponse
        /// </returns>
        public VisitListResponse VisitList(VisitListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return VisitListWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paged query on the visit list with paging support.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// VisitListRequest
        /// </param>
        /// 
        /// <returns>
        /// VisitListResponse
        /// </returns>
        public async Task<VisitListResponse> VisitListAsync(VisitListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await VisitListWithOptionsAsync(request, runtime);
        }

    }
}
