// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class PaiDashboardImportMountInput : TeaModel {
        /// <summary>
        /// <para>与 Uri 二选一。</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-example</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <para>仅适用于 DataSourceId。</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("DataSourceVersion")]
        [Validation(Required=false)]
        public string DataSourceVersion { get; set; }

        /// <summary>
        /// <para>12 位小写十六进制字符串。可省略，更换来源、版本、子目录或角色时使用新标识。</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4e5f6</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>仅适用于 OSS 数据集 ID 或 oss:// 直挂地址。请指定同一账号下已授权的角色。工作空间策略要求指定角色时必填。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:role/oss-readonly</para>
        /// </summary>
        [NameInMap("RoleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>仅适用于 DataSourceId。省略时挂载整个数据集目录。</para>
        /// 
        /// <b>Example:</b>
        /// <para>experiments/2026</para>
        /// </summary>
        [NameInMap("SourceSubPath")]
        [Validation(Required=false)]
        public string SourceSubPath { get; set; }

        /// <summary>
        /// <para>与 DataSourceId 二选一。支持 nas://、oss://、cpfs:// 和 bmcpfs://。将目录写在 URI 中，勿包含密钥、签名或查询参数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket.oss-cn-hangzhou-internal.aliyuncs.com/logs/</para>
        /// </summary>
        [NameInMap("Uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
