// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Qualitycheck20190115.Models
{
    public class RunDecisionModelShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The model input. Specify a JSON object that contains the shared context <c>state</c> and the question set <c>questions</c>. You can submit 1 to 16 questions at a time. The example in the table only determines the refund status. For the combined usage of the three question types, refer to the supplementary description of request parameters below.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;state&quot;:&quot;Agent: I have processed your refund, and the funds have been credited to your account.&quot;,&quot;questions&quot;:{&quot;refund&quot;:{&quot;type&quot;:&quot;choice&quot;,&quot;instructions&quot;:&quot;Has the agent completed the refund?&quot;,&quot;criteria&quot;:{&quot;Refunded&quot;:&quot;The refund has been credited to the account.&quot;,&quot;Not refunded&quot;:&quot;The refund has not been completed.&quot;}}}}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string InputShrink { get; set; }

        /// <summary>
        /// <para>The decision model specification. Explicitly specify <c>JEV_PLUS</c> or <c>JEV_TURBO</c> in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>JEV_PLUS</para>
        /// </summary>
        [NameInMap("ModelCode")]
        [Validation(Required=false)]
        public string ModelCode { get; set; }

    }

}
