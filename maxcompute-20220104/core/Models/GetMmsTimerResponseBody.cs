// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMmsTimerResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMmsTimerResponseBodyData Data { get; set; }
        public class GetMmsTimerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The configuration of the migration job.</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public GetMmsTimerResponseBodyDataConfig Config { get; set; }
            public class GetMmsTimerResponseBodyDataConfig : TeaModel {
                /// <summary>
                /// <para>The mapping of source column names to destination column names.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;c-1&quot;:&quot;c_2&quot;}</para>
                /// </summary>
                [NameInMap("columnMapping")]
                [Validation(Required=false)]
                public Dictionary<string, string> ColumnMapping { get; set; }

                /// <summary>
                /// <para>Specifies whether to migrate table data.</para>
                /// </summary>
                [NameInMap("enableDataMigration")]
                [Validation(Required=false)]
                public bool? EnableDataMigration { get; set; }

                /// <summary>
                /// <para>Specifies whether to migrate the table schema.</para>
                /// </summary>
                [NameInMap("enableSchemaMigration")]
                [Validation(Required=false)]
                public bool? EnableSchemaMigration { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable verification. Currently, the verification method is to execute SELECT COUNT on the source and destination to compare the number of rows.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enableVerification")]
                [Validation(Required=false)]
                public bool? EnableVerification { get; set; }

                /// <summary>
                /// <para>Other configuration information.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("others")]
                [Validation(Required=false)]
                public Dictionary<string, object> Others { get; set; }

                /// <summary>
                /// <para>The partition filter expression. This parameter configures the partition filter expression for a specified table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;student&quot;:&quot;p1 &gt;= &quot;2022-03-04&quot;&quot;}</para>
                /// </summary>
                [NameInMap("partitionFilters")]
                [Validation(Required=false)]
                public Dictionary<string, string> PartitionFilters { get; set; }

                /// <summary>
                /// <para>When type is set to Partitions, this parameter specifies the list of partition IDs for the tables to be migrated.</para>
                /// </summary>
                [NameInMap("partitions")]
                [Validation(Required=false)]
                public List<long?> Partitions { get; set; }

                /// <summary>
                /// <para>When type is set to Database, this parameter specifies the tables to be excluded from migration.</para>
                /// </summary>
                [NameInMap("tableBlackList")]
                [Validation(Required=false)]
                public List<string> TableBlackList { get; set; }

                /// <summary>
                /// <para>The mapping from the source table name to the destination table name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;a&quot;:&quot;a1&quot;}</para>
                /// </summary>
                [NameInMap("tableMapping")]
                [Validation(Required=false)]
                public Dictionary<string, string> TableMapping { get; set; }

                /// <summary>
                /// <para>When type is set to Database, this parameter specifies the list of tables to be migrated. If tableWhiteList is not specified, all tables in the corresponding database are migrated.</para>
                /// </summary>
                [NameInMap("tableWhiteList")]
                [Validation(Required=false)]
                public List<string> TableWhiteList { get; set; }

                /// <summary>
                /// <para>When type is set to Tables, this parameter specifies the list of names of the tables to be migrated.</para>
                /// </summary>
                [NameInMap("tables")]
                [Validation(Required=false)]
                public List<string> Tables { get; set; }

            }

            /// <summary>
            /// <para>The time when the task was created.
            /// The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1730946421757</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the source database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23</para>
            /// </summary>
            [NameInMap("dbId")]
            [Validation(Required=false)]
            public long? DbId { get; set; }

            /// <summary>
            /// <para>The ID of the scheduled task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2523</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The name of the scheduled task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sale_detail</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The scheduling type of the scheduled task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily</para>
            /// </summary>
            [NameInMap("scheduleType")]
            [Validation(Required=false)]
            public string ScheduleType { get; set; }

            /// <summary>
            /// <para>The ID of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000017</para>
            /// </summary>
            [NameInMap("sourceId")]
            [Validation(Required=false)]
            public long? SourceId { get; set; }

            /// <summary>
            /// <para>The name of the source database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mms_test</para>
            /// </summary>
            [NameInMap("srcDbName")]
            [Validation(Required=false)]
            public string SrcDbName { get; set; }

            /// <summary>
            /// <para>Specifies whether the task is stopped.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("stopped")]
            [Validation(Required=false)]
            public bool? Stopped { get; set; }

            /// <summary>
            /// <para>The type of the migration job, which determines the scope of objects to be migrated when the scheduled task is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Tables</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The latest update time of the scheduled task.
            /// The time is displayed in ISO 8601 format in UTC, such as YYYY-MM-DDThh:mm:ssZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-04-01T02:18:01Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The value of the scheduling parameter for the scheduled task. When scheduleType is set to Daily, specify the hour and minute for daily execution in the 24-hour format, such as 09:30. When scheduleType is set to Hourly, specify the minute for hourly execution, with a value ranging from 0 to 59. The matching is performed based on the default time zone of the server JVM.</para>
            /// 
            /// <b>Example:</b>
            /// <para>09:30</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0a06dfe716674588654372173ec0da</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
