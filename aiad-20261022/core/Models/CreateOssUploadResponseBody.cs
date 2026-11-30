// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class CreateOssUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>本次上传专用 STS 临时 AccessKeyId；不得记录到日志。</para>
        /// </summary>
        [NameInMap("AccessKeyId")]
        [Validation(Required=false)]
        public string AccessKeyId { get; set; }

        /// <summary>
        /// <para>本次上传专用 STS 临时密钥；不得持久化或记录到日志。</para>
        /// </summary>
        [NameInMap("AccessKeySecret")]
        [Validation(Required=false)]
        public string AccessKeySecret { get; set; }

        /// <summary>
        /// <para>本次上传目标 Bucket；调用方使用签发结果，不自行指定。</para>
        /// </summary>
        [NameInMap("Bucket")]
        [Validation(Required=false)]
        public string Bucket { get; set; }

        /// <summary>
        /// <para>本次上传目标 OSS Endpoint。</para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>临时上传凭证过期时间。</para>
        /// </summary>
        [NameInMap("Expiration")]
        [Validation(Required=false)]
        public string Expiration { get; set; }

        /// <summary>
        /// <para>本次上传目标对象键。</para>
        /// </summary>
        [NameInMap("ObjectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>预览临时地址，可能为空。</para>
        /// </summary>
        [NameInMap("PreviewUrl")]
        [Validation(Required=false)]
        public string PreviewUrl { get; set; }

        /// <summary>
        /// <para>临时凭证附带的区域，可能为空。</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>本次请求标识。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>本次上传专用 STS SecurityToken。</para>
        /// </summary>
        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>POP 成功响应固定为 true；由 PopResponseAdvice 在 DTO 外补充。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>上传记录业务句柄；值是服务端返回的字符串，不是自增主键。</para>
        /// </summary>
        [NameInMap("UploadRecordId")]
        [Validation(Required=false)]
        public string UploadRecordId { get; set; }

    }

}
