// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeOversizeNonPartitionTableInfosResponseBody : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-8vb46cpn2aaxxxxxx</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The list of check items and check results.</para>
        /// </summary>
        [NameInMap("DetectionItems")]
        [Validation(Required=false)]
        public List<DescribeOversizeNonPartitionTableInfosResponseBodyDetectionItems> DetectionItems { get; set; }
        public class DescribeOversizeNonPartitionTableInfosResponseBodyDetectionItems : TeaModel {
            /// <summary>
            /// <para>The check result message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Tables with improper partitioning are detected.</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Oversized non-partitioned table detection</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the check result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL</description></item>
            /// <item><description>WARNING</description></item>
            /// <item><description>CRITICAL</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WARNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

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
        /// <para>100</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F67B5AC5-6CDE-5187-9E25-B1EEE9AC4D91</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of tables.</para>
        /// </summary>
        [NameInMap("Tables")]
        [Validation(Required=false)]
        public List<DescribeOversizeNonPartitionTableInfosResponseBodyTables> Tables { get; set; }
        public class DescribeOversizeNonPartitionTableInfosResponseBodyTables : TeaModel {
            /// <summary>
            /// <para>The amount of table record data. Unit: bytes.</para>
            /// <remarks>
            /// <para>The amount of table record data does not include the data of normal indexes and primary key indexes.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>21474836480</para>
            /// </summary>
            [NameInMap("DataSize")]
            [Validation(Required=false)]
            public long? DataSize { get; set; }

            /// <summary>
            /// <para>The amount of normal index data. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1073741824</para>
            /// </summary>
            [NameInMap("IndexSize")]
            [Validation(Required=false)]
            public long? IndexSize { get; set; }

            /// <summary>
            /// <para>The amount of hot data. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24696061952</para>
            /// </summary>
            [NameInMap("LocalDataSize")]
            [Validation(Required=false)]
            public long? LocalDataSize { get; set; }

            /// <summary>
            /// <para>The amount of primary key index data. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2147483648</para>
            /// </summary>
            [NameInMap("PrimaryKeySize")]
            [Validation(Required=false)]
            public long? PrimaryKeySize { get; set; }

            /// <summary>
            /// <para>The amount of cold data. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RemoteDataSize")]
            [Validation(Required=false)]
            public long? RemoteDataSize { get; set; }

            /// <summary>
            /// <para>The number of rows in the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3294</para>
            /// </summary>
            [NameInMap("RowCount")]
            [Validation(Required=false)]
            public long? RowCount { get; set; }

            /// <summary>
            /// <para>The name of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>adb_demo</para>
            /// </summary>
            [NameInMap("SchemaName")]
            [Validation(Required=false)]
            public string SchemaName { get; set; }

            /// <summary>
            /// <para>The storage space usage ratio of the table. Unit: %.</para>
            /// <remarks>
            /// <para>Calculation formula: Storage space usage ratio of the table = (Total data size of the table / Total data size of the instance) × 100.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>23</para>
            /// </summary>
            [NameInMap("SpaceRatio")]
            [Validation(Required=false)]
            public double? SpaceRatio { get; set; }

            /// <summary>
            /// <para>The name of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

    }

}
