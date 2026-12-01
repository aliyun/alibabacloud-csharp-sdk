// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BMed20261201.Models
{
    public class OpenServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>自助开通实际交付业务凭据时与 secretKey 一起返回，用于签名调用已授权的医疗业务接口。</para>
        /// 
        /// <b>Example:</b>
        /// <para>&lt;业务 Access Key ID&gt;</para>
        /// </summary>
        [NameInMap("accessKey")]
        [Validation(Required=false)]
        public string AccessKey { get; set; }

        /// <summary>
        /// <para>关联本次开通申请的订单 ID，存在时返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000000000000001</para>
        /// </summary>
        [NameInMap("orderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>自助开通实际交付业务凭据时与 accessKey 一起返回。仅用于调用方本地签名，请妥善保管。</para>
        /// 
        /// <b>Example:</b>
        /// <para>&lt;业务签名密钥&gt;</para>
        /// </summary>
        [NameInMap("secretKey")]
        [Validation(Required=false)]
        public string SecretKey { get; set; }

        /// <summary>
        /// <para>服务已开通时返回的实例标识。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("spInstanceId")]
        [Validation(Required=false)]
        public string SpInstanceId { get; set; }

        /// <summary>
        /// <para>TEST_OK 表示仅验证调用成功。OPENING 表示开通处理中。ACTIVE 表示已确认开通。ALREADY_OPENED 表示此前已开通。ORDER_UNKNOWN 表示暂时无法确认开通结果。REJECTED 表示开通请求未获通过。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TEST_OK</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
