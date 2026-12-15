// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomRunOutput : TeaModel {
        /// <summary>
        /// <para>The physical location information of the result table in the target Paimon database of the creator. This information is returned only when the status is PUBLISHED and the caller is the creator of the Clean Room.</para>
        /// </summary>
        [NameInMap("delivery")]
        [Validation(Required=false)]
        public CleanRoomOutputDelivery Delivery { get; set; }

        /// <summary>
        /// <para>The publish time of the output table as a UNIX timestamp in milliseconds. This field is empty if the table is not published.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689715000</para>
        /// </summary>
        [NameInMap("publishedAt")]
        [Validation(Required=false)]
        public long? PublishedAt { get; set; }

        /// <summary>
        /// <para>The total number of rows in the output results that are written and passed validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("recordCount")]
        [Validation(Required=false)]
        public long? RecordCount { get; set; }

        /// <summary>
        /// <para>The publish status of the output table. Valid values: PUBLISHED (passed validation and published) and REJECTED (rejected due to validation failures such as row count).</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLISHED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The logical output table name declared in the analysis definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>overlap_summary</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
