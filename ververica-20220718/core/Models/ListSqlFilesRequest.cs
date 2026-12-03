// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ListSqlFilesRequest : TeaModel {
        /// <summary>
        /// <para>The name of the query script for fuzzy matching.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-analysis</para>
        /// </summary>
        [NameInMap("fuzzySqlFileName")]
        [Validation(Required=false)]
        public string FuzzySqlFileName { get; set; }

        /// <summary>
        /// <para>The ID of the parent folder.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f47ac10b-58cc-xxxx-xxxx-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("parentId")]
        [Validation(Required=false)]
        public string ParentId { get; set; }

    }

}
