// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListTagKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tag key information.</para>
        /// </summary>
        [NameInMap("keys")]
        [Validation(Required=false)]
        public List<ListTagKeysResponseBodyKeys> Keys { get; set; }
        public class ListTagKeysResponseBodyKeys : TeaModel {
            /// <summary>
            /// <para>The tag category. Valid values: custom (custom tags) and system (system tags).</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results returned per page for the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. Use this value as the nextToken in subsequent requests. An empty string indicates that no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EzhdgqfM8RY7YIWqz_QZPmOIrdL3HEFmi7DV-h9EaY6z2P0iR2yRttsAJUpvlLne</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
