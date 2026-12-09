// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Bailian20231229.Models
{
    public class ListIndicesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the knowledge base, which is the <c>Data.Id</c> value returned by the CreateIndex operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>otoru9xxxx</para>
        /// </summary>
        [NameInMap("IndexId")]
        [Validation(Required=false)]
        public string IndexId { get; set; }

        /// <summary>
        /// <para>The name of the knowledge base. You can search for a knowledge base by name. The name must be 1 to 20 characters in length and can contain Unicode letters, including English letters, Chinese characters, and digits. It can also contain colons (:), underscores (_), periods (.), and hyphens (-).</para>
        /// <para>Default value: empty. An empty value indicates that all knowledge bases in the specified workspace are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idx_status_score</para>
        /// </summary>
        [NameInMap("IndexName")]
        [Validation(Required=false)]
        public string IndexName { get; set; }

        /// <summary>
        /// <para>The page number to query. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public string PageNumber { get; set; }

        /// <summary>
        /// <para>The number of knowledge bases to return on each page in a paged query. There is no maximum limit for paging.
        /// Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

    }

}
