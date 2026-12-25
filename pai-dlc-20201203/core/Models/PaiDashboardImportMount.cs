// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class PaiDashboardImportMount : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>d-example</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>nas</para>
        /// </summary>
        [NameInMap("DataSourceType")]
        [Validation(Required=false)]
        public string DataSourceType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("DataSourceVersion")]
        [Validation(Required=false)]
        public string DataSourceVersion { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>a1b2c3d4e5f6</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>/mnt/imports/a1b2c3d4e5f6</para>
        /// </summary>
        [NameInMap("MountPath")]
        [Validation(Required=false)]
        public string MountPath { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:role/oss-readonly</para>
        /// </summary>
        [NameInMap("RoleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>experiments/2026</para>
        /// </summary>
        [NameInMap("SourceSubPath")]
        [Validation(Required=false)]
        public string SourceSubPath { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>oss://example-bucket.oss-cn-hangzhou-internal.aliyuncs.com/logs/</para>
        /// </summary>
        [NameInMap("Uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
