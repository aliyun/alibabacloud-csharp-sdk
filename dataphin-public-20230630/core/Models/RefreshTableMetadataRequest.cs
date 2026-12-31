// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class RefreshTableMetadataRequest : TeaModel {
        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Refreshes a single table at a time, which can be used for source tables that are not yet recorded. Specify only one of ProjectName, CatalogName, or BizUnitName based on the table type. If the source table has been deleted, residual records in the asset inventory may be cleared and a response indicating that the table does not exist may be returned.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RefreshCommand")]
        [Validation(Required=false)]
        public RefreshTableMetadataRequestRefreshCommand RefreshCommand { get; set; }
        public class RefreshTableMetadataRequestRefreshCommand : TeaModel {
            /// <summary>
            /// <para>Required only for the three types of logical tables. Specify the business unit name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("BizUnitName")]
            [Validation(Required=false)]
            public string BizUnitName { get; set; }

            /// <summary>
            /// <para>Required only for CATALOG_TABLE. Specify the catalog name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_catalog</para>
            /// </summary>
            [NameInMap("CatalogName")]
            [Validation(Required=false)]
            public string CatalogName { get; set; }

            /// <summary>
            /// <para>Required only for PHYSICAL_TABLE. Specify the project name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_dev</para>
            /// </summary>
            [NameInMap("ProjectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The table name. For Catalog tables, specify the value in the schema.table format.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>orders</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

            /// <summary>
            /// <para>The table type is case-sensitive. Use PHYSICAL_TABLE for physical tables and views in regular projects, and CATALOG_TABLE for OneCatalog tables. If logical table synchronization is supported, you can select DIM_NORMAL, FACT_PROCESS, or SUM_BIZ_UNIT.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PHYSICAL_TABLE</para>
            /// </summary>
            [NameInMap("TableType")]
            [Validation(Required=false)]
            public string TableType { get; set; }

        }

    }

}
