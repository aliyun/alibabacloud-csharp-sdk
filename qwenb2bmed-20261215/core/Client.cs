// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BMed20261215.Models;

namespace AlibabaCloud.SDK.QwenB2BMed20261215
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "QwenB2BMed";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwenb2bmed", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>OpenService 开通千问健康服务\n\n调用本接口为当前阿里云主账号申请开通千问健康服务。无需填写业务参数，系统会根据账号信息获取租户名称。\n\n<b>调用即提交开通申请，请确认需要开通后再调用。</b>\n\n## 1. 接口与调用准备\n\n| 项目 | 取值 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BMed</c> / <c>OpenService</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/medical/openService</c>（无 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bmed.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bmed.cn-zhangjiakou.aliyuncs.com/v1/api/medical/openService</c> |\n| 响应格式 | JSON |\n| RAM Action | <c>qwenb2bmed:OpenService</c> |\n\n本接口仅使用阿里云 OpenAPI 鉴权，无需另行计算业务签名。\n\n- 申请开通时，请使用阿里云主账号或具有 <c>qwenb2bmed:OpenService</c> 权限的 RAM 用户。服务开通在所属主账号下。自助申请不支持使用 STS 角色。\n- 服务开通前请保存订单号和首次收到的业务凭据。\n\n## 2. 请求说明\n\n发送空正文的 HTTPS POST 请求，无需传入业务请求头、查询参数或 JSON 对象。使用 ACS3 签名时，请对空字节串计算 SHA-256 摘要。\n\n阿里云 OpenAPI ACS3 鉴权头（<c>Authorization</c>、<c>x-acs-action: OpenService</c>、<c>x-acs-version: 2026-12-15</c>、<c>x-acs-date</c>、<c>x-acs-signature-nonce</c>、<c>x-acs-content-sha256</c>）由阿里云 OpenAPI SDK 或 ACS3 签名器生成。\n\n## 3. 响应与状态处理\n\n<c>ts\ninterface MedicalOpenServiceResponse {\n  status: &quot;OPENING&quot; | &quot;ACTIVE&quot; | &quot;ALREADY_OPENED&quot; | &quot;ORDER_UNKNOWN&quot; | &quot;REJECTED&quot;;\n  orderId?: string;\n  spInstanceId?: string;\n  accessKey?: string;\n  secretKey?: string;\n}\n</c>\n\n| 字段 | 类型 | 必填 | 说明 |\n| --- | --- | --- | --- |\n| <c>status</c> | string | 是 | 本次调用状态，取值与处理方式见下表。 |\n| <c>orderId</c> | string | 否 | 本次开通申请关联的订单号，按字符串保存。 |\n| <c>spInstanceId</c> | string | 否 | 服务实例标识，自助开通时可忽略。 |\n| <c>accessKey</c> | string | 否 | 满足交付条件时返回的业务接入 AK。调用本版本 OpenAPI 无需使用。 |\n| <c>secretKey</c> | string | 否 | 与 <c>accessKey</c> 配套的密钥。请妥善保管，切勿随请求传输或写入日志。 |\n\n| <c>status</c> | 含义与客户端处理建议 |\n| --- | --- |\n| <c>OPENING</c> | 申请已受理，服务尚未生效。请保存订单号及返回的凭据。 |\n| <c>ACTIVE</c> | 服务已确认开通，可按已获授权范围调用医疗业务接口。 |\n| <c>ALREADY_OPENED</c> | 当前账号此前已完成医疗服务开通。再次自助调用只返回此状态。 |\n| <c>ORDER_UNKNOWN</c> | 暂无法确认创单结果，不代表必定失败。请保留 错误响应中的业务请求号 与响应头 <c>x-acs-request-id</c> 核实后再决定是否重试。 |\n| <c>REJECTED</c> | 开通申请未获通过，请检查阿里云账号状态及可用额度。 |\n\n<b>确认开通结果</b>　收到 <c>OPENING</c> 后，请稍候并使用同一身份重新签名调用。收到 <c>ALREADY_OPENED</c> 表示已完成开通。若长时间未完成，请提供订单号及请求号联系服务支持。\n\n<b>如何保存和找回凭据</b>　首次收到 <c>accessKey</c> 和 <c>secretKey</c> 时请立即安全保存。订单尚未完成且仍在 10 分钟交付期内，可用原调用身份重新签名调用。凭据仍有效且符合交付条件时可再次获取。服务开通后，重复提交不会再次返回密钥。若已丢失，请联系服务支持处理，提供订单号及请求号即可，切勿发送密钥。\n\n## 4. 请求与响应示例\n\n### 4.1 首次自助开通\n\n向上表中的完整请求地址发送已签名的 POST 请求，请求正文留空。\n\n自助开通受理且满足凭据交付条件时，响应示例如下。\n\n<c>json\n{\n  &quot;status&quot;: &quot;OPENING&quot;,\n  &quot;orderId&quot;: &quot;2000000000000001&quot;,\n  &quot;accessKey&quot;: &quot;QWBRVhBTVBMRS1OT1QtQS1L****&quot;,\n  &quot;secretKey&quot;: &quot;RVhBTVBMRS1TRUNSRVQtRE8tTk9ULVVTRS0wMDA****&quot;\n}\n</c>\n\n医疗服务已开通后再次自助申请，响应如下。\n\n<c>json\n{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}\n</c>\n\n### 4.2 Python 3 开通示例\n\n<b>运行脚本会提交开通申请。</b> 请先确认当前账号和服务，再设置环境变量 <c>POP_ACCESS_KEY_ID</c>、<c>POP_ACCESS_KEY_SECRET</c>。\n\n脚本适用于 Linux 或 macOS。请将 <c>CREDENTIAL_DIR</c> 设为仅自己可访问的本地目录，放在代码仓库之外。脚本使用随机文件名保存收到的凭据，仅当前用户可读写。请及时转存至密钥管理服务，并妥善清理临时文件。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets\n\ndef sha(data):\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret, value):\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bmed.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/medical/openService&quot;\nimport tempfile\nprivate_dir = os.environ[&quot;CREDENTIAL_DIR&quot;]\nif not os.path.isdir(private_dir) or os.stat(private_dir).st_mode &amp; 0o077:\n    raise ValueError(&quot;请将 CREDENTIAL_DIR 设为仅自己可访问的目录&quot;)\n\npayload = b&quot;&quot;\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;Host&quot;: host,\n    &quot;Content-Type&quot;: &quot;application/json&quot;,\n    &quot;Accept&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;OpenService&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nsigned_items = sorted(\n    (k.lower(), v.strip())\n    for k, v in headers.items()\n    if k.lower() in (&quot;host&quot;, &quot;content-type&quot;) or k.lower().startswith(&quot;x-acs-&quot;)\n)\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + v + &quot;\\n&quot; for k, v in signed_items)\nsigned_headers = &quot;;&quot;.join(k for k, _ in signed_items)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_signature = mac(\n    os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;],\n    &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)),\n)\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_signature\n)\n\nconnection = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    connection.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    response = connection.getresponse()\n    print(&quot;HTTP&quot;, response.status, &quot;POP RequestId:&quot;, response.getheader(&quot;x-acs-request-id&quot;))\n    result = json.loads(response.read())\n    if result.get(&quot;accessKey&quot;) and result.get(&quot;secretKey&quot;):\n        with tempfile.NamedTemporaryFile(mode=&quot;w&quot;, encoding=&quot;utf-8&quot;, dir=private_dir,\n                                         prefix=&quot;qwenb2bmed-&quot;, suffix=&quot;.json&quot;, delete=False) as store:\n            json.dump({k: result[k] for k in (&quot;accessKey&quot;, &quot;secretKey&quot;)}, store)\n        print(&quot;凭据已保存至&quot;, store.name)\n    print(&quot;状态&quot;, result.get(&quot;status&quot;), &quot;订单号&quot;, result.get(&quot;orderId&quot;),\n          &quot;错误码&quot;, (result.get(&quot;error&quot;) or {}).get(&quot;code&quot;) or result.get(&quot;Code&quot;))\nfinally:\n    connection.close()\n</c>\n\n## 5. 错误处理\n\n排查问题时请同时记录 <c>error.request_id</c> 和响应头 <c>x-acs-request-id</c>。\n\n| HTTP | 错误码 | 原因与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | 请检查请求方法与地址，移除业务参数并将请求正文留空。 |\n| 401 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 请使用上表的完整请求地址。若仍然失败，请提供请求号联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 服务暂时不可用，请稍后重试。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 自助申请时请使用阿里云主账号或获授权的 RAM 用户，核对 <c>qwenb2bmed:OpenService</c> 权限。STS 角色不能自助申请开通。 |\n| 409 | <c>CREDENTIAL_TRANSITION_LIMIT</c> / <c>CREDENTIAL_SECRET_UNAVAILABLE</c> | 暂时无法发放业务凭据，请联系服务支持。 |\n| 409 | <c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> | 当前账号已有关联记录，请联系服务支持核对开通信息。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 请核对订单所属账号，必要时提供订单号联系服务支持。 |\n| 409 | <c>NANTIANMEN_ORDER_MISMATCH</c> | 订单信息不匹配。请保留请求号和订单号，联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或达到并发保护上限，请稍后退避重试。 |</h1>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenServiceWithOptions(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-15",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medical/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>OpenService 开通千问健康服务\n\n调用本接口为当前阿里云主账号申请开通千问健康服务。无需填写业务参数，系统会根据账号信息获取租户名称。\n\n<b>调用即提交开通申请，请确认需要开通后再调用。</b>\n\n## 1. 接口与调用准备\n\n| 项目 | 取值 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BMed</c> / <c>OpenService</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/medical/openService</c>（无 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bmed.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bmed.cn-zhangjiakou.aliyuncs.com/v1/api/medical/openService</c> |\n| 响应格式 | JSON |\n| RAM Action | <c>qwenb2bmed:OpenService</c> |\n\n本接口仅使用阿里云 OpenAPI 鉴权，无需另行计算业务签名。\n\n- 申请开通时，请使用阿里云主账号或具有 <c>qwenb2bmed:OpenService</c> 权限的 RAM 用户。服务开通在所属主账号下。自助申请不支持使用 STS 角色。\n- 服务开通前请保存订单号和首次收到的业务凭据。\n\n## 2. 请求说明\n\n发送空正文的 HTTPS POST 请求，无需传入业务请求头、查询参数或 JSON 对象。使用 ACS3 签名时，请对空字节串计算 SHA-256 摘要。\n\n阿里云 OpenAPI ACS3 鉴权头（<c>Authorization</c>、<c>x-acs-action: OpenService</c>、<c>x-acs-version: 2026-12-15</c>、<c>x-acs-date</c>、<c>x-acs-signature-nonce</c>、<c>x-acs-content-sha256</c>）由阿里云 OpenAPI SDK 或 ACS3 签名器生成。\n\n## 3. 响应与状态处理\n\n<c>ts\ninterface MedicalOpenServiceResponse {\n  status: &quot;OPENING&quot; | &quot;ACTIVE&quot; | &quot;ALREADY_OPENED&quot; | &quot;ORDER_UNKNOWN&quot; | &quot;REJECTED&quot;;\n  orderId?: string;\n  spInstanceId?: string;\n  accessKey?: string;\n  secretKey?: string;\n}\n</c>\n\n| 字段 | 类型 | 必填 | 说明 |\n| --- | --- | --- | --- |\n| <c>status</c> | string | 是 | 本次调用状态，取值与处理方式见下表。 |\n| <c>orderId</c> | string | 否 | 本次开通申请关联的订单号，按字符串保存。 |\n| <c>spInstanceId</c> | string | 否 | 服务实例标识，自助开通时可忽略。 |\n| <c>accessKey</c> | string | 否 | 满足交付条件时返回的业务接入 AK。调用本版本 OpenAPI 无需使用。 |\n| <c>secretKey</c> | string | 否 | 与 <c>accessKey</c> 配套的密钥。请妥善保管，切勿随请求传输或写入日志。 |\n\n| <c>status</c> | 含义与客户端处理建议 |\n| --- | --- |\n| <c>OPENING</c> | 申请已受理，服务尚未生效。请保存订单号及返回的凭据。 |\n| <c>ACTIVE</c> | 服务已确认开通，可按已获授权范围调用医疗业务接口。 |\n| <c>ALREADY_OPENED</c> | 当前账号此前已完成医疗服务开通。再次自助调用只返回此状态。 |\n| <c>ORDER_UNKNOWN</c> | 暂无法确认创单结果，不代表必定失败。请保留 错误响应中的业务请求号 与响应头 <c>x-acs-request-id</c> 核实后再决定是否重试。 |\n| <c>REJECTED</c> | 开通申请未获通过，请检查阿里云账号状态及可用额度。 |\n\n<b>确认开通结果</b>　收到 <c>OPENING</c> 后，请稍候并使用同一身份重新签名调用。收到 <c>ALREADY_OPENED</c> 表示已完成开通。若长时间未完成，请提供订单号及请求号联系服务支持。\n\n<b>如何保存和找回凭据</b>　首次收到 <c>accessKey</c> 和 <c>secretKey</c> 时请立即安全保存。订单尚未完成且仍在 10 分钟交付期内，可用原调用身份重新签名调用。凭据仍有效且符合交付条件时可再次获取。服务开通后，重复提交不会再次返回密钥。若已丢失，请联系服务支持处理，提供订单号及请求号即可，切勿发送密钥。\n\n## 4. 请求与响应示例\n\n### 4.1 首次自助开通\n\n向上表中的完整请求地址发送已签名的 POST 请求，请求正文留空。\n\n自助开通受理且满足凭据交付条件时，响应示例如下。\n\n<c>json\n{\n  &quot;status&quot;: &quot;OPENING&quot;,\n  &quot;orderId&quot;: &quot;2000000000000001&quot;,\n  &quot;accessKey&quot;: &quot;QWBRVhBTVBMRS1OT1QtQS1L****&quot;,\n  &quot;secretKey&quot;: &quot;RVhBTVBMRS1TRUNSRVQtRE8tTk9ULVVTRS0wMDA****&quot;\n}\n</c>\n\n医疗服务已开通后再次自助申请，响应如下。\n\n<c>json\n{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}\n</c>\n\n### 4.2 Python 3 开通示例\n\n<b>运行脚本会提交开通申请。</b> 请先确认当前账号和服务，再设置环境变量 <c>POP_ACCESS_KEY_ID</c>、<c>POP_ACCESS_KEY_SECRET</c>。\n\n脚本适用于 Linux 或 macOS。请将 <c>CREDENTIAL_DIR</c> 设为仅自己可访问的本地目录，放在代码仓库之外。脚本使用随机文件名保存收到的凭据，仅当前用户可读写。请及时转存至密钥管理服务，并妥善清理临时文件。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets\n\ndef sha(data):\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret, value):\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bmed.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/medical/openService&quot;\nimport tempfile\nprivate_dir = os.environ[&quot;CREDENTIAL_DIR&quot;]\nif not os.path.isdir(private_dir) or os.stat(private_dir).st_mode &amp; 0o077:\n    raise ValueError(&quot;请将 CREDENTIAL_DIR 设为仅自己可访问的目录&quot;)\n\npayload = b&quot;&quot;\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;Host&quot;: host,\n    &quot;Content-Type&quot;: &quot;application/json&quot;,\n    &quot;Accept&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;OpenService&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nsigned_items = sorted(\n    (k.lower(), v.strip())\n    for k, v in headers.items()\n    if k.lower() in (&quot;host&quot;, &quot;content-type&quot;) or k.lower().startswith(&quot;x-acs-&quot;)\n)\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + v + &quot;\\n&quot; for k, v in signed_items)\nsigned_headers = &quot;;&quot;.join(k for k, _ in signed_items)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_signature = mac(\n    os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;],\n    &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)),\n)\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_signature\n)\n\nconnection = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    connection.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    response = connection.getresponse()\n    print(&quot;HTTP&quot;, response.status, &quot;POP RequestId:&quot;, response.getheader(&quot;x-acs-request-id&quot;))\n    result = json.loads(response.read())\n    if result.get(&quot;accessKey&quot;) and result.get(&quot;secretKey&quot;):\n        with tempfile.NamedTemporaryFile(mode=&quot;w&quot;, encoding=&quot;utf-8&quot;, dir=private_dir,\n                                         prefix=&quot;qwenb2bmed-&quot;, suffix=&quot;.json&quot;, delete=False) as store:\n            json.dump({k: result[k] for k in (&quot;accessKey&quot;, &quot;secretKey&quot;)}, store)\n        print(&quot;凭据已保存至&quot;, store.name)\n    print(&quot;状态&quot;, result.get(&quot;status&quot;), &quot;订单号&quot;, result.get(&quot;orderId&quot;),\n          &quot;错误码&quot;, (result.get(&quot;error&quot;) or {}).get(&quot;code&quot;) or result.get(&quot;Code&quot;))\nfinally:\n    connection.close()\n</c>\n\n## 5. 错误处理\n\n排查问题时请同时记录 <c>error.request_id</c> 和响应头 <c>x-acs-request-id</c>。\n\n| HTTP | 错误码 | 原因与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | 请检查请求方法与地址，移除业务参数并将请求正文留空。 |\n| 401 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 请使用上表的完整请求地址。若仍然失败，请提供请求号联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 服务暂时不可用，请稍后重试。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 自助申请时请使用阿里云主账号或获授权的 RAM 用户，核对 <c>qwenb2bmed:OpenService</c> 权限。STS 角色不能自助申请开通。 |\n| 409 | <c>CREDENTIAL_TRANSITION_LIMIT</c> / <c>CREDENTIAL_SECRET_UNAVAILABLE</c> | 暂时无法发放业务凭据，请联系服务支持。 |\n| 409 | <c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> | 当前账号已有关联记录，请联系服务支持核对开通信息。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 请核对订单所属账号，必要时提供订单号联系服务支持。 |\n| 409 | <c>NANTIANMEN_ORDER_MISMATCH</c> | 订单信息不匹配。请保留请求号和订单号，联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或达到并发保护上限，请稍后退避重试。 |</h1>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceWithOptionsAsync(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-15",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medical/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>OpenService 开通千问健康服务\n\n调用本接口为当前阿里云主账号申请开通千问健康服务。无需填写业务参数，系统会根据账号信息获取租户名称。\n\n<b>调用即提交开通申请，请确认需要开通后再调用。</b>\n\n## 1. 接口与调用准备\n\n| 项目 | 取值 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BMed</c> / <c>OpenService</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/medical/openService</c>（无 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bmed.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bmed.cn-zhangjiakou.aliyuncs.com/v1/api/medical/openService</c> |\n| 响应格式 | JSON |\n| RAM Action | <c>qwenb2bmed:OpenService</c> |\n\n本接口仅使用阿里云 OpenAPI 鉴权，无需另行计算业务签名。\n\n- 申请开通时，请使用阿里云主账号或具有 <c>qwenb2bmed:OpenService</c> 权限的 RAM 用户。服务开通在所属主账号下。自助申请不支持使用 STS 角色。\n- 服务开通前请保存订单号和首次收到的业务凭据。\n\n## 2. 请求说明\n\n发送空正文的 HTTPS POST 请求，无需传入业务请求头、查询参数或 JSON 对象。使用 ACS3 签名时，请对空字节串计算 SHA-256 摘要。\n\n阿里云 OpenAPI ACS3 鉴权头（<c>Authorization</c>、<c>x-acs-action: OpenService</c>、<c>x-acs-version: 2026-12-15</c>、<c>x-acs-date</c>、<c>x-acs-signature-nonce</c>、<c>x-acs-content-sha256</c>）由阿里云 OpenAPI SDK 或 ACS3 签名器生成。\n\n## 3. 响应与状态处理\n\n<c>ts\ninterface MedicalOpenServiceResponse {\n  status: &quot;OPENING&quot; | &quot;ACTIVE&quot; | &quot;ALREADY_OPENED&quot; | &quot;ORDER_UNKNOWN&quot; | &quot;REJECTED&quot;;\n  orderId?: string;\n  spInstanceId?: string;\n  accessKey?: string;\n  secretKey?: string;\n}\n</c>\n\n| 字段 | 类型 | 必填 | 说明 |\n| --- | --- | --- | --- |\n| <c>status</c> | string | 是 | 本次调用状态，取值与处理方式见下表。 |\n| <c>orderId</c> | string | 否 | 本次开通申请关联的订单号，按字符串保存。 |\n| <c>spInstanceId</c> | string | 否 | 服务实例标识，自助开通时可忽略。 |\n| <c>accessKey</c> | string | 否 | 满足交付条件时返回的业务接入 AK。调用本版本 OpenAPI 无需使用。 |\n| <c>secretKey</c> | string | 否 | 与 <c>accessKey</c> 配套的密钥。请妥善保管，切勿随请求传输或写入日志。 |\n\n| <c>status</c> | 含义与客户端处理建议 |\n| --- | --- |\n| <c>OPENING</c> | 申请已受理，服务尚未生效。请保存订单号及返回的凭据。 |\n| <c>ACTIVE</c> | 服务已确认开通，可按已获授权范围调用医疗业务接口。 |\n| <c>ALREADY_OPENED</c> | 当前账号此前已完成医疗服务开通。再次自助调用只返回此状态。 |\n| <c>ORDER_UNKNOWN</c> | 暂无法确认创单结果，不代表必定失败。请保留 错误响应中的业务请求号 与响应头 <c>x-acs-request-id</c> 核实后再决定是否重试。 |\n| <c>REJECTED</c> | 开通申请未获通过，请检查阿里云账号状态及可用额度。 |\n\n<b>确认开通结果</b>　收到 <c>OPENING</c> 后，请稍候并使用同一身份重新签名调用。收到 <c>ALREADY_OPENED</c> 表示已完成开通。若长时间未完成，请提供订单号及请求号联系服务支持。\n\n<b>如何保存和找回凭据</b>　首次收到 <c>accessKey</c> 和 <c>secretKey</c> 时请立即安全保存。订单尚未完成且仍在 10 分钟交付期内，可用原调用身份重新签名调用。凭据仍有效且符合交付条件时可再次获取。服务开通后，重复提交不会再次返回密钥。若已丢失，请联系服务支持处理，提供订单号及请求号即可，切勿发送密钥。\n\n## 4. 请求与响应示例\n\n### 4.1 首次自助开通\n\n向上表中的完整请求地址发送已签名的 POST 请求，请求正文留空。\n\n自助开通受理且满足凭据交付条件时，响应示例如下。\n\n<c>json\n{\n  &quot;status&quot;: &quot;OPENING&quot;,\n  &quot;orderId&quot;: &quot;2000000000000001&quot;,\n  &quot;accessKey&quot;: &quot;QWBRVhBTVBMRS1OT1QtQS1L****&quot;,\n  &quot;secretKey&quot;: &quot;RVhBTVBMRS1TRUNSRVQtRE8tTk9ULVVTRS0wMDA****&quot;\n}\n</c>\n\n医疗服务已开通后再次自助申请，响应如下。\n\n<c>json\n{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}\n</c>\n\n### 4.2 Python 3 开通示例\n\n<b>运行脚本会提交开通申请。</b> 请先确认当前账号和服务，再设置环境变量 <c>POP_ACCESS_KEY_ID</c>、<c>POP_ACCESS_KEY_SECRET</c>。\n\n脚本适用于 Linux 或 macOS。请将 <c>CREDENTIAL_DIR</c> 设为仅自己可访问的本地目录，放在代码仓库之外。脚本使用随机文件名保存收到的凭据，仅当前用户可读写。请及时转存至密钥管理服务，并妥善清理临时文件。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets\n\ndef sha(data):\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret, value):\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bmed.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/medical/openService&quot;\nimport tempfile\nprivate_dir = os.environ[&quot;CREDENTIAL_DIR&quot;]\nif not os.path.isdir(private_dir) or os.stat(private_dir).st_mode &amp; 0o077:\n    raise ValueError(&quot;请将 CREDENTIAL_DIR 设为仅自己可访问的目录&quot;)\n\npayload = b&quot;&quot;\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;Host&quot;: host,\n    &quot;Content-Type&quot;: &quot;application/json&quot;,\n    &quot;Accept&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;OpenService&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nsigned_items = sorted(\n    (k.lower(), v.strip())\n    for k, v in headers.items()\n    if k.lower() in (&quot;host&quot;, &quot;content-type&quot;) or k.lower().startswith(&quot;x-acs-&quot;)\n)\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + v + &quot;\\n&quot; for k, v in signed_items)\nsigned_headers = &quot;;&quot;.join(k for k, _ in signed_items)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_signature = mac(\n    os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;],\n    &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)),\n)\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_signature\n)\n\nconnection = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    connection.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    response = connection.getresponse()\n    print(&quot;HTTP&quot;, response.status, &quot;POP RequestId:&quot;, response.getheader(&quot;x-acs-request-id&quot;))\n    result = json.loads(response.read())\n    if result.get(&quot;accessKey&quot;) and result.get(&quot;secretKey&quot;):\n        with tempfile.NamedTemporaryFile(mode=&quot;w&quot;, encoding=&quot;utf-8&quot;, dir=private_dir,\n                                         prefix=&quot;qwenb2bmed-&quot;, suffix=&quot;.json&quot;, delete=False) as store:\n            json.dump({k: result[k] for k in (&quot;accessKey&quot;, &quot;secretKey&quot;)}, store)\n        print(&quot;凭据已保存至&quot;, store.name)\n    print(&quot;状态&quot;, result.get(&quot;status&quot;), &quot;订单号&quot;, result.get(&quot;orderId&quot;),\n          &quot;错误码&quot;, (result.get(&quot;error&quot;) or {}).get(&quot;code&quot;) or result.get(&quot;Code&quot;))\nfinally:\n    connection.close()\n</c>\n\n## 5. 错误处理\n\n排查问题时请同时记录 <c>error.request_id</c> 和响应头 <c>x-acs-request-id</c>。\n\n| HTTP | 错误码 | 原因与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | 请检查请求方法与地址，移除业务参数并将请求正文留空。 |\n| 401 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 请使用上表的完整请求地址。若仍然失败，请提供请求号联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 服务暂时不可用，请稍后重试。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 自助申请时请使用阿里云主账号或获授权的 RAM 用户，核对 <c>qwenb2bmed:OpenService</c> 权限。STS 角色不能自助申请开通。 |\n| 409 | <c>CREDENTIAL_TRANSITION_LIMIT</c> / <c>CREDENTIAL_SECRET_UNAVAILABLE</c> | 暂时无法发放业务凭据，请联系服务支持。 |\n| 409 | <c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> | 当前账号已有关联记录，请联系服务支持核对开通信息。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 请核对订单所属账号，必要时提供订单号联系服务支持。 |\n| 409 | <c>NANTIANMEN_ORDER_MISMATCH</c> | 订单信息不匹配。请保留请求号和订单号，联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或达到并发保护上限，请稍后退避重试。 |</h1>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenService(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return OpenServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>OpenService 开通千问健康服务\n\n调用本接口为当前阿里云主账号申请开通千问健康服务。无需填写业务参数，系统会根据账号信息获取租户名称。\n\n<b>调用即提交开通申请，请确认需要开通后再调用。</b>\n\n## 1. 接口与调用准备\n\n| 项目 | 取值 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BMed</c> / <c>OpenService</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/medical/openService</c>（无 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bmed.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bmed.cn-zhangjiakou.aliyuncs.com/v1/api/medical/openService</c> |\n| 响应格式 | JSON |\n| RAM Action | <c>qwenb2bmed:OpenService</c> |\n\n本接口仅使用阿里云 OpenAPI 鉴权，无需另行计算业务签名。\n\n- 申请开通时，请使用阿里云主账号或具有 <c>qwenb2bmed:OpenService</c> 权限的 RAM 用户。服务开通在所属主账号下。自助申请不支持使用 STS 角色。\n- 服务开通前请保存订单号和首次收到的业务凭据。\n\n## 2. 请求说明\n\n发送空正文的 HTTPS POST 请求，无需传入业务请求头、查询参数或 JSON 对象。使用 ACS3 签名时，请对空字节串计算 SHA-256 摘要。\n\n阿里云 OpenAPI ACS3 鉴权头（<c>Authorization</c>、<c>x-acs-action: OpenService</c>、<c>x-acs-version: 2026-12-15</c>、<c>x-acs-date</c>、<c>x-acs-signature-nonce</c>、<c>x-acs-content-sha256</c>）由阿里云 OpenAPI SDK 或 ACS3 签名器生成。\n\n## 3. 响应与状态处理\n\n<c>ts\ninterface MedicalOpenServiceResponse {\n  status: &quot;OPENING&quot; | &quot;ACTIVE&quot; | &quot;ALREADY_OPENED&quot; | &quot;ORDER_UNKNOWN&quot; | &quot;REJECTED&quot;;\n  orderId?: string;\n  spInstanceId?: string;\n  accessKey?: string;\n  secretKey?: string;\n}\n</c>\n\n| 字段 | 类型 | 必填 | 说明 |\n| --- | --- | --- | --- |\n| <c>status</c> | string | 是 | 本次调用状态，取值与处理方式见下表。 |\n| <c>orderId</c> | string | 否 | 本次开通申请关联的订单号，按字符串保存。 |\n| <c>spInstanceId</c> | string | 否 | 服务实例标识，自助开通时可忽略。 |\n| <c>accessKey</c> | string | 否 | 满足交付条件时返回的业务接入 AK。调用本版本 OpenAPI 无需使用。 |\n| <c>secretKey</c> | string | 否 | 与 <c>accessKey</c> 配套的密钥。请妥善保管，切勿随请求传输或写入日志。 |\n\n| <c>status</c> | 含义与客户端处理建议 |\n| --- | --- |\n| <c>OPENING</c> | 申请已受理，服务尚未生效。请保存订单号及返回的凭据。 |\n| <c>ACTIVE</c> | 服务已确认开通，可按已获授权范围调用医疗业务接口。 |\n| <c>ALREADY_OPENED</c> | 当前账号此前已完成医疗服务开通。再次自助调用只返回此状态。 |\n| <c>ORDER_UNKNOWN</c> | 暂无法确认创单结果，不代表必定失败。请保留 错误响应中的业务请求号 与响应头 <c>x-acs-request-id</c> 核实后再决定是否重试。 |\n| <c>REJECTED</c> | 开通申请未获通过，请检查阿里云账号状态及可用额度。 |\n\n<b>确认开通结果</b>　收到 <c>OPENING</c> 后，请稍候并使用同一身份重新签名调用。收到 <c>ALREADY_OPENED</c> 表示已完成开通。若长时间未完成，请提供订单号及请求号联系服务支持。\n\n<b>如何保存和找回凭据</b>　首次收到 <c>accessKey</c> 和 <c>secretKey</c> 时请立即安全保存。订单尚未完成且仍在 10 分钟交付期内，可用原调用身份重新签名调用。凭据仍有效且符合交付条件时可再次获取。服务开通后，重复提交不会再次返回密钥。若已丢失，请联系服务支持处理，提供订单号及请求号即可，切勿发送密钥。\n\n## 4. 请求与响应示例\n\n### 4.1 首次自助开通\n\n向上表中的完整请求地址发送已签名的 POST 请求，请求正文留空。\n\n自助开通受理且满足凭据交付条件时，响应示例如下。\n\n<c>json\n{\n  &quot;status&quot;: &quot;OPENING&quot;,\n  &quot;orderId&quot;: &quot;2000000000000001&quot;,\n  &quot;accessKey&quot;: &quot;QWBRVhBTVBMRS1OT1QtQS1L****&quot;,\n  &quot;secretKey&quot;: &quot;RVhBTVBMRS1TRUNSRVQtRE8tTk9ULVVTRS0wMDA****&quot;\n}\n</c>\n\n医疗服务已开通后再次自助申请，响应如下。\n\n<c>json\n{&quot;status&quot;:&quot;ALREADY_OPENED&quot;}\n</c>\n\n### 4.2 Python 3 开通示例\n\n<b>运行脚本会提交开通申请。</b> 请先确认当前账号和服务，再设置环境变量 <c>POP_ACCESS_KEY_ID</c>、<c>POP_ACCESS_KEY_SECRET</c>。\n\n脚本适用于 Linux 或 macOS。请将 <c>CREDENTIAL_DIR</c> 设为仅自己可访问的本地目录，放在代码仓库之外。脚本使用随机文件名保存收到的凭据，仅当前用户可读写。请及时转存至密钥管理服务，并妥善清理临时文件。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets\n\ndef sha(data):\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret, value):\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bmed.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/medical/openService&quot;\nimport tempfile\nprivate_dir = os.environ[&quot;CREDENTIAL_DIR&quot;]\nif not os.path.isdir(private_dir) or os.stat(private_dir).st_mode &amp; 0o077:\n    raise ValueError(&quot;请将 CREDENTIAL_DIR 设为仅自己可访问的目录&quot;)\n\npayload = b&quot;&quot;\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;Host&quot;: host,\n    &quot;Content-Type&quot;: &quot;application/json&quot;,\n    &quot;Accept&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;OpenService&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nsigned_items = sorted(\n    (k.lower(), v.strip())\n    for k, v in headers.items()\n    if k.lower() in (&quot;host&quot;, &quot;content-type&quot;) or k.lower().startswith(&quot;x-acs-&quot;)\n)\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + v + &quot;\\n&quot; for k, v in signed_items)\nsigned_headers = &quot;;&quot;.join(k for k, _ in signed_items)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_signature = mac(\n    os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;],\n    &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)),\n)\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_signature\n)\n\nconnection = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    connection.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    response = connection.getresponse()\n    print(&quot;HTTP&quot;, response.status, &quot;POP RequestId:&quot;, response.getheader(&quot;x-acs-request-id&quot;))\n    result = json.loads(response.read())\n    if result.get(&quot;accessKey&quot;) and result.get(&quot;secretKey&quot;):\n        with tempfile.NamedTemporaryFile(mode=&quot;w&quot;, encoding=&quot;utf-8&quot;, dir=private_dir,\n                                         prefix=&quot;qwenb2bmed-&quot;, suffix=&quot;.json&quot;, delete=False) as store:\n            json.dump({k: result[k] for k in (&quot;accessKey&quot;, &quot;secretKey&quot;)}, store)\n        print(&quot;凭据已保存至&quot;, store.name)\n    print(&quot;状态&quot;, result.get(&quot;status&quot;), &quot;订单号&quot;, result.get(&quot;orderId&quot;),\n          &quot;错误码&quot;, (result.get(&quot;error&quot;) or {}).get(&quot;code&quot;) or result.get(&quot;Code&quot;))\nfinally:\n    connection.close()\n</c>\n\n## 5. 错误处理\n\n排查问题时请同时记录 <c>error.request_id</c> 和响应头 <c>x-acs-request-id</c>。\n\n| HTTP | 错误码 | 原因与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | 请检查请求方法与地址，移除业务参数并将请求正文留空。 |\n| 401 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 请使用上表的完整请求地址。若仍然失败，请提供请求号联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 服务暂时不可用，请稍后重试。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 自助申请时请使用阿里云主账号或获授权的 RAM 用户，核对 <c>qwenb2bmed:OpenService</c> 权限。STS 角色不能自助申请开通。 |\n| 409 | <c>CREDENTIAL_TRANSITION_LIMIT</c> / <c>CREDENTIAL_SECRET_UNAVAILABLE</c> | 暂时无法发放业务凭据，请联系服务支持。 |\n| 409 | <c>NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> | 当前账号已有关联记录，请联系服务支持核对开通信息。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 请核对订单所属账号，必要时提供订单号联系服务支持。 |\n| 409 | <c>NANTIANMEN_ORDER_MISMATCH</c> | 订单信息不匹配。请保留请求号和订单号，联系服务支持。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或达到并发保护上限，请稍后退避重试。 |</h1>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceAsync(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await OpenServiceWithOptionsAsync(request, headers, runtime);
        }

    }
}
