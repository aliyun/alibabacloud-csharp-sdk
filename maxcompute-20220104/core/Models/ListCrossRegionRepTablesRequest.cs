// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListCrossRegionRepTablesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the backup region for the replication task. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen</para>
        /// </summary>
        [NameInMap("backupRegion")]
        [Validation(Required=false)]
        public string BackupRegion { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of tables to return per page. Default value: 10. The value must be greater than 0. If the value exceeds 50, it is processed as 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The name of the schema to which the table belongs. The match is performed based on the full name. If this parameter is omitted or an empty string is passed, tables are not filtered by schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("schemaName")]
        [Validation(Required=false)]
        public string SchemaName { get; set; }

        /// <summary>
        /// <para>The name of the table. The match is performed based on the full name. If this parameter is omitted or an empty string is passed, tables are not filtered by table name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_detail</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <para>The ID of the tenant to which the replication task belongs. If this parameter is omitted or an empty string is passed, the tenant ID corresponding to the current request identity is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000000000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
