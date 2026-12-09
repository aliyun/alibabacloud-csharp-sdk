// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeSQLPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed execution information of the target SQL statement.</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public DescribeSQLPlanResponseBodyDetail Detail { get; set; }
        public class DescribeSQLPlanResponseBodyDetail : TeaModel {
            /// <summary>
            /// <para>The total time consumed by operators to process data units when the target SQL statement is executed. This value is accumulated across multiple servers and threads, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6100</para>
            /// </summary>
            [NameInMap("CPUTime")]
            [Validation(Required=false)]
            public long? CPUTime { get; set; }

            /// <summary>
            /// <para>The IP address of the client that submitted the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.<em><b>.</b></em></para>
            /// </summary>
            [NameInMap("ClientIP")]
            [Validation(Required=false)]
            public string ClientIP { get; set; }

            /// <summary>
            /// <para>The name of the database where the target SQL statement is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>adb_demo</para>
            /// </summary>
            [NameInMap("Database")]
            [Validation(Required=false)]
            public string Database { get; set; }

            /// <summary>
            /// <para>The total number of output rows of the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("OutputRows")]
            [Validation(Required=false)]
            public long? OutputRows { get; set; }

            /// <summary>
            /// <para>The total output data size of the target SQL statement, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("OutputSize")]
            [Validation(Required=false)]
            public long? OutputSize { get; set; }

            /// <summary>
            /// <para>The peak memory usage when the target SQL statement is executed, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>441802</para>
            /// </summary>
            [NameInMap("PeakMemory")]
            [Validation(Required=false)]
            public long? PeakMemory { get; set; }

            /// <summary>
            /// <para>The time consumed to generate the execution plan for the target SQL statement, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86</para>
            /// </summary>
            [NameInMap("PlanningTime")]
            [Validation(Required=false)]
            public long? PlanningTime { get; set; }

            /// <summary>
            /// <para>The queuing time for executing the target SQL statement, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("QueuedTime")]
            [Validation(Required=false)]
            public long? QueuedTime { get; set; }

            /// <summary>
            /// <para>The SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INSERT OVERWRITE INTO hdfs_import_external\nSELECT *\nFROM adb_hdfs_import_source</para>
            /// </summary>
            [NameInMap("SQL")]
            [Validation(Required=false)]
            public string SQL { get; set; }

            /// <summary>
            /// <para>The start time of the execution of the target SQL statement. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1622102683243</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The final execution state of the target SQL statement. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>FINISHED: completed</description></item>
            /// <item><description>FAILED: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The total number of stages included in the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("TotalStage")]
            [Validation(Required=false)]
            public long? TotalStage { get; set; }

            /// <summary>
            /// <para>The total number of tasks included in the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("TotalTask")]
            [Validation(Required=false)]
            public long? TotalTask { get; set; }

            /// <summary>
            /// <para>The total execution time of the target SQL statement, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2340</para>
            /// </summary>
            [NameInMap("TotalTime")]
            [Validation(Required=false)]
            public long? TotalTime { get; set; }

            /// <summary>
            /// <para>The username of the user who submitted the target SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_acc</para>
            /// </summary>
            [NameInMap("User")]
            [Validation(Required=false)]
            public string User { get; set; }

        }

        /// <summary>
        /// <para>The detailed raw data of the SQL plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;queryId&quot;:&quot;20210527_160443_10581_hdhzr&quot;,&quot;session&quot;:{&quot;queryId&quot;:&quot;20210527_160443_10581_hdhzr&quot;,&quot;hasSharedStage&quot;:false,&quot;parentId&quot;:0}}</para>
        /// </summary>
        [NameInMap("OriginInfo")]
        [Validation(Required=false)]
        public string OriginInfo { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22D6DEF0-CBC7-4388-A41C-D5FD62******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of plan stage information.</para>
        /// </summary>
        [NameInMap("StageList")]
        [Validation(Required=false)]
        public List<DescribeSQLPlanResponseBodyStageList> StageList { get; set; }
        public class DescribeSQLPlanResponseBodyStageList : TeaModel {
            /// <summary>
            /// <para>The average CPU time of the stage across all compute nodes, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5984</para>
            /// </summary>
            [NameInMap("CPUTimeAvg")]
            [Validation(Required=false)]
            public long? CPUTimeAvg { get; set; }

            /// <summary>
            /// <para>The maximum CPU time of the stage across all compute nodes, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5984</para>
            /// </summary>
            [NameInMap("CPUTimeMax")]
            [Validation(Required=false)]
            public long? CPUTimeMax { get; set; }

            /// <summary>
            /// <para>The minimum CPU time of the stage across all compute nodes, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>47</para>
            /// </summary>
            [NameInMap("CPUTimeMin")]
            [Validation(Required=false)]
            public long? CPUTimeMin { get; set; }

            /// <summary>
            /// <para>The average input data size across all compute nodes for the stage, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>173</para>
            /// </summary>
            [NameInMap("InputSizeAvg")]
            [Validation(Required=false)]
            public long? InputSizeAvg { get; set; }

            /// <summary>
            /// <para>The maximum input data size across all compute nodes for the stage, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>173</para>
            /// </summary>
            [NameInMap("InputSizeMax")]
            [Validation(Required=false)]
            public long? InputSizeMax { get; set; }

            /// <summary>
            /// <para>The minimum input data size across all compute nodes for the stage, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>173</para>
            /// </summary>
            [NameInMap("InputSizeMin")]
            [Validation(Required=false)]
            public long? InputSizeMin { get; set; }

            /// <summary>
            /// <para>The total operator duration within the stage, which is equivalent to the CPU time of the stage and is active in identifying which parts of the query consume more compute resources, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5984</para>
            /// </summary>
            [NameInMap("OperatorCost")]
            [Validation(Required=false)]
            public long? OperatorCost { get; set; }

            /// <summary>
            /// <para>The peak memory usage when the target SQL statement is executed, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>74208</para>
            /// </summary>
            [NameInMap("PeakMemory")]
            [Validation(Required=false)]
            public long? PeakMemory { get; set; }

            /// <summary>
            /// <para>The average scanned data size across all storage nodes for stages with data scan operators, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanSizeAvg")]
            [Validation(Required=false)]
            public long? ScanSizeAvg { get; set; }

            /// <summary>
            /// <para>The maximum scanned data size across all storage nodes for stages with data scan operators, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanSizeMax")]
            [Validation(Required=false)]
            public long? ScanSizeMax { get; set; }

            /// <summary>
            /// <para>The minimum scanned data size across all storage nodes for stages with data scan operators, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanSizeMin")]
            [Validation(Required=false)]
            public long? ScanSizeMin { get; set; }

            /// <summary>
            /// <para>The average time consumed to read data across all storage nodes for stages with data scan operators, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanTimeAvg")]
            [Validation(Required=false)]
            public long? ScanTimeAvg { get; set; }

            /// <summary>
            /// <para>The maximum time consumed to read data across all storage nodes for stages with data scan operators, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanTimeMax")]
            [Validation(Required=false)]
            public long? ScanTimeMax { get; set; }

            /// <summary>
            /// <para>The minimum time consumed to read data across all storage nodes for stages with data scan operators, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ScanTimeMin")]
            [Validation(Required=false)]
            public long? ScanTimeMin { get; set; }

            /// <summary>
            /// <para>The stage ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("StageId")]
            [Validation(Required=false)]
            public int? StageId { get; set; }

            /// <summary>
            /// <para>The final execution state of the plan stage. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>FINISHED: completed</description></item>
            /// <item><description>CANCELED: canceled</description></item>
            /// <item><description>ABORTED: aborted</description></item>
            /// <item><description>FAILED: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

    }

}
