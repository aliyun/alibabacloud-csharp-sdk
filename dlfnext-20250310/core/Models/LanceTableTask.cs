// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class LanceTableTask : TeaModel {
        /// <summary>
        /// <para>The Lance branch name. It is empty for the main branch.</para>
        /// 
        /// <b>Example:</b>
        /// <para>regression/child</para>
        /// </summary>
        [NameInMap("branch")]
        [Validation(Required=false)]
        public string Branch { get; set; }

        /// <summary>
        /// <para>LANCE catalog ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-lance-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>Specifies whether periodic small file compaction is enabled.</para>
        /// </summary>
        [NameInMap("compactEnabled")]
        [Validation(Required=false)]
        public bool? CompactEnabled { get; set; }

        /// <summary>
        /// <para>The JSON object where both keys and values are strings. An empty object {} is returned when not configured.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <para>The configuration version. This value must be passed when updating or deleting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("configVersion")]
        [Validation(Required=false)]
        public long? ConfigVersion { get; set; }

        /// <summary>
        /// <para>The Morax job deployment ID. It is empty when the job has not been submitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("deploymentId")]
        [Validation(Required=false)]
        public string DeploymentId { get; set; }

        /// <summary>
        /// <para>Specifies whether the nextRunAt time has been reached based on the current database time. This does not indicate that the job has started.</para>
        /// </summary>
        [NameInMap("due")]
        [Validation(Required=false)]
        public bool? Due { get; set; }

        /// <summary>
        /// <para>Specifies whether periodic index building is enabled.</para>
        /// </summary>
        [NameInMap("indexEnabled")]
        [Validation(Required=false)]
        public bool? IndexEnabled { get; set; }

        /// <summary>
        /// <para>The maintenance interval in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("intervalSeconds")]
        [Validation(Required=false)]
        public int? IntervalSeconds { get; set; }

        /// <summary>
        /// <para>The Lance namespace. It is case-sensitive and can be up to 2,048 characters in length. An empty string indicates the root namespace. Multiple levels are separated by $.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("namespaceName")]
        [Validation(Required=false)]
        public string NamespaceName { get; set; }

        /// <summary>
        /// <para>The next allowed scheduling time in Unix epoch milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1704070800000</para>
        /// </summary>
        [NameInMap("nextRunAt")]
        [Validation(Required=false)]
        public long? NextRunAt { get; set; }

        /// <summary>
        /// <para>The execution status. SUSPEND indicates idle, and RUNNING indicates that the job is being submitted or tracked.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The Lance table name. It is case-sensitive and can be up to 2,048 characters in length, excluding the .lance suffix.</para>
        /// 
        /// <b>Example:</b>
        /// <para>documents</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <para>The OSS URI of the Lance dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/path/documents.lance</para>
        /// </summary>
        [NameInMap("tableUri")]
        [Validation(Required=false)]
        public string TableUri { get; set; }

        /// <summary>
        /// <para>The last update time in Unix epoch milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1704067200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

    }

}
