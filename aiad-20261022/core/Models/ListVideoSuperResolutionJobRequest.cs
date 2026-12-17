// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ListVideoSuperResolutionJobRequest : TeaModel {
        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1. Do not set this parameter to null. The pagination offset, which is calculated by using the formula (PageNumber - 1) × PageSize, cannot exceed 2147483647.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of jobs to return on each page. Valid values: 1 to 100. Default value: 20. Do not set this parameter to null.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The status of the jobs to query. Valid values: CREATED, EXECUTING, FINISHED, and FAILED. You can specify only one status at a time. The value is case-insensitive and leading or trailing spaces are ignored. If this parameter is omitted or an empty string is passed, jobs in all statuses are queried. The value can be up to 32 characters in length and cannot contain control characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FINISHED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the team to which the query scope belongs. Only teams under the current account are supported. If this parameter is omitted, the default team is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456_default</para>
        /// </summary>
        [NameInMap("TeamId")]
        [Validation(Required=false)]
        public string TeamId { get; set; }

        /// <summary>
        /// <para>The optional language for displaying error messages, such as zh-CN and en-US. This parameter only affects the displayed text and does not change the error code or job status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("YikeLang")]
        [Validation(Required=false)]
        public string YikeLang { get; set; }

    }

}
