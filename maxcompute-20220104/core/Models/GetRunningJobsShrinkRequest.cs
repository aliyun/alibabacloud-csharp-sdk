// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetRunningJobsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The start time of the query. This time refers to the submission time of the job.</para>
        /// <list type="bullet">
        /// <item><description>The time range defined by the <b>from</b> and <b>to</b> request parameters is a closed interval, which means it includes both the start time and the end time. If the values of <b>from</b> and <b>to</b> are the same, the interval is invalid and the function returns an empty result.</description></item>
        /// <item><description>The value is a UNIX timestamp that represents the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683785928</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public long? From { get; set; }

        /// <summary>
        /// <para>The list of job executors.</para>
        /// </summary>
        [NameInMap("jobOwnerList")]
        [Validation(Required=false)]
        public string JobOwnerListShrink { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 10. Maximum value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The list of quota nicknames used by the jobs.</para>
        /// </summary>
        [NameInMap("quotaNicknameList")]
        [Validation(Required=false)]
        public string QuotaNicknameListShrink { get; set; }

        /// <summary>
        /// <para>The end time of the query. This time refers to the submission time of the job.</para>
        /// <list type="bullet">
        /// <item><description>The time range defined by the <b>from</b> and <b>to</b> request parameters is a closed interval, which means it includes both the start time and the end time. If the values of <b>from</b> and <b>to</b> are the same, the interval is invalid and the function returns an empty result.</description></item>
        /// <item><description>The value is a UNIX timestamp that represents the number of seconds that have elapsed since 00:00:00 UTC on January 1, 1970.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683612946</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public long? To { get; set; }

    }

}
