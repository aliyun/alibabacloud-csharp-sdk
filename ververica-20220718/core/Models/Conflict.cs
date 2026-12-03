// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class Conflict : TeaModel {
        /// <summary>
        /// <para>The content of the conflict file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT id, name FROM source_table</para>
        /// </summary>
        [NameInMap("conflictContent")]
        [Validation(Required=false)]
        public string ConflictContent { get; set; }

        /// <summary>
        /// <para>The path of the conflict file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql/my_job.sql</para>
        /// </summary>
        [NameInMap("path")]
        [Validation(Required=false)]
        public string Path { get; set; }

    }

}
