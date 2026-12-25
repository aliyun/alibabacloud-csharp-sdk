// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class BackFillShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The execution order of the data backfill task flow. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: descending order. Runs from the latest date to the earliest date.</description></item>
        /// <item><description><b>1</b>: default value. Ascending order. Runs from the earliest date to the latest date.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Asc")]
        [Validation(Required=false)]
        public bool? Asc { get; set; }

        /// <summary>
        /// <para>The business time for data backfill. This parameter is required when you backfill data for a specified date.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-01-14</para>
        /// </summary>
        [NameInMap("BackFillDate")]
        [Validation(Required=false)]
        public string BackFillDate { get; set; }

        /// <summary>
        /// <para>The start business time for data backfill. This parameter is required when you backfill data for a specified date range.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-01-14</para>
        /// </summary>
        [NameInMap("BackFillDateBegin")]
        [Validation(Required=false)]
        public string BackFillDateBegin { get; set; }

        /// <summary>
        /// <para>The end business time for data backfill. This parameter is required when you backfill data for a specified date range.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-09-29</para>
        /// </summary>
        [NameInMap("BackFillDateEnd")]
        [Validation(Required=false)]
        public string BackFillDateEnd { get; set; }

        /// <summary>
        /// <para>The ID of the task flow. You can obtain this parameter by calling the <a href="https://help.aliyun.com/document_detail/424565.html">ListTaskFlow</a> or <a href="https://help.aliyun.com/document_detail/426672.html">ListLhTaskFlowAndScenario</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15***</para>
        /// </summary>
        [NameInMap("DagId")]
        [Validation(Required=false)]
        public long? DagId { get; set; }

        /// <summary>
        /// <para>The filter condition. Specifies the list of node IDs in the task flow that do not require data backfill.</para>
        /// </summary>
        [NameInMap("FilterNodeIds")]
        [Validation(Required=false)]
        public string FilterNodeIdsShrink { get; set; }

        /// <summary>
        /// <para>The ID of the historical task flow.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically retrieves the ID of the most recently published task flow version. If no task flow has been published, the system cannot retrieve the task flow version ID, and the call fails.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>16***</para>
        /// </summary>
        [NameInMap("HistoryDagId")]
        [Validation(Required=false)]
        public long? HistoryDagId { get; set; }

        /// <summary>
        /// <para>The data timestamp interval for data backfill. Unit: hours. Minimum value: 1. Default value: 24.</para>
        /// 
        /// <b>Example:</b>
        /// <para>24</para>
        /// </summary>
        [NameInMap("Interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>Specifies whether to run downstream nodes. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsTriggerSubTree")]
        [Validation(Required=false)]
        public bool? IsTriggerSubTree { get; set; }

        /// <summary>
        /// <para>The list of start node IDs for data backfill.</para>
        /// <remarks>
        /// <para>If this parameter is not specified, the entire task flow is run.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("StartNodeIds")]
        [Validation(Required=false)]
        public string StartNodeIdsShrink { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can find the tenant ID by hovering over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
