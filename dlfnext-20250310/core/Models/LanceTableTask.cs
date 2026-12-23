// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class LanceTableTask : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>regression/child</para>
        /// </summary>
        [NameInMap("branch")]
        [Validation(Required=false)]
        public string Branch { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>clg-lance-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        [NameInMap("compactEnabled")]
        [Validation(Required=false)]
        public bool? CompactEnabled { get; set; }

        /// <summary>
        /// <para>JSON object，键和值均为字符串；未配置时返回空对象 {}。</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("configVersion")]
        [Validation(Required=false)]
        public long? ConfigVersion { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("deploymentId")]
        [Validation(Required=false)]
        public string DeploymentId { get; set; }

        [NameInMap("due")]
        [Validation(Required=false)]
        public bool? Due { get; set; }

        [NameInMap("indexEnabled")]
        [Validation(Required=false)]
        public bool? IndexEnabled { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("intervalSeconds")]
        [Validation(Required=false)]
        public int? IntervalSeconds { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("namespaceName")]
        [Validation(Required=false)]
        public string NamespaceName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1704070800000</para>
        /// </summary>
        [NameInMap("nextRunAt")]
        [Validation(Required=false)]
        public long? NextRunAt { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>documents</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>oss://example-bucket/path/documents.lance</para>
        /// </summary>
        [NameInMap("tableUri")]
        [Validation(Required=false)]
        public string TableUri { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1704067200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

    }

}
