// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateMmsJobRequest : TeaModel {
        /// <summary>
        /// <para>The mapping between source column names and destination column names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;source_column&quot;:&quot;target_column&quot;}</para>
        /// </summary>
        [NameInMap("columnMapping")]
        [Validation(Required=false)]
        public Dictionary<string, string> ColumnMapping { get; set; }

        /// <summary>
        /// <para>The name of the destination MaxCompute project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mms_test</para>
        /// </summary>
        [NameInMap("dstDbName")]
        [Validation(Required=false)]
        public string DstDbName { get; set; }

        /// <summary>
        /// <para>The name of the destination MaxCompute schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("dstSchemaName")]
        [Validation(Required=false)]
        public string DstSchemaName { get; set; }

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
        /// <para>Specifies whether to enable verification. Currently, verification is performed by executing SELECT COUNT on both the source and destination to compare the number of rows.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("enableVerification")]
        [Validation(Required=false)]
        public bool? EnableVerification { get; set; }

        /// <summary>
        /// <para>The expected completion time of the migration. Note: A smaller ETA value indicates a higher priority for the migration task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-02-04</para>
        /// </summary>
        [NameInMap("eta")]
        [Validation(Required=false)]
        public string Eta { get; set; }

        /// <summary>
        /// <para>Incremental migration: migrates only new or changed partitions. Note that changed partitions are re-migrated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("increment")]
        [Validation(Required=false)]
        public bool? Increment { get; set; }

        /// <summary>
        /// <para>The name of the migration job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>migrate_db_1</para>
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
        /// <para>The partition filter expressions mapped by table name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;student&quot;:&quot;p1 &gt;= &quot;2022-03-04&quot; and (p2 = 10 or p3 &gt; 20) and p4 in (&quot;abc&quot;, &quot;cde&quot;)&quot;}</para>
        /// </summary>
        [NameInMap("partitionFilters")]
        [Validation(Required=false)]
        public Dictionary<string, string> PartitionFilters { get; set; }

        /// <summary>
        /// <para>The list of partition IDs.</para>
        /// </summary>
        [NameInMap("partitions")]
        [Validation(Required=false)]
        public List<long?> Partitions { get; set; }

        /// <summary>
        /// <para>Specifies whether to migrate only metadata.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("schemaOnly")]
        [Validation(Required=false)]
        public bool? SchemaOnly { get; set; }

        /// <summary>
        /// <para>The data source ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000014</para>
        /// </summary>
        [NameInMap("sourceId")]
        [Validation(Required=false)]
        public long? SourceId { get; set; }

        /// <summary>
        /// <para>The name of the data source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo</para>
        /// </summary>
        [NameInMap("sourceName")]
        [Validation(Required=false)]
        public string SourceName { get; set; }

        /// <summary>
        /// <para>The name of the source database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>src_db</para>
        /// </summary>
        [NameInMap("srcDbName")]
        [Validation(Required=false)]
        public string SrcDbName { get; set; }

        /// <summary>
        /// <para>The name of the source schema in the three-level namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("srcSchemaName")]
        [Validation(Required=false)]
        public string SrcSchemaName { get; set; }

        /// <summary>
        /// <para>The table blacklist.</para>
        /// </summary>
        [NameInMap("tableBlackList")]
        [Validation(Required=false)]
        public List<string> TableBlackList { get; set; }

        /// <summary>
        /// <para>The mapping between source tables and destination tables.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;t1&quot;:&quot;t1_1&quot;}</para>
        /// </summary>
        [NameInMap("tableMapping")]
        [Validation(Required=false)]
        public Dictionary<string, string> TableMapping { get; set; }

        /// <summary>
        /// <para>The table whitelist. Note: If both a whitelist and a blacklist are specified, only the blacklist takes effect.</para>
        /// </summary>
        [NameInMap("tableWhiteList")]
        [Validation(Required=false)]
        public List<string> TableWhiteList { get; set; }

        /// <summary>
        /// <para>The list of table names.</para>
        /// </summary>
        [NameInMap("tables")]
        [Validation(Required=false)]
        public List<string> Tables { get; set; }

        /// <summary>
        /// <para>The type of the migration task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BIGQUERY</para>
        /// </summary>
        [NameInMap("taskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
