// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class AsyncExportInventoryKnowledgeRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the inventory task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public long? JobId { get; set; }

        /// <summary>
        /// <para>The search keyword used for fuzzy matching of knowledge content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The filter for knowledge display types, such as TABLE, COLUMN, SQL, SEG, LINEAGE, and TERM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("ShowType")]
        [Validation(Required=false)]
        public string ShowType { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Valid values: confidence and entityId. Default value: confidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>confidence</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: asc for ascending order and desc for descending order. Default value: desc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

    }

}
