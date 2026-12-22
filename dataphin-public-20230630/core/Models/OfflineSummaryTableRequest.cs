// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class OfflineSummaryTableRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ModelId from ListSummaryTables, which represents the target aggregate table. Do not pass a derived metric ID or statistical granularity ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223553</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

        /// <summary>
        /// <para>Optional. The reason for taking the table offline or the change description. Maximum of 128 characters. An empty string is used if omitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c21c3ac0a</para>
        /// </summary>
        [NameInMap("OfflineComment")]
        [Validation(Required=false)]
        public string OfflineComment { get; set; }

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
        /// <para>The operating user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The ProjectId of this aggregate table from ListSummaryTables or GetSummaryTable. Do not pass BizUnitId or other project IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
