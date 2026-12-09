// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeMaintenanceActionResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of events.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeMaintenanceActionResponseBodyItems> Items { get; set; }
        public class DescribeMaintenanceActionResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The creation time of the O&amp;M event. The time is in the <c>yyyy-MM-ddTHH:mm:ssZ</c> format (UTC time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-06-30T02:44:27Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The ID of the cluster involved in the O&amp;M event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>am-****************</para>
            /// </summary>
            [NameInMap("DBClusterId")]
            [Validation(Required=false)]
            public string DBClusterId { get; set; }

            /// <summary>
            /// <para>The engine type of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>analyticdb</para>
            /// </summary>
            [NameInMap("DBType")]
            [Validation(Required=false)]
            public string DBType { get; set; }

            /// <summary>
            /// <para>The database engine version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.0</para>
            /// </summary>
            [NameInMap("DBVersion")]
            [Validation(Required=false)]
            public string DBVersion { get; set; }

            /// <summary>
            /// <para>The latest time within the adjustable range for the execution time of the O&amp;M event. The time is in the <c>yyyy-MM-ddTHH:mm:ssZ</c> format (UTC time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-07-04T15:59:59Z</para>
            /// </summary>
            [NameInMap("Deadline")]
            [Validation(Required=false)]
            public string Deadline { get; set; }

            /// <summary>
            /// <para>The ID of the O&amp;M event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11111</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public int? Id { get; set; }

            /// <summary>
            /// <para>The time when the switchover time of the O&amp;M event is modified. The time is in the <c>yyyy-MM-ddTHH:mm:ssZ</c> format (UTC time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-07-03T06:33:00Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The preparation time required before the switchover of the O&amp;M event. The time is in the <c>HH:mm:ss</c> format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>02:00:00</para>
            /// </summary>
            [NameInMap("PrepareInterval")]
            [Validation(Required=false)]
            public string PrepareInterval { get; set; }

            /// <summary>
            /// <para>The region ID of the region where the O&amp;M event occurs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The execution result of the O&amp;M event.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the value of <c>Status</c> is <b>FAILED</b> (the event is completed but the execution failed) or <b>CANCEL</b> (the event is canceled).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>autoCancel</para>
            /// </summary>
            [NameInMap("ResultInfo")]
            [Validation(Required=false)]
            public string ResultInfo { get; set; }

            /// <summary>
            /// <para>The time when the O&amp;M event is executed in the background. The time is in the <c>yyyy-MM-ddTHH:mm:ssZ</c> format (UTC time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-07-03T04:00:00Z</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The status of the event.</para>
            /// <list type="bullet">
            /// <item><description>If you set <c>IsHistory</c> to <b>0</b>, the status details of pending O&amp;M events are returned. Valid values:<list type="bullet">
            /// <item><description><b>WAITING_MODIFY</b>: waiting for the user to set the start time of the O&amp;M event</description></item>
            /// <item><description><b>WAITING</b>: the O&amp;M event is waiting to be processed</description></item>
            /// <item><description><b>PROCESSING</b>: the O&amp;M event is being processed (you cannot modify the switchover time of an event in this state)</description></item>
            /// </list>
            /// </description></item>
            /// <item><description>If you set <c>IsHistory</c> to <b>1</b>, the status details of historical O&amp;M events are returned. Valid values:<list type="bullet">
            /// <item><description><b>SUCCESS</b>: the event is completed and executed successfully</description></item>
            /// <item><description><b>FAILED</b>: the event is completed but the execution failed</description></item>
            /// <item><description><b>CANCEL</b>: the event is canceled</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The expected switchover time of the O&amp;M event. The time is in the <c>yyyy-MM-ddTHH:mm:ssZ</c> format (UTC time).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-07-03T06:00:00Z</para>
            /// </summary>
            [NameInMap("SwitchTime")]
            [Validation(Required=false)]
            public string SwitchTime { get; set; }

            /// <summary>
            /// <para>The type of the O&amp;M event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rds_apsaradb_upgrade</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

        }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E774C8A9-8819-4A09-9E91-07C078******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalRecordCount")]
        [Validation(Required=false)]
        public int? TotalRecordCount { get; set; }

    }

}
