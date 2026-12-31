// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Push20261118.Models;

namespace AlibabaCloud.SDK.Push20261118
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            string uaInitialEndpoint_ = this._endpoint;
            this._productId = "Push";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-northeast-1", "cloudpush.aliyuncs.com"},
                {"ap-northeast-2-pop", "cloudpush.aliyuncs.com"},
                {"ap-south-1", "cloudpush.aliyuncs.com"},
                {"ap-southeast-1", "cloudpush.aliyuncs.com"},
                {"ap-southeast-2", "cloudpush.aliyuncs.com"},
                {"ap-southeast-3", "cloudpush.aliyuncs.com"},
                {"ap-southeast-5", "cloudpush.aliyuncs.com"},
                {"cn-beijing", "cloudpush.aliyuncs.com"},
                {"cn-beijing-finance-1", "cloudpush.aliyuncs.com"},
                {"cn-beijing-finance-pop", "cloudpush.aliyuncs.com"},
                {"cn-beijing-gov-1", "cloudpush.aliyuncs.com"},
                {"cn-beijing-nu16-b01", "cloudpush.aliyuncs.com"},
                {"cn-chengdu", "cloudpush.aliyuncs.com"},
                {"cn-edge-1", "cloudpush.aliyuncs.com"},
                {"cn-fujian", "cloudpush.aliyuncs.com"},
                {"cn-haidian-cm12-c01", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-bj-b01", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-finance", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-internal-prod-1", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-internal-test-1", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-internal-test-2", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-internal-test-3", "cloudpush.aliyuncs.com"},
                {"cn-hangzhou-test-306", "cloudpush.aliyuncs.com"},
                {"cn-hongkong", "cloudpush.aliyuncs.com"},
                {"cn-hongkong-finance-pop", "cloudpush.aliyuncs.com"},
                {"cn-huhehaote", "cloudpush.aliyuncs.com"},
                {"cn-north-2-gov-1", "cloudpush.aliyuncs.com"},
                {"cn-qingdao", "cloudpush.aliyuncs.com"},
                {"cn-qingdao-nebula", "cloudpush.aliyuncs.com"},
                {"cn-shanghai", "cloudpush.aliyuncs.com"},
                {"cn-shanghai-et15-b01", "cloudpush.aliyuncs.com"},
                {"cn-shanghai-et2-b01", "cloudpush.aliyuncs.com"},
                {"cn-shanghai-finance-1", "cloudpush.aliyuncs.com"},
                {"cn-shanghai-inner", "cloudpush.aliyuncs.com"},
                {"cn-shanghai-internal-test-1", "cloudpush.aliyuncs.com"},
                {"cn-shenzhen", "cloudpush.aliyuncs.com"},
                {"cn-shenzhen-finance-1", "cloudpush.aliyuncs.com"},
                {"cn-shenzhen-inner", "cloudpush.aliyuncs.com"},
                {"cn-shenzhen-st4-d01", "cloudpush.aliyuncs.com"},
                {"cn-shenzhen-su18-b01", "cloudpush.aliyuncs.com"},
                {"cn-wuhan", "cloudpush.aliyuncs.com"},
                {"cn-yushanfang", "cloudpush.aliyuncs.com"},
                {"cn-zhangbei-na61-b01", "cloudpush.aliyuncs.com"},
                {"cn-zhangjiakou", "cloudpush.aliyuncs.com"},
                {"cn-zhangjiakou-na62-a01", "cloudpush.aliyuncs.com"},
                {"cn-zhengzhou-nebula-1", "cloudpush.aliyuncs.com"},
                {"eu-central-1", "cloudpush.aliyuncs.com"},
                {"eu-west-1", "cloudpush.aliyuncs.com"},
                {"eu-west-1-oxs", "cloudpush.aliyuncs.com"},
                {"me-east-1", "cloudpush.aliyuncs.com"},
                {"rus-west-1-pop", "cloudpush.aliyuncs.com"},
                {"us-east-1", "cloudpush.aliyuncs.com"},
                {"us-west-1", "cloudpush.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("push", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>绑定标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>将指定标签（Tag）绑定到目标设备，便于后续在 <c>PushV2</c> 中按标签条件圈选人群发送推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>（按设备维度绑定）；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多传入 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多传入 <b>100</b> 个标签（单个标签长度不超过 128 个字符）。</description></item>
        /// <item><description>单个设备最多绑定 <b>128</b> 个标签，单个应用最多创建 <b>10,000</b> 个活跃标签；重复绑定相同标签时系统自动幂等去重。</description></item>
        /// <item><description>若目标标签刚通过 <c>RemoveTag</c> 发起删除且仍处于异步清理冷却期，重新绑定该同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// BindTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BindTagResponse
        /// </returns>
        public BindTagResponse BindTagWithOptions(BindTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BindTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BindTagResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>绑定标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>将指定标签（Tag）绑定到目标设备，便于后续在 <c>PushV2</c> 中按标签条件圈选人群发送推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>（按设备维度绑定）；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多传入 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多传入 <b>100</b> 个标签（单个标签长度不超过 128 个字符）。</description></item>
        /// <item><description>单个设备最多绑定 <b>128</b> 个标签，单个应用最多创建 <b>10,000</b> 个活跃标签；重复绑定相同标签时系统自动幂等去重。</description></item>
        /// <item><description>若目标标签刚通过 <c>RemoveTag</c> 发起删除且仍处于异步清理冷却期，重新绑定该同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// BindTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// BindTagResponse
        /// </returns>
        public async Task<BindTagResponse> BindTagWithOptionsAsync(BindTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "BindTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<BindTagResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>绑定标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>将指定标签（Tag）绑定到目标设备，便于后续在 <c>PushV2</c> 中按标签条件圈选人群发送推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>（按设备维度绑定）；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多传入 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多传入 <b>100</b> 个标签（单个标签长度不超过 128 个字符）。</description></item>
        /// <item><description>单个设备最多绑定 <b>128</b> 个标签，单个应用最多创建 <b>10,000</b> 个活跃标签；重复绑定相同标签时系统自动幂等去重。</description></item>
        /// <item><description>若目标标签刚通过 <c>RemoveTag</c> 发起删除且仍处于异步清理冷却期，重新绑定该同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// BindTagRequest
        /// </param>
        /// 
        /// <returns>
        /// BindTagResponse
        /// </returns>
        public BindTagResponse BindTag(BindTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return BindTagWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>绑定标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>将指定标签（Tag）绑定到目标设备，便于后续在 <c>PushV2</c> 中按标签条件圈选人群发送推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>（按设备维度绑定）；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多传入 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多传入 <b>100</b> 个标签（单个标签长度不超过 128 个字符）。</description></item>
        /// <item><description>单个设备最多绑定 <b>128</b> 个标签，单个应用最多创建 <b>10,000</b> 个活跃标签；重复绑定相同标签时系统自动幂等去重。</description></item>
        /// <item><description>若目标标签刚通过 <c>RemoveTag</c> 发起删除且仍处于异步清理冷却期，重新绑定该同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// BindTagRequest
        /// </param>
        /// 
        /// <returns>
        /// BindTagResponse
        /// </returns>
        public async Task<BindTagResponse> BindTagAsync(BindTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await BindTagWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消定时推送任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于取消通过 <c>PushV2</c> 或 <c>MassPushV2</c> 创建且尚未开始下发的定时推送任务（<c>SCHEDULED</c>），也可用于终止进行中的持续推送任务（<c>CONTINUOUS_OPEN</c>）。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（<c>Version=2026-11-18</c>，仅支持 HTTPS），需传入与创建任务时一致的 <c>AppKey</c> 与 <c>MessageId</c>。</description></item>
        /// <item><description>仅当任务处于可取消状态时操作生效，并同步释放关联配额预留；若任务已开始下发、已完成或已取消，接口将返回 <c>TaskNotCancellable</c>（HTTP 409）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelPushRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelPushResponse
        /// </returns>
        public CancelPushResponse CancelPushWithOptions(CancelPushRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelPush",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelPushResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消定时推送任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于取消通过 <c>PushV2</c> 或 <c>MassPushV2</c> 创建且尚未开始下发的定时推送任务（<c>SCHEDULED</c>），也可用于终止进行中的持续推送任务（<c>CONTINUOUS_OPEN</c>）。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（<c>Version=2026-11-18</c>，仅支持 HTTPS），需传入与创建任务时一致的 <c>AppKey</c> 与 <c>MessageId</c>。</description></item>
        /// <item><description>仅当任务处于可取消状态时操作生效，并同步释放关联配额预留；若任务已开始下发、已完成或已取消，接口将返回 <c>TaskNotCancellable</c>（HTTP 409）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelPushRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelPushResponse
        /// </returns>
        public async Task<CancelPushResponse> CancelPushWithOptionsAsync(CancelPushRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelPush",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelPushResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消定时推送任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于取消通过 <c>PushV2</c> 或 <c>MassPushV2</c> 创建且尚未开始下发的定时推送任务（<c>SCHEDULED</c>），也可用于终止进行中的持续推送任务（<c>CONTINUOUS_OPEN</c>）。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（<c>Version=2026-11-18</c>，仅支持 HTTPS），需传入与创建任务时一致的 <c>AppKey</c> 与 <c>MessageId</c>。</description></item>
        /// <item><description>仅当任务处于可取消状态时操作生效，并同步释放关联配额预留；若任务已开始下发、已完成或已取消，接口将返回 <c>TaskNotCancellable</c>（HTTP 409）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelPushRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelPushResponse
        /// </returns>
        public CancelPushResponse CancelPush(CancelPushRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CancelPushWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消定时推送任务</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于取消通过 <c>PushV2</c> 或 <c>MassPushV2</c> 创建且尚未开始下发的定时推送任务（<c>SCHEDULED</c>），也可用于终止进行中的持续推送任务（<c>CONTINUOUS_OPEN</c>）。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（<c>Version=2026-11-18</c>，仅支持 HTTPS），需传入与创建任务时一致的 <c>AppKey</c> 与 <c>MessageId</c>。</description></item>
        /// <item><description>仅当任务处于可取消状态时操作生效，并同步释放关联配额预留；若任务已开始下发、已完成或已取消，接口将返回 <c>TaskNotCancellable</c>（HTTP 409）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CancelPushRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelPushResponse
        /// </returns>
        public async Task<CancelPushResponse> CancelPushAsync(CancelPushRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CancelPushWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>检查应用推送证书配置状态</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）在国际地域的 Android 厂商通道与 iOS APNs 凭据配置及有效期状态。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域 <c>Status</c> 枚举说明</b>：<c>ProductionCertInfo.Status</c> 与 <c>DevelopmentCertInfo.Status</c> 返回 <c>ACTIVE</c>（生效中）、<c>EXPIRED</c>（已过期）、<c>INACTIVE</c>（未启用）或 <c>UNCONFIGURED</c>（未配置），请勿仅按 <c>ExipreTime</c> 大小判断证书是否可用。</description></item>
        /// <item><description>当使用 APNs P8 鉴权密钥或未配置证书时，<c>ExipreTime</c> 返回 <c>0</c>；使用 P12 证书时返回 Unix 毫秒级时间戳（单位：ms）。</description></item>
        /// <item><description><c>Android</c> 字段仅反映国际地域支持的厂商通道（FCM、华为、荣耀、OPPO）是否已配置可用凭据。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckCertificateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckCertificateResponse
        /// </returns>
        public CheckCertificateResponse CheckCertificateWithOptions(CheckCertificateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckCertificate",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckCertificateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>检查应用推送证书配置状态</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）在国际地域的 Android 厂商通道与 iOS APNs 凭据配置及有效期状态。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域 <c>Status</c> 枚举说明</b>：<c>ProductionCertInfo.Status</c> 与 <c>DevelopmentCertInfo.Status</c> 返回 <c>ACTIVE</c>（生效中）、<c>EXPIRED</c>（已过期）、<c>INACTIVE</c>（未启用）或 <c>UNCONFIGURED</c>（未配置），请勿仅按 <c>ExipreTime</c> 大小判断证书是否可用。</description></item>
        /// <item><description>当使用 APNs P8 鉴权密钥或未配置证书时，<c>ExipreTime</c> 返回 <c>0</c>；使用 P12 证书时返回 Unix 毫秒级时间戳（单位：ms）。</description></item>
        /// <item><description><c>Android</c> 字段仅反映国际地域支持的厂商通道（FCM、华为、荣耀、OPPO）是否已配置可用凭据。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckCertificateRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckCertificateResponse
        /// </returns>
        public async Task<CheckCertificateResponse> CheckCertificateWithOptionsAsync(CheckCertificateRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckCertificate",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckCertificateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>检查应用推送证书配置状态</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）在国际地域的 Android 厂商通道与 iOS APNs 凭据配置及有效期状态。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域 <c>Status</c> 枚举说明</b>：<c>ProductionCertInfo.Status</c> 与 <c>DevelopmentCertInfo.Status</c> 返回 <c>ACTIVE</c>（生效中）、<c>EXPIRED</c>（已过期）、<c>INACTIVE</c>（未启用）或 <c>UNCONFIGURED</c>（未配置），请勿仅按 <c>ExipreTime</c> 大小判断证书是否可用。</description></item>
        /// <item><description>当使用 APNs P8 鉴权密钥或未配置证书时，<c>ExipreTime</c> 返回 <c>0</c>；使用 P12 证书时返回 Unix 毫秒级时间戳（单位：ms）。</description></item>
        /// <item><description><c>Android</c> 字段仅反映国际地域支持的厂商通道（FCM、华为、荣耀、OPPO）是否已配置可用凭据。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckCertificateRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckCertificateResponse
        /// </returns>
        public CheckCertificateResponse CheckCertificate(CheckCertificateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CheckCertificateWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>检查应用推送证书配置状态</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）在国际地域的 Android 厂商通道与 iOS APNs 凭据配置及有效期状态。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域 <c>Status</c> 枚举说明</b>：<c>ProductionCertInfo.Status</c> 与 <c>DevelopmentCertInfo.Status</c> 返回 <c>ACTIVE</c>（生效中）、<c>EXPIRED</c>（已过期）、<c>INACTIVE</c>（未启用）或 <c>UNCONFIGURED</c>（未配置），请勿仅按 <c>ExipreTime</c> 大小判断证书是否可用。</description></item>
        /// <item><description>当使用 APNs P8 鉴权密钥或未配置证书时，<c>ExipreTime</c> 返回 <c>0</c>；使用 P12 证书时返回 Unix 毫秒级时间戳（单位：ms）。</description></item>
        /// <item><description><c>Android</c> 字段仅反映国际地域支持的厂商通道（FCM、华为、荣耀、OPPO）是否已配置可用凭据。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckCertificateRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckCertificateResponse
        /// </returns>
        public async Task<CheckCertificateResponse> CheckCertificateAsync(CheckCertificateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CheckCertificateWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量检查设备有效性</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于批量检查指定设备 ID 列表在当前应用（<c>AppKey</c>）中的注册与可用状态，便于业务侧排查无效或未注册设备。</para>
        /// <list type="bullet">
        /// <item><description>单次请求 <c>DeviceIds</c> 以英文逗号分隔，最多支持校验 <b>1,000</b> 个设备 ID。</description></item>
        /// <item><description>仅校验当前地域（<c>ap-southeast-1</c>）该应用下的 Android 与 iOS 设备注册记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckDevicesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckDevicesResponse
        /// </returns>
        public CheckDevicesResponse CheckDevicesWithOptions(CheckDevicesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceIds))
            {
                query["DeviceIds"] = request.DeviceIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckDevices",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckDevicesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量检查设备有效性</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于批量检查指定设备 ID 列表在当前应用（<c>AppKey</c>）中的注册与可用状态，便于业务侧排查无效或未注册设备。</para>
        /// <list type="bullet">
        /// <item><description>单次请求 <c>DeviceIds</c> 以英文逗号分隔，最多支持校验 <b>1,000</b> 个设备 ID。</description></item>
        /// <item><description>仅校验当前地域（<c>ap-southeast-1</c>）该应用下的 Android 与 iOS 设备注册记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckDevicesRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CheckDevicesResponse
        /// </returns>
        public async Task<CheckDevicesResponse> CheckDevicesWithOptionsAsync(CheckDevicesRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceIds))
            {
                query["DeviceIds"] = request.DeviceIds;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CheckDevices",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<CheckDevicesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量检查设备有效性</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于批量检查指定设备 ID 列表在当前应用（<c>AppKey</c>）中的注册与可用状态，便于业务侧排查无效或未注册设备。</para>
        /// <list type="bullet">
        /// <item><description>单次请求 <c>DeviceIds</c> 以英文逗号分隔，最多支持校验 <b>1,000</b> 个设备 ID。</description></item>
        /// <item><description>仅校验当前地域（<c>ap-southeast-1</c>）该应用下的 Android 与 iOS 设备注册记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckDevicesRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckDevicesResponse
        /// </returns>
        public CheckDevicesResponse CheckDevices(CheckDevicesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return CheckDevicesWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>批量检查设备有效性</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于批量检查指定设备 ID 列表在当前应用（<c>AppKey</c>）中的注册与可用状态，便于业务侧排查无效或未注册设备。</para>
        /// <list type="bullet">
        /// <item><description>单次请求 <c>DeviceIds</c> 以英文逗号分隔，最多支持校验 <b>1,000</b> 个设备 ID。</description></item>
        /// <item><description>仅校验当前地域（<c>ap-southeast-1</c>）该应用下的 Android 与 iOS 设备注册记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// CheckDevicesRequest
        /// </param>
        /// 
        /// <returns>
        /// CheckDevicesResponse
        /// </returns>
        public async Task<CheckDevicesResponse> CheckDevicesAsync(CheckDevicesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await CheckDevicesWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用标签列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）下已创建的全部活跃标签名称列表。</para>
        /// <list type="bullet">
        /// <item><description>国际地域（<c>2026-11-18</c>）默认最多返回 <b>10,000</b> 条标签记录，按标签名称字典序排列。</description></item>
        /// <item><description>返回结果会自动过滤已调用 <c>RemoveTag</c> 处于异步删除中（<c>DELETING</c>）的标签以及系统内部保留标签。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagsResponse
        /// </returns>
        public ListTagsResponse ListTagsWithOptions(ListTagsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTags",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用标签列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）下已创建的全部活跃标签名称列表。</para>
        /// <list type="bullet">
        /// <item><description>国际地域（<c>2026-11-18</c>）默认最多返回 <b>10,000</b> 条标签记录，按标签名称字典序排列。</description></item>
        /// <item><description>返回结果会自动过滤已调用 <c>RemoveTag</c> 处于异步删除中（<c>DELETING</c>）的标签以及系统内部保留标签。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTagsResponse
        /// </returns>
        public async Task<ListTagsResponse> ListTagsWithOptionsAsync(ListTagsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTags",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTagsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用标签列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）下已创建的全部活跃标签名称列表。</para>
        /// <list type="bullet">
        /// <item><description>国际地域（<c>2026-11-18</c>）默认最多返回 <b>10,000</b> 条标签记录，按标签名称字典序排列。</description></item>
        /// <item><description>返回结果会自动过滤已调用 <c>RemoveTag</c> 处于异步删除中（<c>DELETING</c>）的标签以及系统内部保留标签。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTagsResponse
        /// </returns>
        public ListTagsResponse ListTags(ListTagsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return ListTagsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用标签列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）下已创建的全部活跃标签名称列表。</para>
        /// <list type="bullet">
        /// <item><description>国际地域（<c>2026-11-18</c>）默认最多返回 <b>10,000</b> 条标签记录，按标签名称字典序排列。</description></item>
        /// <item><description>返回结果会自动过滤已调用 <c>RemoveTag</c> 处于异步删除中（<c>DELETING</c>）的标签以及系统内部保留标签。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ListTagsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTagsResponse
        /// </returns>
        public async Task<ListTagsResponse> ListTagsAsync(ListTagsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await ListTagsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版批量推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 在短时间内需要向大量不同设备或账号分别发送差异化内容的业务场景下，直接循环单推容易触发 QPS 限流。本接口支持单次最多传入 <b>100</b> 个独立的 <c>PushTask</c> 推送任务，按顺序返回对应的 <c>MessageIds</c> 列表。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，仅支持 HTTPS），继承 <c>PushV2</c> 的全部国际地域能力与通道约束。</description></item>
        /// <item><description><c>PushTasks</c> 中每条任务的 <c>Action</c> 仅支持 <c>PUSH_IMMEDIATELY</c>（立即推送）与 <c>SCHEDULED_PUSH</c>（定时推送）。</description></item>
        /// <item><description>每条任务的 <c>Target.Type</c> 仅支持 <c>DEVICE</c> 与 <c>ACCOUNT</c>（国际地域默认关闭 <c>ALIAS</c>，不支持 <c>TAG</c>/<c>ALL</c>/<c>FILE</c> 及短信补发 <c>Options.Sms</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// MassPushV2Request
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MassPushV2Response
        /// </returns>
        public MassPushV2Response MassPushV2WithOptions(MassPushV2Request tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            MassPushV2ShrinkRequest request = new MassPushV2ShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PushTasks))
            {
                request.PushTasksShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PushTasks, "PushTasks", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IdempotentToken))
            {
                query["IdempotentToken"] = request.IdempotentToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushTasksShrink))
            {
                query["PushTasks"] = request.PushTasksShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MassPushV2",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<MassPushV2Response>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版批量推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 在短时间内需要向大量不同设备或账号分别发送差异化内容的业务场景下，直接循环单推容易触发 QPS 限流。本接口支持单次最多传入 <b>100</b> 个独立的 <c>PushTask</c> 推送任务，按顺序返回对应的 <c>MessageIds</c> 列表。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，仅支持 HTTPS），继承 <c>PushV2</c> 的全部国际地域能力与通道约束。</description></item>
        /// <item><description><c>PushTasks</c> 中每条任务的 <c>Action</c> 仅支持 <c>PUSH_IMMEDIATELY</c>（立即推送）与 <c>SCHEDULED_PUSH</c>（定时推送）。</description></item>
        /// <item><description>每条任务的 <c>Target.Type</c> 仅支持 <c>DEVICE</c> 与 <c>ACCOUNT</c>（国际地域默认关闭 <c>ALIAS</c>，不支持 <c>TAG</c>/<c>ALL</c>/<c>FILE</c> 及短信补发 <c>Options.Sms</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// MassPushV2Request
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MassPushV2Response
        /// </returns>
        public async Task<MassPushV2Response> MassPushV2WithOptionsAsync(MassPushV2Request tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            MassPushV2ShrinkRequest request = new MassPushV2ShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PushTasks))
            {
                request.PushTasksShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PushTasks, "PushTasks", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IdempotentToken))
            {
                query["IdempotentToken"] = request.IdempotentToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushTasksShrink))
            {
                query["PushTasks"] = request.PushTasksShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MassPushV2",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<MassPushV2Response>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版批量推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 在短时间内需要向大量不同设备或账号分别发送差异化内容的业务场景下，直接循环单推容易触发 QPS 限流。本接口支持单次最多传入 <b>100</b> 个独立的 <c>PushTask</c> 推送任务，按顺序返回对应的 <c>MessageIds</c> 列表。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，仅支持 HTTPS），继承 <c>PushV2</c> 的全部国际地域能力与通道约束。</description></item>
        /// <item><description><c>PushTasks</c> 中每条任务的 <c>Action</c> 仅支持 <c>PUSH_IMMEDIATELY</c>（立即推送）与 <c>SCHEDULED_PUSH</c>（定时推送）。</description></item>
        /// <item><description>每条任务的 <c>Target.Type</c> 仅支持 <c>DEVICE</c> 与 <c>ACCOUNT</c>（国际地域默认关闭 <c>ALIAS</c>，不支持 <c>TAG</c>/<c>ALL</c>/<c>FILE</c> 及短信补发 <c>Options.Sms</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MassPushV2Request
        /// </param>
        /// 
        /// <returns>
        /// MassPushV2Response
        /// </returns>
        public MassPushV2Response MassPushV2(MassPushV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return MassPushV2WithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版批量推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 在短时间内需要向大量不同设备或账号分别发送差异化内容的业务场景下，直接循环单推容易触发 QPS 限流。本接口支持单次最多传入 <b>100</b> 个独立的 <c>PushTask</c> 推送任务，按顺序返回对应的 <c>MessageIds</c> 列表。</para>
        /// <list type="bullet">
        /// <item><description>本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，仅支持 HTTPS），继承 <c>PushV2</c> 的全部国际地域能力与通道约束。</description></item>
        /// <item><description><c>PushTasks</c> 中每条任务的 <c>Action</c> 仅支持 <c>PUSH_IMMEDIATELY</c>（立即推送）与 <c>SCHEDULED_PUSH</c>（定时推送）。</description></item>
        /// <item><description>每条任务的 <c>Target.Type</c> 仅支持 <c>DEVICE</c> 与 <c>ACCOUNT</c>（国际地域默认关闭 <c>ALIAS</c>，不支持 <c>TAG</c>/<c>ALL</c>/<c>FILE</c> 及短信补发 <c>Options.Sms</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MassPushV2Request
        /// </param>
        /// 
        /// <returns>
        /// MassPushV2Response
        /// </returns>
        public async Task<MassPushV2Response> MassPushV2Async(MassPushV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await MassPushV2WithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版高级推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，接入点 <c>emaspush.ap-southeast-1.aliyuncs.com</c>，仅支持 HTTPS 协议），支持 <b>Android</b> 与 <b>iOS</b> 平台推送（暂不支持 HarmonyOS）。</para>
        /// <list type="bullet">
        /// <item><description>应用按创建时所属地域严格隔离，调用时需传入归属于当前地域的 <c>AppKey</c>，跨地域调用将返回 <c>AppRegionMismatch</c>。</description></item>
        /// <item><description>Android 厂商通道支持 FCM、华为、荣耀与 OPPO（暂不支持小米、vivo、魅族及 Android ACCS 通道）；iOS 支持 APNs（P8/P12）与自有长连（ELS）。</description></item>
        /// <item><description>国际地域暂不支持短信补发（<c>Options.Sms</c>）、别名推送（<c>Target.Type=ALIAS</c>）及纯 <c>NOT</c> 标签表达式，传入将返回 <c>RegionUnsupported</c> 或参数校验错误。</description></item>
        /// <item><description>纯 FCM 透传消息载荷（<c>Title</c> + <c>Body</c> JSON）上限为 2,800 字节；全量/标签广播任务默认间隔 1 秒流控，超限返回 <c>Throttling.User</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// PushV2Request
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PushV2Response
        /// </returns>
        public PushV2Response PushV2WithOptions(PushV2Request tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            PushV2ShrinkRequest request = new PushV2ShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PushTask))
            {
                request.PushTaskShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PushTask, "PushTask", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IdempotentToken))
            {
                query["IdempotentToken"] = request.IdempotentToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushTaskShrink))
            {
                query["PushTask"] = request.PushTaskShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PushV2",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PushV2Response>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版高级推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，接入点 <c>emaspush.ap-southeast-1.aliyuncs.com</c>，仅支持 HTTPS 协议），支持 <b>Android</b> 与 <b>iOS</b> 平台推送（暂不支持 HarmonyOS）。</para>
        /// <list type="bullet">
        /// <item><description>应用按创建时所属地域严格隔离，调用时需传入归属于当前地域的 <c>AppKey</c>，跨地域调用将返回 <c>AppRegionMismatch</c>。</description></item>
        /// <item><description>Android 厂商通道支持 FCM、华为、荣耀与 OPPO（暂不支持小米、vivo、魅族及 Android ACCS 通道）；iOS 支持 APNs（P8/P12）与自有长连（ELS）。</description></item>
        /// <item><description>国际地域暂不支持短信补发（<c>Options.Sms</c>）、别名推送（<c>Target.Type=ALIAS</c>）及纯 <c>NOT</c> 标签表达式，传入将返回 <c>RegionUnsupported</c> 或参数校验错误。</description></item>
        /// <item><description>纯 FCM 透传消息载荷（<c>Title</c> + <c>Body</c> JSON）上限为 2,800 字节；全量/标签广播任务默认间隔 1 秒流控，超限返回 <c>Throttling.User</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="tmpReq">
        /// PushV2Request
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// PushV2Response
        /// </returns>
        public async Task<PushV2Response> PushV2WithOptionsAsync(PushV2Request tmpReq, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            PushV2ShrinkRequest request = new PushV2ShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PushTask))
            {
                request.PushTaskShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PushTask, "PushTask", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IdempotentToken))
            {
                query["IdempotentToken"] = request.IdempotentToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushTaskShrink))
            {
                query["PushTask"] = request.PushTaskShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "PushV2",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<PushV2Response>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版高级推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，接入点 <c>emaspush.ap-southeast-1.aliyuncs.com</c>，仅支持 HTTPS 协议），支持 <b>Android</b> 与 <b>iOS</b> 平台推送（暂不支持 HarmonyOS）。</para>
        /// <list type="bullet">
        /// <item><description>应用按创建时所属地域严格隔离，调用时需传入归属于当前地域的 <c>AppKey</c>，跨地域调用将返回 <c>AppRegionMismatch</c>。</description></item>
        /// <item><description>Android 厂商通道支持 FCM、华为、荣耀与 OPPO（暂不支持小米、vivo、魅族及 Android ACCS 通道）；iOS 支持 APNs（P8/P12）与自有长连（ELS）。</description></item>
        /// <item><description>国际地域暂不支持短信补发（<c>Options.Sms</c>）、别名推送（<c>Target.Type=ALIAS</c>）及纯 <c>NOT</c> 标签表达式，传入将返回 <c>RegionUnsupported</c> 或参数校验错误。</description></item>
        /// <item><description>纯 FCM 透传消息载荷（<c>Title</c> + <c>Body</c> JSON）上限为 2,800 字节；全量/标签广播任务默认间隔 1 秒流控，超限返回 <c>Throttling.User</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PushV2Request
        /// </param>
        /// 
        /// <returns>
        /// PushV2Response
        /// </returns>
        public PushV2Response PushV2(PushV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return PushV2WithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>新版高级推送接口</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>请确保在使用该接口前，已充分了解 EMAS 移动推送产品的<a href="https://help.aliyun.com/document_detail/434638.html">收费方式和价格</a>。</em>*
        /// 本接口适用于国际地域（新加坡 <c>ap-southeast-1</c>，API 版本 <c>2026-11-18</c>，接入点 <c>emaspush.ap-southeast-1.aliyuncs.com</c>，仅支持 HTTPS 协议），支持 <b>Android</b> 与 <b>iOS</b> 平台推送（暂不支持 HarmonyOS）。</para>
        /// <list type="bullet">
        /// <item><description>应用按创建时所属地域严格隔离，调用时需传入归属于当前地域的 <c>AppKey</c>，跨地域调用将返回 <c>AppRegionMismatch</c>。</description></item>
        /// <item><description>Android 厂商通道支持 FCM、华为、荣耀与 OPPO（暂不支持小米、vivo、魅族及 Android ACCS 通道）；iOS 支持 APNs（P8/P12）与自有长连（ELS）。</description></item>
        /// <item><description>国际地域暂不支持短信补发（<c>Options.Sms</c>）、别名推送（<c>Target.Type=ALIAS</c>）及纯 <c>NOT</c> 标签表达式，传入将返回 <c>RegionUnsupported</c> 或参数校验错误。</description></item>
        /// <item><description>纯 FCM 透传消息载荷（<c>Title</c> + <c>Body</c> JSON）上限为 2,800 字节；全量/标签广播任务默认间隔 1 秒流控，超限返回 <c>Throttling.User</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// PushV2Request
        /// </param>
        /// 
        /// <returns>
        /// PushV2Response
        /// </returns>
        public async Task<PushV2Response> PushV2Async(PushV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await PushV2WithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询设备详情</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个已注册设备在当前应用（<c>AppKey</c>）下的详细信息，包括平台类型、推送开关、长连接在线态、绑定账号、标签及最近活跃时间。</para>
        /// <list type="bullet">
        /// <item><description><c>DeviceType</c> 返回全大写平台标识（<c>ANDROID</c> 或 <c>IOS</c>），国际地域不包含 HarmonyOS 设备。</description></item>
        /// <item><description><c>DeviceToken</c> 返回当前主活跃通道地址并强制进行安全脱敏展示。</description></item>
        /// <item><description>国际地域暂不支持手机号绑定与别名（Alias）能力，<c>PhoneNumber</c> 与 <c>Alias</c> 默认返回空字符串；<c>LastOnlineTime</c> 采用 ISO 8601 UTC 格式。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceInfoResponse
        /// </returns>
        public QueryDeviceInfoResponse QueryDeviceInfoWithOptions(QueryDeviceInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceId))
            {
                query["DeviceId"] = request.DeviceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDeviceInfo",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDeviceInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询设备详情</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个已注册设备在当前应用（<c>AppKey</c>）下的详细信息，包括平台类型、推送开关、长连接在线态、绑定账号、标签及最近活跃时间。</para>
        /// <list type="bullet">
        /// <item><description><c>DeviceType</c> 返回全大写平台标识（<c>ANDROID</c> 或 <c>IOS</c>），国际地域不包含 HarmonyOS 设备。</description></item>
        /// <item><description><c>DeviceToken</c> 返回当前主活跃通道地址并强制进行安全脱敏展示。</description></item>
        /// <item><description>国际地域暂不支持手机号绑定与别名（Alias）能力，<c>PhoneNumber</c> 与 <c>Alias</c> 默认返回空字符串；<c>LastOnlineTime</c> 采用 ISO 8601 UTC 格式。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceInfoRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceInfoResponse
        /// </returns>
        public async Task<QueryDeviceInfoResponse> QueryDeviceInfoWithOptionsAsync(QueryDeviceInfoRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceId))
            {
                query["DeviceId"] = request.DeviceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDeviceInfo",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDeviceInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询设备详情</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个已注册设备在当前应用（<c>AppKey</c>）下的详细信息，包括平台类型、推送开关、长连接在线态、绑定账号、标签及最近活跃时间。</para>
        /// <list type="bullet">
        /// <item><description><c>DeviceType</c> 返回全大写平台标识（<c>ANDROID</c> 或 <c>IOS</c>），国际地域不包含 HarmonyOS 设备。</description></item>
        /// <item><description><c>DeviceToken</c> 返回当前主活跃通道地址并强制进行安全脱敏展示。</description></item>
        /// <item><description>国际地域暂不支持手机号绑定与别名（Alias）能力，<c>PhoneNumber</c> 与 <c>Alias</c> 默认返回空字符串；<c>LastOnlineTime</c> 采用 ISO 8601 UTC 格式。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceInfoResponse
        /// </returns>
        public QueryDeviceInfoResponse QueryDeviceInfo(QueryDeviceInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDeviceInfoWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询设备详情</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个已注册设备在当前应用（<c>AppKey</c>）下的详细信息，包括平台类型、推送开关、长连接在线态、绑定账号、标签及最近活跃时间。</para>
        /// <list type="bullet">
        /// <item><description><c>DeviceType</c> 返回全大写平台标识（<c>ANDROID</c> 或 <c>IOS</c>），国际地域不包含 HarmonyOS 设备。</description></item>
        /// <item><description><c>DeviceToken</c> 返回当前主活跃通道地址并强制进行安全脱敏展示。</description></item>
        /// <item><description>国际地域暂不支持手机号绑定与别名（Alias）能力，<c>PhoneNumber</c> 与 <c>Alias</c> 默认返回空字符串；<c>LastOnlineTime</c> 采用 ISO 8601 UTC 格式。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceInfoResponse
        /// </returns>
        public async Task<QueryDeviceInfoResponse> QueryDeviceInfoAsync(QueryDeviceInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDeviceInfoWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>设备新增与留存</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的每日新增设备数（<c>NEW</c>）或累计设备总数（<c>TOTAL</c>）统计数据。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日，仅支持按天返回；<c>StartTime</c> 与 <c>EndTime</c> 均采用 ISO 8601 UTC 格式（<c>YYYY-MM-DDThh:mm:ssZ</c>），查询跨度最长不超过 <b>31 天</b>，且 <c>StartTime</c> 不可晚于 <c>EndTime</c> 或当前时间。</description></item>
        /// <item><description><c>DeviceType</c> 支持 <c>ALL</c>、<c>ANDROID</c>、<c>iOS</c>（国际地域不包含 HarmonyOS 数据），不传默认 <c>ALL</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceStatRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceStatResponse
        /// </returns>
        public QueryDeviceStatResponse QueryDeviceStatWithOptions(QueryDeviceStatRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceType))
            {
                query["DeviceType"] = request.DeviceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryType))
            {
                query["QueryType"] = request.QueryType;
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
                Action = "QueryDeviceStat",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDeviceStatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>设备新增与留存</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的每日新增设备数（<c>NEW</c>）或累计设备总数（<c>TOTAL</c>）统计数据。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日，仅支持按天返回；<c>StartTime</c> 与 <c>EndTime</c> 均采用 ISO 8601 UTC 格式（<c>YYYY-MM-DDThh:mm:ssZ</c>），查询跨度最长不超过 <b>31 天</b>，且 <c>StartTime</c> 不可晚于 <c>EndTime</c> 或当前时间。</description></item>
        /// <item><description><c>DeviceType</c> 支持 <c>ALL</c>、<c>ANDROID</c>、<c>iOS</c>（国际地域不包含 HarmonyOS 数据），不传默认 <c>ALL</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceStatRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceStatResponse
        /// </returns>
        public async Task<QueryDeviceStatResponse> QueryDeviceStatWithOptionsAsync(QueryDeviceStatRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeviceType))
            {
                query["DeviceType"] = request.DeviceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryType))
            {
                query["QueryType"] = request.QueryType;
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
                Action = "QueryDeviceStat",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDeviceStatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>设备新增与留存</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的每日新增设备数（<c>NEW</c>）或累计设备总数（<c>TOTAL</c>）统计数据。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日，仅支持按天返回；<c>StartTime</c> 与 <c>EndTime</c> 均采用 ISO 8601 UTC 格式（<c>YYYY-MM-DDThh:mm:ssZ</c>），查询跨度最长不超过 <b>31 天</b>，且 <c>StartTime</c> 不可晚于 <c>EndTime</c> 或当前时间。</description></item>
        /// <item><description><c>DeviceType</c> 支持 <c>ALL</c>、<c>ANDROID</c>、<c>iOS</c>（国际地域不包含 HarmonyOS 数据），不传默认 <c>ALL</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceStatRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceStatResponse
        /// </returns>
        public QueryDeviceStatResponse QueryDeviceStat(QueryDeviceStatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDeviceStatWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>设备新增与留存</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的每日新增设备数（<c>NEW</c>）或累计设备总数（<c>TOTAL</c>）统计数据。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日，仅支持按天返回；<c>StartTime</c> 与 <c>EndTime</c> 均采用 ISO 8601 UTC 格式（<c>YYYY-MM-DDThh:mm:ssZ</c>），查询跨度最长不超过 <b>31 天</b>，且 <c>StartTime</c> 不可晚于 <c>EndTime</c> 或当前时间。</description></item>
        /// <item><description><c>DeviceType</c> 支持 <c>ALL</c>、<c>ANDROID</c>、<c>iOS</c>（国际地域不包含 HarmonyOS 数据），不传默认 <c>ALL</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDeviceStatRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDeviceStatResponse
        /// </returns>
        public async Task<QueryDeviceStatResponse> QueryDeviceStatAsync(QueryDeviceStatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDeviceStatWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按账号查询绑定设备列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定业务账号（<c>Account</c>）在当前应用（<c>AppKey</c>）下已绑定的全部有效设备 ID 列表。</para>
        /// <list type="bullet">
        /// <item><description><c>Account</c> 参数按 UTF-8 编码强校验，最大长度不超过 <b>64 字节</b>。</description></item>
        /// <item><description>查询直接回查当前地域设备主表，返回结果按 <c>DeviceId</c> 升序排列。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDevicesByAccountRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDevicesByAccountResponse
        /// </returns>
        public QueryDevicesByAccountResponse QueryDevicesByAccountWithOptions(QueryDevicesByAccountRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Account))
            {
                query["Account"] = request.Account;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDevicesByAccount",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDevicesByAccountResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按账号查询绑定设备列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定业务账号（<c>Account</c>）在当前应用（<c>AppKey</c>）下已绑定的全部有效设备 ID 列表。</para>
        /// <list type="bullet">
        /// <item><description><c>Account</c> 参数按 UTF-8 编码强校验，最大长度不超过 <b>64 字节</b>。</description></item>
        /// <item><description>查询直接回查当前地域设备主表，返回结果按 <c>DeviceId</c> 升序排列。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDevicesByAccountRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDevicesByAccountResponse
        /// </returns>
        public async Task<QueryDevicesByAccountResponse> QueryDevicesByAccountWithOptionsAsync(QueryDevicesByAccountRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Account))
            {
                query["Account"] = request.Account;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDevicesByAccount",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDevicesByAccountResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按账号查询绑定设备列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定业务账号（<c>Account</c>）在当前应用（<c>AppKey</c>）下已绑定的全部有效设备 ID 列表。</para>
        /// <list type="bullet">
        /// <item><description><c>Account</c> 参数按 UTF-8 编码强校验，最大长度不超过 <b>64 字节</b>。</description></item>
        /// <item><description>查询直接回查当前地域设备主表，返回结果按 <c>DeviceId</c> 升序排列。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDevicesByAccountRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDevicesByAccountResponse
        /// </returns>
        public QueryDevicesByAccountResponse QueryDevicesByAccount(QueryDevicesByAccountRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryDevicesByAccountWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>按账号查询绑定设备列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定业务账号（<c>Account</c>）在当前应用（<c>AppKey</c>）下已绑定的全部有效设备 ID 列表。</para>
        /// <list type="bullet">
        /// <item><description><c>Account</c> 参数按 UTF-8 编码强校验，最大长度不超过 <b>64 字节</b>。</description></item>
        /// <item><description>查询直接回查当前地域设备主表，返回结果按 <c>DeviceId</c> 升序排列。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryDevicesByAccountRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDevicesByAccountResponse
        /// </returns>
        public async Task<QueryDevicesByAccountResponse> QueryDevicesByAccountAsync(QueryDevicesByAccountRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryDevicesByAccountWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询推送记录列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询指定应用（<c>AppKey</c>）的历史推送任务记录，支持按消息类型、目标类型、触发来源与标题/正文关键字组合筛选。</para>
        /// <list type="bullet">
        /// <item><description><c>StartTime</c> 与 <c>EndTime</c> 为必填项，时间跨度不超过 <b>31 天</b>，底层记录默认保留约 <b>30 天</b>；所有返回时间字段（<c>PushTime</c>）均采用 ISO 8601 UTC 格式。</description></item>
        /// <item><description>建议使用 <c>PageSize</c>（1~100，默认 20）配合 <c>NextToken</c> 游标翻页（兼容传统 <c>Page</c> 页码翻页）。</description></item>
        /// <item><description>国际地域不包含 HarmonyOS 及 <c>ALIAS</c> 类型的历史推送记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushRecordsResponse
        /// </returns>
        public QueryPushRecordsResponse QueryPushRecordsWithOptions(QueryPushRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["Page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushType))
            {
                query["PushType"] = request.PushType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Target))
            {
                query["Target"] = request.Target;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPushRecords",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushRecordsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询推送记录列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询指定应用（<c>AppKey</c>）的历史推送任务记录，支持按消息类型、目标类型、触发来源与标题/正文关键字组合筛选。</para>
        /// <list type="bullet">
        /// <item><description><c>StartTime</c> 与 <c>EndTime</c> 为必填项，时间跨度不超过 <b>31 天</b>，底层记录默认保留约 <b>30 天</b>；所有返回时间字段（<c>PushTime</c>）均采用 ISO 8601 UTC 格式。</description></item>
        /// <item><description>建议使用 <c>PageSize</c>（1~100，默认 20）配合 <c>NextToken</c> 游标翻页（兼容传统 <c>Page</c> 页码翻页）。</description></item>
        /// <item><description>国际地域不包含 HarmonyOS 及 <c>ALIAS</c> 类型的历史推送记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushRecordsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushRecordsResponse
        /// </returns>
        public async Task<QueryPushRecordsResponse> QueryPushRecordsWithOptionsAsync(QueryPushRecordsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["Page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["PageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PushType))
            {
                query["PushType"] = request.PushType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["Source"] = request.Source;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["StartTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Target))
            {
                query["Target"] = request.Target;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPushRecords",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushRecordsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询推送记录列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询指定应用（<c>AppKey</c>）的历史推送任务记录，支持按消息类型、目标类型、触发来源与标题/正文关键字组合筛选。</para>
        /// <list type="bullet">
        /// <item><description><c>StartTime</c> 与 <c>EndTime</c> 为必填项，时间跨度不超过 <b>31 天</b>，底层记录默认保留约 <b>30 天</b>；所有返回时间字段（<c>PushTime</c>）均采用 ISO 8601 UTC 格式。</description></item>
        /// <item><description>建议使用 <c>PageSize</c>（1~100，默认 20）配合 <c>NextToken</c> 游标翻页（兼容传统 <c>Page</c> 页码翻页）。</description></item>
        /// <item><description>国际地域不包含 HarmonyOS 及 <c>ALIAS</c> 类型的历史推送记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushRecordsResponse
        /// </returns>
        public QueryPushRecordsResponse QueryPushRecords(QueryPushRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryPushRecordsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询推送记录列表</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>分页查询指定应用（<c>AppKey</c>）的历史推送任务记录，支持按消息类型、目标类型、触发来源与标题/正文关键字组合筛选。</para>
        /// <list type="bullet">
        /// <item><description><c>StartTime</c> 与 <c>EndTime</c> 为必填项，时间跨度不超过 <b>31 天</b>，底层记录默认保留约 <b>30 天</b>；所有返回时间字段（<c>PushTime</c>）均采用 ISO 8601 UTC 格式。</description></item>
        /// <item><description>建议使用 <c>PageSize</c>（1~100，默认 20）配合 <c>NextToken</c> 游标翻页（兼容传统 <c>Page</c> 页码翻页）。</description></item>
        /// <item><description>国际地域不包含 HarmonyOS 及 <c>ALIAS</c> 类型的历史推送记录。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushRecordsRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushRecordsResponse
        /// </returns>
        public async Task<QueryPushRecordsResponse> QueryPushRecordsAsync(QueryPushRecordsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryPushRecordsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用维度推送统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）按天聚合的推送全链路统计数据（受理数、送出数、到达数、打开数、清除数）。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域说明</b>：<c>Granularity</c> 当前仅支持 <c>DAY</c>（按天统计，T+1 生效），统一按 <b>UTC（零时区）</b> 切日；查询跨度不超过 <b>31 天</b>。</description></item>
        /// <item><description>国际地域暂不支持短信补发功能，返回结果中的 5 个 <c>Sms*</c> 短信统计字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByAppResponse
        /// </returns>
        public QueryPushStatByAppResponse QueryPushStatByAppWithOptions(QueryPushStatByAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["Granularity"] = request.Granularity;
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
                Action = "QueryPushStatByApp",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushStatByAppResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用维度推送统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）按天聚合的推送全链路统计数据（受理数、送出数、到达数、打开数、清除数）。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域说明</b>：<c>Granularity</c> 当前仅支持 <c>DAY</c>（按天统计，T+1 生效），统一按 <b>UTC（零时区）</b> 切日；查询跨度不超过 <b>31 天</b>。</description></item>
        /// <item><description>国际地域暂不支持短信补发功能，返回结果中的 5 个 <c>Sms*</c> 短信统计字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByAppRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByAppResponse
        /// </returns>
        public async Task<QueryPushStatByAppResponse> QueryPushStatByAppWithOptionsAsync(QueryPushStatByAppRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["Granularity"] = request.Granularity;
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
                Action = "QueryPushStatByApp",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushStatByAppResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用维度推送统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）按天聚合的推送全链路统计数据（受理数、送出数、到达数、打开数、清除数）。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域说明</b>：<c>Granularity</c> 当前仅支持 <c>DAY</c>（按天统计，T+1 生效），统一按 <b>UTC（零时区）</b> 切日；查询跨度不超过 <b>31 天</b>。</description></item>
        /// <item><description>国际地域暂不支持短信补发功能，返回结果中的 5 个 <c>Sms*</c> 短信统计字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByAppRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByAppResponse
        /// </returns>
        public QueryPushStatByAppResponse QueryPushStatByApp(QueryPushStatByAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryPushStatByAppWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询应用维度推送统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询指定应用（<c>AppKey</c>）按天聚合的推送全链路统计数据（受理数、送出数、到达数、打开数、清除数）。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域说明</b>：<c>Granularity</c> 当前仅支持 <c>DAY</c>（按天统计，T+1 生效），统一按 <b>UTC（零时区）</b> 切日；查询跨度不超过 <b>31 天</b>。</description></item>
        /// <item><description>国际地域暂不支持短信补发功能，返回结果中的 5 个 <c>Sms*</c> 短信统计字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByAppRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByAppResponse
        /// </returns>
        public async Task<QueryPushStatByAppResponse> QueryPushStatByAppAsync(QueryPushStatByAppRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryPushStatByAppWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询消息级推送与回执统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单条推送消息（<c>MessageId</c>）在全生命周期各阶段的汇总统计计数。</para>
        /// <list type="bullet">
        /// <item><description><b>数据窗口说明</b>：默认返回 T+1 离线权威统计数据，保留窗口为近 <b>14 天</b>（UTC 今日前 14 天至昨日）；当日新发送尚未完成 T+1 汇总前可能返回空列表。</description></item>
        /// <item><description>国际地域暂不支持短信补发，返回结果中的 5 个 <c>Sms*</c> 字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByMsgRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByMsgResponse
        /// </returns>
        public QueryPushStatByMsgResponse QueryPushStatByMsgWithOptions(QueryPushStatByMsgRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPushStatByMsg",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushStatByMsgResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询消息级推送与回执统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单条推送消息（<c>MessageId</c>）在全生命周期各阶段的汇总统计计数。</para>
        /// <list type="bullet">
        /// <item><description><b>数据窗口说明</b>：默认返回 T+1 离线权威统计数据，保留窗口为近 <b>14 天</b>（UTC 今日前 14 天至昨日）；当日新发送尚未完成 T+1 汇总前可能返回空列表。</description></item>
        /// <item><description>国际地域暂不支持短信补发，返回结果中的 5 个 <c>Sms*</c> 字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByMsgRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByMsgResponse
        /// </returns>
        public async Task<QueryPushStatByMsgResponse> QueryPushStatByMsgWithOptionsAsync(QueryPushStatByMsgRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MessageId))
            {
                query["MessageId"] = request.MessageId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryPushStatByMsg",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryPushStatByMsgResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询消息级推送与回执统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单条推送消息（<c>MessageId</c>）在全生命周期各阶段的汇总统计计数。</para>
        /// <list type="bullet">
        /// <item><description><b>数据窗口说明</b>：默认返回 T+1 离线权威统计数据，保留窗口为近 <b>14 天</b>（UTC 今日前 14 天至昨日）；当日新发送尚未完成 T+1 汇总前可能返回空列表。</description></item>
        /// <item><description>国际地域暂不支持短信补发，返回结果中的 5 个 <c>Sms*</c> 字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByMsgRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByMsgResponse
        /// </returns>
        public QueryPushStatByMsgResponse QueryPushStatByMsg(QueryPushStatByMsgRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryPushStatByMsgWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询消息级推送与回执统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单条推送消息（<c>MessageId</c>）在全生命周期各阶段的汇总统计计数。</para>
        /// <list type="bullet">
        /// <item><description><b>数据窗口说明</b>：默认返回 T+1 离线权威统计数据，保留窗口为近 <b>14 天</b>（UTC 今日前 14 天至昨日）；当日新发送尚未完成 T+1 汇总前可能返回空列表。</description></item>
        /// <item><description>国际地域暂不支持短信补发，返回结果中的 5 个 <c>Sms*</c> 字段恒为空值（<c>null</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryPushStatByMsgRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryPushStatByMsgResponse
        /// </returns>
        public async Task<QueryPushStatByMsgResponse> QueryPushStatByMsgAsync(QueryPushStatByMsgRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryPushStatByMsgWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询对象已绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个设备在当前移动推送应用下已绑定的标签列表，自动过滤正在删除中的标签。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>每次查询仅支持传入单个设备 ID（<c>ClientKey</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTagsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTagsResponse
        /// </returns>
        public QueryTagsResponse QueryTagsWithOptions(QueryTagsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTags",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTagsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询对象已绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个设备在当前移动推送应用下已绑定的标签列表，自动过滤正在删除中的标签。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>每次查询仅支持传入单个设备 ID（<c>ClientKey</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTagsRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTagsResponse
        /// </returns>
        public async Task<QueryTagsResponse> QueryTagsWithOptionsAsync(QueryTagsRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTags",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTagsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询对象已绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个设备在当前移动推送应用下已绑定的标签列表，自动过滤正在删除中的标签。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>每次查询仅支持传入单个设备 ID（<c>ClientKey</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTagsRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTagsResponse
        /// </returns>
        public QueryTagsResponse QueryTags(QueryTagsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryTagsWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>查询对象已绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询单个设备在当前移动推送应用下已绑定的标签列表，自动过滤正在删除中的标签。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>每次查询仅支持传入单个设备 ID（<c>ClientKey</c>）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTagsRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTagsResponse
        /// </returns>
        public async Task<QueryTagsResponse> QueryTagsAsync(QueryTagsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryTagsWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>去重设备统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的去重活跃设备统计数据（T+1 预计算口径，用于账单与活跃规模核对）。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日；按 <c>DAY</c> 查询时间跨度不超过 <b>31 天</b>，按 <c>MONTH</c> 查询跨度不超过 <b>366 天</b>（超限分别返回 <c>InvalidPeriod.ExceedMonth</c> / <c>InvalidPeriod.ExceedYear</c>）。</description></item>
        /// <item><description><c>Granularity</c> 区分大小写，仅支持 <c>DAY</c> 或 <c>MONTH</c>，传入其他值返回 <c>Invalid.Parameter</c>（HTTP 400）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryUniqueDeviceStatRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryUniqueDeviceStatResponse
        /// </returns>
        public QueryUniqueDeviceStatResponse QueryUniqueDeviceStatWithOptions(QueryUniqueDeviceStatRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["Granularity"] = request.Granularity;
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
                Action = "QueryUniqueDeviceStat",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryUniqueDeviceStatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>去重设备统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的去重活跃设备统计数据（T+1 预计算口径，用于账单与活跃规模核对）。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日；按 <c>DAY</c> 查询时间跨度不超过 <b>31 天</b>，按 <c>MONTH</c> 查询跨度不超过 <b>366 天</b>（超限分别返回 <c>InvalidPeriod.ExceedMonth</c> / <c>InvalidPeriod.ExceedYear</c>）。</description></item>
        /// <item><description><c>Granularity</c> 区分大小写，仅支持 <c>DAY</c> 或 <c>MONTH</c>，传入其他值返回 <c>Invalid.Parameter</c>（HTTP 400）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryUniqueDeviceStatRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryUniqueDeviceStatResponse
        /// </returns>
        public async Task<QueryUniqueDeviceStatResponse> QueryUniqueDeviceStatWithOptionsAsync(QueryUniqueDeviceStatRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["EndTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Granularity))
            {
                query["Granularity"] = request.Granularity;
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
                Action = "QueryUniqueDeviceStat",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryUniqueDeviceStatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>去重设备统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的去重活跃设备统计数据（T+1 预计算口径，用于账单与活跃规模核对）。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日；按 <c>DAY</c> 查询时间跨度不超过 <b>31 天</b>，按 <c>MONTH</c> 查询跨度不超过 <b>366 天</b>（超限分别返回 <c>InvalidPeriod.ExceedMonth</c> / <c>InvalidPeriod.ExceedYear</c>）。</description></item>
        /// <item><description><c>Granularity</c> 区分大小写，仅支持 <c>DAY</c> 或 <c>MONTH</c>，传入其他值返回 <c>Invalid.Parameter</c>（HTTP 400）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryUniqueDeviceStatRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryUniqueDeviceStatResponse
        /// </returns>
        public QueryUniqueDeviceStatResponse QueryUniqueDeviceStat(QueryUniqueDeviceStatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return QueryUniqueDeviceStatWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>去重设备统计</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>查询应用维度的去重活跃设备统计数据（T+1 预计算口径，用于账单与活跃规模核对）。</para>
        /// <list type="bullet">
        /// <item><description><b>统计时区与周期限制</b>：国际地域统一按 <b>UTC（零时区）</b> 切日；按 <c>DAY</c> 查询时间跨度不超过 <b>31 天</b>，按 <c>MONTH</c> 查询跨度不超过 <b>366 天</b>（超限分别返回 <c>InvalidPeriod.ExceedMonth</c> / <c>InvalidPeriod.ExceedYear</c>）。</description></item>
        /// <item><description><c>Granularity</c> 区分大小写，仅支持 <c>DAY</c> 或 <c>MONTH</c>，传入其他值返回 <c>Invalid.Parameter</c>（HTTP 400）。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryUniqueDeviceStatRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryUniqueDeviceStatResponse
        /// </returns>
        public async Task<QueryUniqueDeviceStatResponse> QueryUniqueDeviceStatAsync(QueryUniqueDeviceStatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await QueryUniqueDeviceStatWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除应用标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除当前应用（<c>AppKey</c>）下的指定标签名称。</para>
        /// <list type="bullet">
        /// <item><description>调用成功后标签会立即标记为删除中（<c>DELETING</c>），后台将异步清理所有设备的该标签绑定关系，耗时取决于该标签绑定的设备规模。</description></item>
        /// <item><description><b>删除冷却期提示</b>：在后台异步清理完成前，请勿重新绑定或重建同名标签；冷却期内调用 <c>BindTag</c> 绑定同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。建议同一应用删除并重建同名标签至少间隔 5 分钟以上。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveTagResponse
        /// </returns>
        public RemoveTagResponse RemoveTagWithOptions(RemoveTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveTagResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除应用标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除当前应用（<c>AppKey</c>）下的指定标签名称。</para>
        /// <list type="bullet">
        /// <item><description>调用成功后标签会立即标记为删除中（<c>DELETING</c>），后台将异步清理所有设备的该标签绑定关系，耗时取决于该标签绑定的设备规模。</description></item>
        /// <item><description><b>删除冷却期提示</b>：在后台异步清理完成前，请勿重新绑定或重建同名标签；冷却期内调用 <c>BindTag</c> 绑定同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。建议同一应用删除并重建同名标签至少间隔 5 分钟以上。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RemoveTagResponse
        /// </returns>
        public async Task<RemoveTagResponse> RemoveTagWithOptionsAsync(RemoveTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RemoveTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<RemoveTagResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除应用标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除当前应用（<c>AppKey</c>）下的指定标签名称。</para>
        /// <list type="bullet">
        /// <item><description>调用成功后标签会立即标记为删除中（<c>DELETING</c>），后台将异步清理所有设备的该标签绑定关系，耗时取决于该标签绑定的设备规模。</description></item>
        /// <item><description><b>删除冷却期提示</b>：在后台异步清理完成前，请勿重新绑定或重建同名标签；冷却期内调用 <c>BindTag</c> 绑定同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。建议同一应用删除并重建同名标签至少间隔 5 分钟以上。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveTagRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveTagResponse
        /// </returns>
        public RemoveTagResponse RemoveTag(RemoveTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return RemoveTagWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>删除应用标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>删除当前应用（<c>AppKey</c>）下的指定标签名称。</para>
        /// <list type="bullet">
        /// <item><description>调用成功后标签会立即标记为删除中（<c>DELETING</c>），后台将异步清理所有设备的该标签绑定关系，耗时取决于该标签绑定的设备规模。</description></item>
        /// <item><description><b>删除冷却期提示</b>：在后台异步清理完成前，请勿重新绑定或重建同名标签；冷却期内调用 <c>BindTag</c> 绑定同名标签将返回 <c>TagInDeleting</c>（HTTP 405）。建议同一应用删除并重建同名标签至少间隔 5 分钟以上。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// RemoveTagRequest
        /// </param>
        /// 
        /// <returns>
        /// RemoveTagResponse
        /// </returns>
        public async Task<RemoveTagResponse> RemoveTagAsync(RemoveTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await RemoveTagWithOptionsAsync(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>解绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于解除一个或多个设备与指定标签的绑定关系，解绑后设备不再命中该标签的后续推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多支持 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多支持 <b>100</b> 个标签，单个标签长度不超过 128 个字符。</description></item>
        /// <item><description>解绑操作仅移除设备与标签的关联关系，不会删除应用维度的标签定义；如需彻底删除标签请调用 <c>RemoveTag</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UnbindTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnbindTagResponse
        /// </returns>
        public UnbindTagResponse UnbindTagWithOptions(UnbindTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UnbindTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnbindTagResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>解绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于解除一个或多个设备与指定标签的绑定关系，解绑后设备不再命中该标签的后续推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多支持 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多支持 <b>100</b> 个标签，单个标签长度不超过 128 个字符。</description></item>
        /// <item><description>解绑操作仅移除设备与标签的关联关系，不会删除应用维度的标签定义；如需彻底删除标签请调用 <c>RemoveTag</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UnbindTagRequest
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UnbindTagResponse
        /// </returns>
        public async Task<UnbindTagResponse> UnbindTagWithOptionsAsync(UnbindTagRequest request, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppKey))
            {
                query["AppKey"] = request.AppKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClientKey))
            {
                query["ClientKey"] = request.ClientKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.KeyType))
            {
                query["KeyType"] = request.KeyType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TagName))
            {
                query["TagName"] = request.TagName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UnbindTag",
                Version = "2026-11-18",
                Protocol = "HTTPS",
                Pathname = "/",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                ReqBodyType = "formData",
                BodyType = "json",
            };
            return TeaModel.ToObject<UnbindTagResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>解绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于解除一个或多个设备与指定标签的绑定关系，解绑后设备不再命中该标签的后续推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多支持 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多支持 <b>100</b> 个标签，单个标签长度不超过 128 个字符。</description></item>
        /// <item><description>解绑操作仅移除设备与标签的关联关系，不会删除应用维度的标签定义；如需彻底删除标签请调用 <c>RemoveTag</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UnbindTagRequest
        /// </param>
        /// 
        /// <returns>
        /// UnbindTagResponse
        /// </returns>
        public UnbindTagResponse UnbindTag(UnbindTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return UnbindTagWithOptions(request, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>解绑标签</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>用于解除一个或多个设备与指定标签的绑定关系，解绑后设备不再命中该标签的后续推送。</para>
        /// <list type="bullet">
        /// <item><description><b>国际地域重要约束</b>：<c>KeyType</c> 当前<b>仅支持 <c>DEVICE</c></b>；传入 <c>ACCOUNT</c> 将返回 <c>InvalidKeyType.Format</c>，传入 <c>ALIAS</c> 将返回 <c>RegionUnsupported</c>。</description></item>
        /// <item><description>单次请求 <c>ClientKey</c> 最多支持 <b>1,000</b> 个设备 ID，<c>TagName</c> 最多支持 <b>100</b> 个标签，单个标签长度不超过 128 个字符。</description></item>
        /// <item><description>解绑操作仅移除设备与标签的关联关系，不会删除应用维度的标签定义；如需彻底删除标签请调用 <c>RemoveTag</c>。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// UnbindTagRequest
        /// </param>
        /// 
        /// <returns>
        /// UnbindTagResponse
        /// </returns>
        public async Task<UnbindTagResponse> UnbindTagAsync(UnbindTagRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            return await UnbindTagWithOptionsAsync(request, runtime);
        }

    }
}
