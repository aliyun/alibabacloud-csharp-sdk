// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class TableInstructionsVO : TeaModel {
        /// <summary>
        /// <para>The creation time of the business knowledge, in the yyyy-MM-dd HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:00:00</para>
        /// </summary>
        [NameInMap("AssetCreatedGmt")]
        [Validation(Required=false)]
        public string AssetCreatedGmt { get; set; }

        /// <summary>
        /// <para>The usage instructions for the table, derived from the instructions content in the table knowledge parsing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Use order_id to locate orders when querying orders</para>
        /// </summary>
        [NameInMap("AssetDescription")]
        [Validation(Required=false)]
        public string AssetDescription { get; set; }

        /// <summary>
        /// <para>The last modification time of the business knowledge, in the yyyy-MM-dd HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:30:00</para>
        /// </summary>
        [NameInMap("AssetModifiedGmt")]
        [Validation(Required=false)]
        public string AssetModifiedGmt { get; set; }

        /// <summary>
        /// <para>The database ID in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("DbId")]
        [Validation(Required=false)]
        public int? DbId { get; set; }

        /// <summary>
        /// <para>The database type, such as mysql for MySQL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mysql</para>
        /// </summary>
        [NameInMap("DbType")]
        [Validation(Required=false)]
        public string DbType { get; set; }

        /// <summary>
        /// <para>The summary of the business knowledge for the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order business data</para>
        /// </summary>
        [NameInMap("Summary")]
        [Validation(Required=false)]
        public string Summary { get; set; }

        /// <summary>
        /// <para>The table name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("TableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
