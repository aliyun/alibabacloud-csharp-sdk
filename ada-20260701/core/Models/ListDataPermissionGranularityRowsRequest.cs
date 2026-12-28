// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDataPermissionGranularityRowsRequest : TeaModel {
        /// <summary>
        /// <para>Optional. The business system user ID used to exactly filter authorization data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>emp_001</para>
        /// </summary>
        [NameInMap("CustomerUserId")]
        [Validation(Required=false)]
        public string CustomerUserId { get; set; }

        /// <summary>
        /// <para>Required. The ID of the destination permission granularity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

        /// <summary>
        /// <para>Optional. The keyword used to perform a fuzzy search by business system user ID, permission dimension value, or remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>East China</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The minimum value is 1, and the default value is 100. If the value exceeds 100, it is processed as 100. Explicitly passing 0 returns a parameter error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Do not pass this parameter for the first request. When paginating, pass the value returned from the previous page and keep the filter conditions consistent. An empty string indicates the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
