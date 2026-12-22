// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class BatchGetDataSourceTablesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>144544</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public long? DataSourceId { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace. You can click the wrench icon in the upper-right corner of the page to go to the workspace management page and view the ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the resource group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Serverless_res_group_123456789012345_9876543210****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The table query conditions. Some data source types such as MySQL, Hologres, and MaxCompute support batch queries, with a maximum of 100 tables per batch. Some data source types support only single-table queries.</para>
        /// </summary>
        [NameInMap("Tables")]
        [Validation(Required=false)]
        public List<BatchGetDataSourceTablesRequestTables> Tables { get; set; }
        public class BatchGetDataSourceTablesRequestTables : TeaModel {
            /// <summary>
            /// <para>The name of the database. Exact match.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_db_1</para>
            /// </summary>
            [NameInMap("Database")]
            [Validation(Required=false)]
            public string Database { get; set; }

            /// <summary>
            /// <para>The name of the schema. Exact match.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_schema_1</para>
            /// </summary>
            [NameInMap("Schema")]
            [Validation(Required=false)]
            public string Schema { get; set; }

            /// <summary>
            /// <para>The name of the table. Exact match.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_table_1</para>
            /// </summary>
            [NameInMap("Table")]
            [Validation(Required=false)]
            public string Table { get; set; }

        }

    }

}
