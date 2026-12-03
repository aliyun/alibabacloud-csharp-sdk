// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DataDiffsValue : TeaModel {
        /// <summary>
        /// <para>The file path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql/my_job.sql</para>
        /// </summary>
        [NameInMap("path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        /// <summary>
        /// <para>The diff content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>@@ -1 +1 @@
        /// -SELECT * FROM source_table
        /// +SELECT id, name FROM source_table</para>
        /// </summary>
        [NameInMap("diff")]
        [Validation(Required=false)]
        public string Diff { get; set; }

        /// <summary>
        /// <para>The original content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT * FROM source_table</para>
        /// </summary>
        [NameInMap("originalContent")]
        [Validation(Required=false)]
        public string OriginalContent { get; set; }

        /// <summary>
        /// <para>The changed content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT id, name FROM source_table</para>
        /// </summary>
        [NameInMap("changedContent")]
        [Validation(Required=false)]
        public string ChangedContent { get; set; }

    }

}
