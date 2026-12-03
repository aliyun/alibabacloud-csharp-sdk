// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SumBillsRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the cost statistics epoch. The value is a UNIX timestamp in milliseconds. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1776232895313</para>
        /// </summary>
        [NameInMap("endDate")]
        [Validation(Required=false)]
        public long? EndDate { get; set; }

        /// <summary>
        /// <para>The list of instance names. If statsType is set to FEE_ITEM, you do not need to specify this parameter.</para>
        /// </summary>
        [NameInMap("projectNames")]
        [Validation(Required=false)]
        public List<string> ProjectNames { get; set; }

        /// <summary>
        /// <para>The start time of the cost statistics epoch. The value is a UNIX timestamp in milliseconds. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1715393576201</para>
        /// </summary>
        [NameInMap("startDate")]
        [Validation(Required=false)]
        public long? StartDate { get; set; }

        /// <summary>
        /// <para>The statistics type. Valid values: PROJECT (instance) and FEE_ITEM (billable item).</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROJECT</para>
        /// </summary>
        [NameInMap("statsType")]
        [Validation(Required=false)]
        public string StatsType { get; set; }

        /// <summary>
        /// <para>The number of top items to return after the costs are sorted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("topN")]
        [Validation(Required=false)]
        public int? TopN { get; set; }

    }

}
