// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class BatchGetDataSourceTablesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tables in the data source.</para>
        /// </summary>
        [NameInMap("DataSourceTables")]
        [Validation(Required=false)]
        public List<BatchGetDataSourceTablesResponseBodyDataSourceTables> DataSourceTables { get; set; }
        public class BatchGetDataSourceTablesResponseBodyDataSourceTables : TeaModel {
            /// <summary>
            /// <para>The column information.</para>
            /// </summary>
            [NameInMap("Columns")]
            [Validation(Required=false)]
            public List<BatchGetDataSourceTablesResponseBodyDataSourceTablesColumns> Columns { get; set; }
            public class BatchGetDataSourceTablesResponseBodyDataSourceTablesColumns : TeaModel {
                /// <summary>
                /// <para>The comment of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>unique id</para>
                /// </summary>
                [NameInMap("Comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The data type of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bigint</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The name of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Indicates whether the column is nullable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Nullable")]
                [Validation(Required=false)]
                public bool? Nullable { get; set; }

                /// <summary>
                /// <para>Indicates whether the column is a partition key column. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Yes.</description></item>
                /// <item><description>false: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("PartitionKey")]
                [Validation(Required=false)]
                public bool? PartitionKey { get; set; }

                /// <summary>
                /// <para>Indicates whether the column is a primary key column. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Yes.</description></item>
                /// <item><description>false: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("PrimaryKey")]
                [Validation(Required=false)]
                public bool? PrimaryKey { get; set; }

            }

            /// <summary>
            /// <para>The comment of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>table for testing</para>
            /// </summary>
            [NameInMap("Comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The name of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_db_1</para>
            /// </summary>
            [NameInMap("Database")]
            [Validation(Required=false)]
            public string Database { get; set; }

            /// <summary>
            /// <para>Indicates whether the table exists. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The table exists.</description></item>
            /// <item><description>false: The table does not exist.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Exist")]
            [Validation(Required=false)]
            public string Exist { get; set; }

            /// <summary>
            /// <para>The properties of the table.</para>
            /// </summary>
            [NameInMap("Properties")]
            [Validation(Required=false)]
            public List<BatchGetDataSourceTablesResponseBodyDataSourceTablesProperties> Properties { get; set; }
            public class BatchGetDataSourceTablesResponseBodyDataSourceTablesProperties : TeaModel {
                /// <summary>
                /// <para>The name of the property.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key1</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the property.</para>
                /// 
                /// <b>Example:</b>
                /// <para>value1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The name of the schema.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_schema_1</para>
            /// </summary>
            [NameInMap("Schema")]
            [Validation(Required=false)]
            public string Schema { get; set; }

            /// <summary>
            /// <para>The name of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_table_1</para>
            /// </summary>
            [NameInMap("Table")]
            [Validation(Required=false)]
            public string Table { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E6F0DBDD-5AD****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
