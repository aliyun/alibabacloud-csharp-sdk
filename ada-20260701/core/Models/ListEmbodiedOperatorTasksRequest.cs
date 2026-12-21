// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListEmbodiedOperatorTasksRequest : TeaModel {
        /// <summary>
        /// <para>Optional. Matches the prefix of the task name, task or operator ID, Chinese display name of the operator, or visible dataset name. The match is case-insensitive. The length is 1 to 255 characters. Omit this parameter if filtering is not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qc-demo</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>Optional. The maximum number of entries to return per page. Default value: <c>20</c>. If you pass <c>0</c>, the default value is used. If the value is greater than <c>100</c>, it is processed as <c>100</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Optional. The NextToken returned from the previous page. It is bound to the current filter conditions. You can adjust MaxResults for subsequent pages. If you change the filter conditions, you must omit this parameter to restart pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Optional. Filters tasks for a specified operator exactly. If not provided, tasks for all operators are returned. The filter is executed before pagination, and the same filter conditions must be maintained for subsequent pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>embodied_precheck_mc</para>
        /// </summary>
        [NameInMap("OperatorId")]
        [Validation(Required=false)]
        public string OperatorId { get; set; }

        /// <summary>
        /// <para>Optional. A comma-separated list of lowercase status values. Valid values: <c>accepted</c>, <c>submitting</c>, <c>queued</c>, <c>running</c>, <c>cancelling</c>, <c>succeeded</c>, <c>failed</c>, <c>cancelled</c>, and <c>unknown</c>. Only matched records are returned. Omit this parameter if filtering is not required. Empty strings are not accepted. Invalid values return a <c>400 InvalidParameter</c> error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>running,succeeded</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public string Statuses { get; set; }

    }

}
