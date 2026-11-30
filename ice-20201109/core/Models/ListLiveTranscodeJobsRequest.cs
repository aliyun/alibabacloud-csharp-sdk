// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListLiveTranscodeJobsRequest : TeaModel {
        /// <summary>
        /// <para>The search keyword. You can search by job ID or name. Fuzzy match is supported for job names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>24ecbb5c-4f98-4194-9400-f17102e27fc5</para>
        /// </summary>
        [NameInMap("KeyWord")]
        [Validation(Required=false)]
        public string KeyWord { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The sort order based on CreateTime. Default value: desc. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asc: Ascending order.</description></item>
        /// <item><description>desc: Descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The start mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Starts immediately.</description></item>
        /// <item><description>1: Starts at a scheduled time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StartMode")]
        [Validation(Required=false)]
        public int? StartMode { get; set; }

        /// <summary>
        /// <para>The job status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Not started.</description></item>
        /// <item><description>1: Running.</description></item>
        /// <item><description>2: Stopped.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The template type corresponding to the transcoding job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>normal: Standard template.</description></item>
        /// <item><description>narrow-band: Narrowband HD template.</description></item>
        /// <item><description>audio-only: Audio-only template.</description></item>
        /// <item><description>origin: Original quality template.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
