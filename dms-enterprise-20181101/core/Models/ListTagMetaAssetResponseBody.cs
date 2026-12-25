// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListTagMetaAssetResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListTagMetaAssetResponseBodyData> Data { get; set; }
        public class ListTagMetaAssetResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The metadata entity attributes.
            /// When <b>MetaType</b> is set to <b>META_DATABASE</b>, the following information is included:</para>
            /// <list type="bullet">
            /// <item><description>schemaName: the database name. For PostgreSQL databases, this is the schema name.</description></item>
            /// <item><description>catalogName: the catalog name. For PostgreSQL databases, this is the database name.</description></item>
            /// <item><description>dbId: the DMS database ID.</description></item>
            /// <item><description>instanceResourceId: the instance resource ID. If the database is an ApsaraDB RDS instance, this value is the RDS instance ID.</description></item>
            /// <item><description>dbType: the DMS database type.</description></item>
            /// </list>
            /// <para>When <b>MetaType</b> is set to <b>META_TABLE</b>, the following information is included:</para>
            /// <list type="bullet">
            /// <item><description>schemaName: the database name. For PostgreSQL databases, this is the schema name.</description></item>
            /// <item><description>catalogName: the catalog name. For PostgreSQL databases, this is the database name.</description></item>
            /// <item><description>dbId: the DMS database ID.</description></item>
            /// <item><description>dbType: the DMS database type.</description></item>
            /// <item><description>tableName: the table name.</description></item>
            /// <item><description>tableSchemaName: the table schema name. This parameter is valid only for SQL Server databases.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;schemaName&quot;: &quot;test&quot;}</para>
            /// </summary>
            [NameInMap("MetaEntityAttrs")]
            [Validation(Required=false)]
            public Dictionary<string, object> MetaEntityAttrs { get; set; }

            /// <summary>
            /// <para>The metadata type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>META_DATABASE: database information.</description></item>
            /// <item><description>META_TABLE: table information.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>META_DATABASE</para>
            /// </summary>
            [NameInMap("MetaType")]
            [Validation(Required=false)]
            public string MetaType { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is returned when an error occurs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request was successful.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the specified conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
