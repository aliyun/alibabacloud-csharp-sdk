// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class UpdateTagsResponseBody : TeaModel {
        /// <summary>
        /// <para>The reserved field for the number of entries per page. Pagination is not required for updating tags, so this field may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The reserved token for the next page. Pagination is not required for updating tags, so this field may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAASLVeIxed4466E0LVmGkzwS6hJKd9DGVGMDRM6Lu****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4A15D31E-B38B-5F7F-8DC0-1C74408875AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The response object for the tag update. The current API operation does not return the updated tag list. Use ListTags to query the tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public UpdateTagsResponseBodyTag Tag { get; set; }
        public class UpdateTagsResponseBodyTag : TeaModel {
            /// <summary>
            /// <para>The reserved field for the tag name. This field may be empty if the current update is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Reviewed</para>
            /// </summary>
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public string Tag { get; set; }

        }

    }

}
