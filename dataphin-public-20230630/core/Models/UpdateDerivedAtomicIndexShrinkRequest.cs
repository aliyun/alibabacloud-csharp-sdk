// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDerivedAtomicIndexShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the derived atomic metric returned by CreateDerivedAtomicIndex.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223538</para>
        /// </summary>
        [NameInMap("AtomicIndexId")]
        [Validation(Required=false)]
        public long? AtomicIndexId { get; set; }

        /// <summary>
        /// <para>Required. Pass a JSON object. Specify at least one field to modify. Unspecified fields retain their original values. Example: {&quot;Expression&quot;:&quot;pay_amount / pay_order_count&quot;}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public string CommandShrink { get; set; }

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
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In Basic mode, operations are performed in the production environment. In Standard mode, operations are performed in the development environment. You do not need to pass the Env parameter.</para>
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
