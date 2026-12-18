// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class PaiDashboardImportMountInput : TeaModel {
        /// <summary>
        /// <para>This parameter is mutually exclusive with Uri.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-example</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <para>This parameter applies only to DataSourceId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("DataSourceVersion")]
        [Validation(Required=false)]
        public string DataSourceVersion { get; set; }

        /// <summary>
        /// <para>The 12-character lowercase hexadecimal string. This parameter is optional. Use a new identifier when you change the source, version, subdirectory, or role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4e5f6</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>This parameter applies only to OSS dataset IDs or oss:// inline mount addresses. Specify an authorized role within the same account. This parameter is required if the workspace policy requires you to specify a role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:role/oss-readonly</para>
        /// </summary>
        [NameInMap("RoleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>This parameter applies only to DataSourceId. If this parameter is omitted, the entire dataset directory is mounted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>experiments/2026</para>
        /// </summary>
        [NameInMap("SourceSubPath")]
        [Validation(Required=false)]
        public string SourceSubPath { get; set; }

        /// <summary>
        /// <para>This parameter is mutually exclusive with DataSourceId. Supported URI schemes include nas://, oss://, cpfs://, and bmcpfs://. Include the directory in the URI. Do not include keys, signatures, or query parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket.oss-cn-hangzhou-internal.aliyuncs.com/logs/</para>
        /// </summary>
        [NameInMap("Uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
