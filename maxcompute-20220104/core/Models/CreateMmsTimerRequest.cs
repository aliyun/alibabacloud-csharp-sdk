// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateMmsTimerRequest : TeaModel {
        /// <summary>
        /// <para>The mapping from the source column name to the destination column name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;c-1&quot;:&quot;c_1&quot;}</para>
        /// </summary>
        [NameInMap("columnMapping")]
        [Validation(Required=false)]
        public Dictionary<string, string> ColumnMapping { get; set; }

        /// <summary>
        /// <para>Specifies whether to migrate the table data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enableDataMigration")]
        [Validation(Required=false)]
        public bool? EnableDataMigration { get; set; }

        /// <summary>
        /// <para>Specifies whether to migrate the table schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enableSchemaMigration")]
        [Validation(Required=false)]
        public bool? EnableSchemaMigration { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable verification. Currently, the verification method is to execute SELECT COUNT on the source and destination ends and compare the number of rows.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enableVerification")]
        [Validation(Required=false)]
        public bool? EnableVerification { get; set; }

        /// <summary>
        /// <para>The name of the scheduled task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>planA</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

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
        /// <para>The partition filter expression. Configure the partition filter expression corresponding to the specified table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;student&quot;:&quot;p1 &gt;= &quot;2022-03-04&quot; and (p2 = 10 or p3 &gt; 20) and p4 in (&quot;abc&quot;, &quot;cde&quot;)&quot;}</para>
        /// </summary>
        [NameInMap("partitionFilters")]
        [Validation(Required=false)]
        public Dictionary<string, string> PartitionFilters { get; set; }

        /// <summary>
        /// <para>When type is set to Partitions, this parameter specifies the list of partition IDs of the tables to be migrated.</para>
        /// </summary>
        [NameInMap("partitions")]
        [Validation(Required=false)]
        public List<long?> Partitions { get; set; }

        /// <summary>
        /// <para>The schedule type of the scheduled task. Valid values: Daily (scheduled daily) and Hourly (scheduled hourly).</para>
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
        /// <para>2000014</para>
        /// </summary>
        [NameInMap("sourceId")]
        [Validation(Required=false)]
        public long? SourceId { get; set; }

        /// <summary>
        /// <para>The name of the source database. Note: This parameter is actually required. If it is not provided, the service returns ILLEGAL_ARGUMENT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>src_db</para>
        /// </summary>
        [NameInMap("srcDbName")]
        [Validation(Required=false)]
        public string SrcDbName { get; set; }

        /// <summary>
        /// <para>When type is set to Database, this parameter specifies the tables to be excluded from migration by using tableBlackList.</para>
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
        /// <para>When type is set to Database, this parameter specifies the list of tables to be migrated. If tableWhiteList is not specified, all tables under the corresponding database are migrated.</para>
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

        /// <summary>
        /// <para>The scheduled execution time. When scheduleType is set to Daily, the value is in the HH:MM format. When scheduleType is set to Hourly, the value is in the MM format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12:00</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public string Value { get; set; }

    }

}
