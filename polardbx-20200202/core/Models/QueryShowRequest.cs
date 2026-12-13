// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class QueryShowRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the PolarDB-X instance to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pxc-bp1xxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The database name. This parameter is required when Key is set to CREATE_DATABASE, CREATE_TABLE, TABLES, BROADCASTS, TABLEGROUP, TOPOLOGY, TABLE_INFO, TRANS, COLUMNAR_TRANS, METADATA_LOCK, DDL, DDL_RESULT, DDL_STATUS, or SEQUENCES. The name must be 1 to 64 characters in length and can contain letters, digits, underscores, and hyphens.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales</para>
        /// </summary>
        [NameInMap("DatabaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>Specifies whether to request extended results. Default value: <c>false</c>. For example, when querying <c>PROCESSLIST</c>, you can pass <c>true</c> to obtain the complete SQL text. This option requires support from the target kernel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Full")]
        [Validation(Required=false)]
        public bool? Full { get; set; }

        /// <summary>
        /// <para>The query type. For the required conditions of the database name and table name, see the parameter descriptions of DatabaseName and TableName. For the SQL statements corresponding to each query type, see the QueryShow operation description.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLES</para>
        /// </summary>
        [NameInMap("Key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of rows to return per page. Valid values: 1 to 100. Default value: 20. When using Alibaba Cloud CLI to automatically obtain all paginated results, pass <c>--pager path=Data TotalCount=TotalNumber</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The table name. When Key is set to CREATE_TABLE, TOPOLOGY, TABLE_INFO, or METADATA_LOCK, both TableName and DatabaseName are required. Pass the original table name, which must be 1 to 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("TableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <para>The global variable name, used only for <c>VARIABLES</c>. Pass the complete variable name of 1 to 64 characters for exact match. If omitted, all global variables are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>max_connections</para>
        /// </summary>
        [NameInMap("VariableName")]
        [Validation(Required=false)]
        public string VariableName { get; set; }

    }

}
