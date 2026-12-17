// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ListAiGenerationWithSuperResolutionJobShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The upper limit of the creation time, inclusive. Specify the time in the ISO 8601 standard with a time zone. The value cannot be earlier than StartTime.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-17T08:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1. The pagination offset, which is calculated by using the formula (PageNumber - 1) × PageSize, cannot exceed 2147483647.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of tasks to return on each page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The lower limit of the creation time, inclusive. Specify the time in the ISO 8601 standard with a time zone.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-17T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>Filters tasks by status. You can specify up to four statuses. If you omit this parameter or pass an empty array, tasks of all statuses are queried.</para>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public string StatusesShrink { get; set; }

        /// <summary>
        /// <para>The ID of the team that defines the query scope. Only teams under the current account are supported. If you omit this parameter, the default team is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456_default</para>
        /// </summary>
        [NameInMap("TeamId")]
        [Validation(Required=false)]
        public string TeamId { get; set; }

        /// <summary>
        /// <para>The language for error messages when a request fails. Valid values: zh-CN (Simplified Chinese) and en-US (English). Default value: zh-CN. The ErrorMessage for a failed task is always in English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("YikeLang")]
        [Validation(Required=false)]
        public string YikeLang { get; set; }

    }

}
