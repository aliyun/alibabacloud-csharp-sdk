// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The environment identifier. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DEV: Development environment. </description></item>
        /// <item><description>PROD: Production environment. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PROD</para>
        /// </summary>
        [NameInMap("Env")]
        [Validation(Required=false)]
        public string Env { get; set; }

        /// <summary>
        /// <para>The query request.</para>
        /// </summary>
        [NameInMap("ListQuery")]
        [Validation(Required=false)]
        public ListInstancesRequestListQuery ListQuery { get; set; }
        public class ListInstancesRequestListQuery : TeaModel {
            /// <summary>
            /// <para>The business type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SCRIPT: Script instance.</description></item>
            /// <item><description>LOGICAL_TABLE: Logical table.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SCRIPT</para>
            /// </summary>
            [NameInMap("BizType")]
            [Validation(Required=false)]
            public string BizType { get; set; }

            /// <summary>
            /// <para>The business unit ID. This parameter is required when you query aggregate logical tables.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6232322111</para>
            /// </summary>
            [NameInMap("BizUnitId")]
            [Validation(Required=false)]
            public long? BizUnitId { get; set; }

            /// <summary>
            /// <para>The task flow ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1021</para>
            /// </summary>
            [NameInMap("FlowId")]
            [Validation(Required=false)]
            public string FlowId { get; set; }

            /// <summary>
            /// <para>The end business date and time. The time format must comply with the partition format specified by the business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-05-31</para>
            /// </summary>
            [NameInMap("MaxBizDate")]
            [Validation(Required=false)]
            public string MaxBizDate { get; set; }

            /// <summary>
            /// <para>The maximum instance run time, in the YYYY-MM-DD format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-05-31</para>
            /// </summary>
            [NameInMap("MaxRunDate")]
            [Validation(Required=false)]
            public string MaxRunDate { get; set; }

            /// <summary>
            /// <para>The start business date and time. The time format must comply with the partition format specified by the business unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-05-30</para>
            /// </summary>
            [NameInMap("MinBizDate")]
            [Validation(Required=false)]
            public string MinBizDate { get; set; }

            /// <summary>
            /// <para>The minimum instance run time, in the YYYY-MM-DD format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-05-30</para>
            /// </summary>
            [NameInMap("MinRunDate")]
            [Validation(Required=false)]
            public string MinRunDate { get; set; }

            /// <summary>
            /// <para>The node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>n_23131</para>
            /// </summary>
            [NameInMap("NodeId")]
            [Validation(Required=false)]
            public string NodeId { get; set; }

            /// <summary>
            /// <para>The node owners.</para>
            /// </summary>
            [NameInMap("OwnerList")]
            [Validation(Required=false)]
            public List<string> OwnerList { get; set; }

            /// <summary>
            /// <para>The page number.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>The number of records per page.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The priorities. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>HIGHEST</description></item>
            /// <item><description>HIGH</description></item>
            /// <item><description>MIDDLE</description></item>
            /// <item><description>LOW</description></item>
            /// <item><description>LOWEST</description></item>
            /// </list>
            /// </summary>
            [NameInMap("PriorityList")]
            [Validation(Required=false)]
            public List<string> PriorityList { get; set; }

            /// <summary>
            /// <para>The project ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>131311111321</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The run status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>INIT: Initialization.</description></item>
            /// <item><description>WAIT_SUBMISSION: Waiting for commit.</description></item>
            /// <item><description>WAIT_SCHEDULE: Waiting for the scheduling time.</description></item>
            /// <item><description>DISPATCH_BLOCKED: Throttled.</description></item>
            /// <item><description>WAIT_RESOURCE: Waiting for scheduling resources.</description></item>
            /// <item><description>RUNNING: Running.</description></item>
            /// <item><description>SUCCESS: Succeeded.</description></item>
            /// <item><description>FAILED: Failed.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("RunStatusList")]
            [Validation(Required=false)]
            public List<string> RunStatusList { get; set; }

            /// <summary>
            /// <para>Specifies whether scheduling is paused.</para>
            /// </summary>
            [NameInMap("SchedulePaused")]
            [Validation(Required=false)]
            public bool? SchedulePaused { get; set; }

            /// <summary>
            /// <para>The scheduling periods. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>YEARLY</description></item>
            /// <item><description>MONTHLY</description></item>
            /// <item><description>WEEKLY</description></item>
            /// <item><description>DAILY</description></item>
            /// <item><description>HOURLY</description></item>
            /// <item><description>MINUTELY</description></item>
            /// </list>
            /// </summary>
            [NameInMap("SchedulePeriodList")]
            [Validation(Required=false)]
            public List<string> SchedulePeriodList { get; set; }

            /// <summary>
            /// <para>The instance scheduling type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL: Periodic instance.</description></item>
            /// <item><description>MANUAL: Manual instance.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("ScheduleType")]
            [Validation(Required=false)]
            public string ScheduleType { get; set; }

            /// <summary>
            /// <para>The search text for fuzzy matching by node name or exact matching by node ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-node</para>
            /// </summary>
            [NameInMap("SearchText")]
            [Validation(Required=false)]
            public string SearchText { get; set; }

            /// <summary>
            /// <para>The sub-business types. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>MAX_COMPUTE_SQL</description></item>
            /// <item><description>HIVE_SQL</description></item>
            /// <item><description>SHELL</description></item>
            /// <item><description>PYTHON</description></item>
            /// <item><description>ONE_SERVICE_SQL</description></item>
            /// <item><description>DATABASE_SQL</description></item>
            /// </list>
            /// </summary>
            [NameInMap("SubBizTypeList")]
            [Validation(Required=false)]
            public List<string> SubBizTypeList { get; set; }

            /// <summary>
            /// <para>The task tag filter list. Elements are numeric strings of task tag IDs, such as &quot;123&quot;. Filters the instance list by task tags. If this parameter is not specified or is empty, no filtering is applied and all instances are returned. If multiple tags are specified, instances matching any of the tags are returned (OR logic). Invalid elements, such as non-numeric values or values that exceed the maximum length, are ignored.</para>
            /// </summary>
            [NameInMap("TagList")]
            [Validation(Required=false)]
            public List<string> TagList { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The operator ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
